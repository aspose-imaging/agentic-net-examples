// HOW-TO: Measure Memory Usage of MagicWandTool for 4K PNG vs 1080p JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPng = "Input\\image4k.png";
            string outputPng = "Output\\image4k_processed.png";
            string inputJpeg = "Input\\image1080.jpg";
            string outputJpeg = "Output\\image1080_processed.jpg";

            if (!File.Exists(inputPng))
            {
                Console.Error.WriteLine($"File not found: {inputPng}");
                return;
            }
            if (!File.Exists(inputJpeg))
            {
                Console.Error.WriteLine($"File not found: {inputJpeg}");
                return;
            }

            // Process 4K PNG
            long memBeforePng = Process.GetCurrentProcess().PrivateMemorySize64;
            using (RasterImage rasterPng = (RasterImage)Image.Load(inputPng))
            {
                MagicWandTool.Select(rasterPng, new MagicWandSettings(0, 0)).Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(outputPng));
                PngOptions pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPng, false)
                };
                rasterPng.Save(outputPng, pngOptions);
            }
            long memAfterPng = Process.GetCurrentProcess().PrivateMemorySize64;
            Console.WriteLine($"PNG processing memory usage: {memAfterPng - memBeforePng} bytes");

            // Process 1080p JPEG
            long memBeforeJpeg = Process.GetCurrentProcess().PrivateMemorySize64;
            using (RasterImage rasterJpeg = (RasterImage)Image.Load(inputJpeg))
            {
                MagicWandTool.Select(rasterJpeg, new MagicWandSettings(0, 0)).Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(outputJpeg));
                JpegOptions jpegOptions = new JpegOptions
                {
                    Source = new FileCreateSource(outputJpeg, false)
                };
                rasterJpeg.Save(outputJpeg, jpegOptions);
            }
            long memAfterJpeg = Process.GetCurrentProcess().PrivateMemorySize64;
            Console.WriteLine($"JPEG processing memory usage: {memAfterJpeg - memBeforeJpeg} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to benchmark how much RAM the MagicWand selection algorithm consumes on high‑resolution PNG images versus standard‑resolution JPEGs.
 * 2. When you want to ensure your server can handle batch processing of 4K PNG files without exceeding memory limits.
 * 3. When you are optimizing an image‑editing pipeline and must compare resource usage between lossless PNG and lossy JPEG inputs.
 * 4. When you are troubleshooting out‑of‑memory exceptions in a C# application that uses Aspose.Imaging’s MagicWandTool.
 * 5. When you need to generate a report of memory consumption for different image formats to guide hardware provisioning.
 */
