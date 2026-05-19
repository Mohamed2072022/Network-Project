# Multi-threaded Compression Server

## Project Description
This project is a TCP Multi-threaded Compression System built using C# and .NET Framework.

The system consists of:
- Compression Server
- WinForms Client Application

The client sends a file to the server.
The server compresses the file using GZip compression and sends the compressed file back to the client.

Each client connection runs in a separate thread to support multiple clients simultaneously.

---

# Technologies Used
- C#
- TCP Sockets
- Multi-threading
- WinForms
- NetworkStream
- GZipStream
- File Handling

---

# Features
- Send files from client to server
- Compress files on server side
- Receive compressed files
- Save compressed files locally
- Handle multiple clients concurrently
- Simple GUI interface

---

# How It Works

## Client Side
1. Select file using OpenFileDialog
2. Send file size
3. Send file bytes
4. Receive compressed file size
5. Receive compressed file bytes
6. Save compressed file

## Server Side
1. Accept client connection
2. Create separate thread for each client
3. Receive file size
4. Receive file bytes
5. Compress file using GZipStream
6. Send compressed file back

---

# Important Concepts
- TCP Client/Server
- Multi-threading
- File Transfer
- Compression
- NetworkStream
- Binary Data Handling

---

# How To Run

## Run Server
Open CompressionServer project and run:

```text
CompressionServer.exe
```

The server will start on:

```text
Port 8888
```

---

## Run Client
Open CompressionClient project and run:

```text
CompressionClient.exe
```

Then:
- Choose a file
- Send it to server
- Save compressed file

---

# Example Output

## Server Console

```text
Multi-threaded Compression Server is running on port 8888...
[+] Client connected: 127.0.0.1
-> Received file
<- Compressed file sent
[-] Client disconnected
```

---

# Author
Mohamed Ehab
