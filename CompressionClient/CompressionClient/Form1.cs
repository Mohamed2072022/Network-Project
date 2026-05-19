using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select a file to compress";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] fileData = File.ReadAllBytes(ofd.FileName);

                        using (TcpClient client = new TcpClient("127.0.0.1", 8888))
                        using (NetworkStream stream = client.GetStream())
                        {
                            byte[] lenBytes = BitConverter.GetBytes(fileData.Length);
                            stream.Write(lenBytes, 0, 4);

                            stream.Write(fileData, 0, fileData.Length);

                            byte[] compLenBuf = new byte[4];
                            ReadExact(stream, compLenBuf, 4);
                            int compSize = BitConverter.ToInt32(compLenBuf, 0);

                            byte[] compData = new byte[compSize];
                            ReadExact(stream, compData, compSize);

                            using (SaveFileDialog sfd = new SaveFileDialog())
                            {
                                sfd.Title = "Save Compressed File";
                                sfd.FileName = Path.GetFileName(ofd.FileName) + ".gz";
                                if (sfd.ShowDialog() == DialogResult.OK)
                                {
                                    File.WriteAllBytes(sfd.FileName, compData);
                                    MessageBox.Show($"File compressed successfully!\n\nOriginal: {fileData.Length} bytes\nCompressed: {compSize} bytes", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ReadExact(NetworkStream stream, byte[] buffer, int length)
        {
            int totalRead = 0;
            while (totalRead < length)
            {
                int read = stream.Read(buffer, totalRead, length - totalRead);
                if (read == 0) throw new Exception("Connection closed by server.");
                totalRead += read;
            }
        }
    }
}