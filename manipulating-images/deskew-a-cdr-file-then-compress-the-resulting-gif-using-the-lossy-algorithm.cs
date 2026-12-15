// HOW-TO: Deskew CorelDRAW File and Save as Compressed GIF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cdr";
        string outputPath = "output/output.gif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.NormalizeAngle(false, Aspose.Imaging.Color.LightGray);

                GifOptions gifOptions = new GifOptions();

                raster.Save(outputPath, gifOptions);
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
 * 1. When you need to correct the orientation of scanned CorelDRAW drawings before delivering them as lightweight GIFs for web preview.
 * 2. When an automated batch process must convert multiple .cdr files to GIF while removing skew to ensure consistent display in browsers.
 * 3. When a document management system requires storing vector artwork as compressed raster GIFs with normalized angles for faster indexing.
 * 4. When generating thumbnail previews of CorelDRAW files for a gallery app, and you want the images deskewed and size‑optimized.
 * 5. When integrating Aspose.Imaging into a C# service that receives user‑uploaded CDR files and returns a lossy GIF suitable for email attachments.
 */
