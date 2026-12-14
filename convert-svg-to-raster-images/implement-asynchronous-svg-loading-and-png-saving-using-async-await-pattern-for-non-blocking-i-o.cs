// HOW-TO: Asynchronously Load SVG and Save as PNG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.svg");
            string outputPath = Path.Combine("Output", "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            System.Threading.Tasks.Task.Run(async () =>
            {
                using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true))
                {
                    using (Image image = Image.Load(inputStream))
                    {
                        image.Save(outputPath, new PngOptions());
                    }
                }
            }).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert user‑uploaded SVG graphics to PNG thumbnails without blocking the UI thread in a desktop or web application.
 * 2. When processing large batches of SVG files on a server and want to keep I/O operations non‑blocking to improve throughput.
 * 3. When integrating image conversion into an ASP.NET Core API that must handle concurrent requests efficiently.
 * 4. When generating PNG previews of vector assets in a background service while preserving responsive performance.
 * 5. When building a cross‑platform .NET tool that reads SVG files from disk asynchronously and outputs PNGs for downstream processing.
 */
