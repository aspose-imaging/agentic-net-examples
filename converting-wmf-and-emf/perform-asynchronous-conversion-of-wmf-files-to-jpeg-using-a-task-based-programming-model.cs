// HOW-TO: Asynchronously Convert WMF to JPEG Using Task in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            await ConvertWmfToJpegAsync(inputPath, outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    private static Task ConvertWmfToJpegAsync(string inputPath, string outputPath)
    {
        return Task.Run(() =>
        {
            using (Image image = Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
            }
        });
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert legacy WMF vector graphics to web‑friendly JPEG images without blocking the UI thread in a C# desktop application.
 * 2. When a server‑side API must process uploaded WMF files and return JPEG thumbnails while handling multiple requests concurrently.
 * 3. When automating a batch job that reads WMF files from a folder and saves them as JPEGs using asynchronous tasks to improve throughput.
 * 4. When integrating Aspose.Imaging into a background service that converts WMF diagrams to JPEG for email attachments without slowing down other operations.
 * 5. When building a cloud function that receives WMF input, converts it to JPEG asynchronously, and stores the result in cloud storage for downstream processing.
 */
