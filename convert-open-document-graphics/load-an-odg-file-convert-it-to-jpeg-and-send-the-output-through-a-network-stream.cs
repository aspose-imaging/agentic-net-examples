// HOW-TO: Convert ODG to JPEG and Stream Over TCP in C# (Aspose.Imaging for .NET)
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

namespace OdgToJpegNetwork
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.odg";
                string outputPath = "output/output.jpg";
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
                    var jpegOptions = new JpegOptions();

                    // Save to file
                    image.Save(outputPath, jpegOptions);

                    // Save to memory stream and send over network
                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, jpegOptions);
                        ms.Position = 0;

                        using (var client = new TcpClient(host, port))
                        using (NetworkStream networkStream = client.GetStream())
                        {
                            ms.CopyTo(networkStream);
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
 * 1. When a desktop application needs to display OpenDocument graphics on a web client, it can convert the ODG file to a JPEG and send the image through a TCP socket.
 * 2. When an automated reporting service generates charts in ODG format and must deliver them as compressed JPEGs to a remote printer or display server via network streaming.
 * 3. When a cloud‑based image processing pipeline receives ODG files, converts them to JPEG for thumbnail generation, and streams the result to another microservice without writing intermediate files.
 * 4. When a real‑time collaboration tool wants to share a user's ODG drawing with participants by converting it to JPEG and transmitting it over a TCP connection.
 * 5. When a legacy system only understands JPEG images, developers can use Aspose.Imaging to load ODG files, save them as JPEG, and push the bytes through a network stream to the legacy endpoint.
 */
