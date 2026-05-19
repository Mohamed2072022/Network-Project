using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CompressionServer
{
    class Program
    {
        static void Main()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 8888);
            listener.Start();
            Console.WriteLine("Multi-threaded Compression Server is running on port 8888...");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine($"[+] Client connected: {client.Client.RemoteEndPoint}");

                // Multi-threading: تشغيل كل عميل في Thread منفصل عشان السيرفر ميعلقش
                Thread t = new Thread(() => HandleClient(client));
                t.Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    // 1. قراءة حجم الملف الأصلي (4 بايت)
                    byte[] lengthBuffer = new byte[4];
                    ReadExact(stream, lengthBuffer, 4);
                    int originalSize = BitConverter.ToInt32(lengthBuffer, 0);

                    // 2. قراءة بيانات الملف الأصلي
                    byte[] originalData = new byte[originalSize];
                    ReadExact(stream, originalData, originalSize);
                    Console.WriteLine($"    -> Received file. Original Size: {originalSize} bytes.");

                    // 3. عملية الضغط (Compression)
                    byte[] compressedData = CompressData(originalData);

                    // 4. إرسال حجم الملف بعد الضغط
                    byte[] compLenBytes = BitConverter.GetBytes(compressedData.Length);
                    stream.Write(compLenBytes, 0, 4);

                    // 5. إرسال الملف المضغوط للعميل
                    stream.Write(compressedData, 0, compressedData.Length);
                    Console.WriteLine($"    <- Compressed file sent. New Size: {compressedData.Length} bytes.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[-] Error with client: " + ex.Message);
            }
            finally
            {
                client.Close();
                Console.WriteLine("[-] Client disconnected.\n");
            }
        }

        // دالة لضمان قراءة البايتات كاملة من الشبكة بدون نقص
        static void ReadExact(NetworkStream stream, byte[] buffer, int length)
        {
            int totalRead = 0;
            while (totalRead < length)
            {
                int read = stream.Read(buffer, totalRead, length - totalRead);
                if (read == 0) throw new Exception("Connection closed prematurely.");
                totalRead += read;
            }
        }

        // دالة الضغط باستخدام GZip
        static byte[] CompressData(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(ms, CompressionMode.Compress))
                {
                    gzip.Write(data, 0, data.Length);
                }
                return ms.ToArray();
            }
        }
    }
}