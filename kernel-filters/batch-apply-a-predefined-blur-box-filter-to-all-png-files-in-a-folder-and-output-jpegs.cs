// HOW-TO: Batch Apply Box Blur to PNGs and Save as JPEGs in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputPngs";
            string outputFolder = "OutputJpegs";

            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                Console.WriteLine($"Input directory created at: {inputFolder}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            string[] files = Directory.GetFiles(inputFolder, "*.png");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    double[,] customKernel = new double[,]
                    {
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 }
                    };

                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel));

                    using (JpegOptions jpegOptions = new JpegOptions())
                    {
                        jpegOptions.Source = new FileCreateSource(outputPath, false);
                        raster.Save(outputPath, jpegOptions);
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

/*
 * Real-World Use Cases:
 * 1. When you need to automatically blur a collection of PNG assets before publishing them as compressed JPEG thumbnails.
 * 2. When a photo‑editing tool must convert user‑uploaded PNG screenshots to JPEGs with a uniform box blur for privacy masking.
 * 3. When a server‑side batch job has to prepare product images by applying a predefined blur filter and changing the format to JPEG for faster web delivery.
 * 4. When you want to preprocess scanned PNG documents with a simple convolution blur and store the results as JPEGs to reduce storage size.
 * 5. When an automated pipeline requires applying the same 5×5 blur kernel to every PNG in a folder and outputting JPEG files for downstream analytics.
 */
