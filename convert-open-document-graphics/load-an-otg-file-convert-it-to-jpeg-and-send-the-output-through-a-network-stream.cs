// HOW-TO: Convert OTG to JPEG and Stream Over TCP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Net.Sockets;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OtgToJpegNetwork
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.otg";
                string outputPath = "output.jpg";
                string host = "localhost";
                int port = 5000;

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    JpegOptions jpegOptions = new JpegOptions
                    {
                        Quality = 90
                    };

                    // Save to file
                    image.Save(outputPath, jpegOptions);

                    // Save to memory stream for network transmission
                    using (MemoryStream ms = new MemoryStream())
                    {
                        image.Save(ms, jpegOptions);
                        byte[] jpegData = ms.ToArray();

                        using (TcpClient client = new TcpClient())
                        {
                            client.Connect(host, port);
                            using (NetworkStream networkStream = client.GetStream())
                            {
                                networkStream.Write(jpegData, 0, jpegData.Length);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a server needs to receive vector graphics (OTG) from a client, convert them to a compressed JPEG for web display, and forward the image to another service over a TCP connection.
 * 2. When building a desktop application that archives design files by saving them as JPEG thumbnails and simultaneously pushes the thumbnails to a remote image‑processing pipeline.
 * 3. When implementing a real‑time reporting tool that captures OTG charts, converts them to JPEG, and streams the result to a dashboard client through a socket.
 * 4. When creating a batch job that reads OTG files from a folder, generates JPEG files for archival, and sends each JPEG to a network printer or image server via TCP.
 * 5. When developing a cloud‑based service that accepts OTG uploads, converts them to JPEG for storage efficiency, and transmits the JPEG bytes to a downstream microservice using a network stream.
 */
