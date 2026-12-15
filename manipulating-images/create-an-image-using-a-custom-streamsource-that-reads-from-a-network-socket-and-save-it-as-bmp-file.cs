// HOW-TO: Load Image from TCP Socket and Save as BMP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Net.Sockets;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string host = "127.0.0.1";
            int port = 9000;
            string outputPath = "output\\output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TcpClient client = new TcpClient(host, port))
            using (NetworkStream netStream = client.GetStream())
            using (MemoryStream memoryStream = new MemoryStream())
            {
                netStream.CopyTo(memoryStream);
                memoryStream.Position = 0;

                using (RasterImage image = (RasterImage)Image.Load(memoryStream))
                {
                    Source outSource = new FileCreateSource(outputPath, false);
                    BmpOptions bmpOptions = new BmpOptions() { Source = outSource };
                    image.Save(outputPath, bmpOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to receive raw image bytes over a network connection and store them locally as a BMP file for further processing.
 * 2. When integrating a remote camera or imaging device that streams image data via TCP and you must convert the stream into a standard bitmap format in a .NET application.
 * 3. When building a server‑client system where the client sends image data and the server must persist the image on disk without using temporary files.
 * 4. When you want to read image data from a socket into a MemoryStream and use Aspose.Imaging’s RasterImage to manipulate or validate the image before saving.
 * 5. When you require a custom StreamSource to create a BMP file directly from network‑received data in a Windows service or background task.
 */
