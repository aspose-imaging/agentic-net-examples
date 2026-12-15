// HOW-TO: Split Multi‑Page TIFF Into Separate Files While Preserving Metadata In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputDirectory = "output_frames";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                int frameIndex = 0;
                foreach (TiffFrame frame in tiffImage.Frames)
                {
                    TiffOptions originalOptions = frame.GetOriginalOptions() as TiffOptions;
                    if (originalOptions == null)
                    {
                        originalOptions = new TiffOptions(TiffExpectedFormat.Default);
                    }

                    using (TiffImage newTiff = (TiffImage)Image.Create(originalOptions, frame.Width, frame.Height))
                    {
                        RasterImage sourceRaster = (RasterImage)frame;
                        Color[] pixels = sourceRaster.LoadPixels(frame.Bounds);
                        ((RasterImage)newTiff).SavePixels(newTiff.Bounds, pixels);

                        string outputPath = Path.Combine(outputDirectory, $"frame_{frameIndex}.tif");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        newTiff.Save(outputPath);
                    }

                    frameIndex++;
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
 * 1. When you receive a scanned document saved as a multi‑page TIFF and need to send each page as an individual file to different recipients.
 * 2. When a medical imaging system stores patient scans in a multi‑frame TIFF and you must extract each frame for separate analysis while keeping the original tags.
 * 3. When an archival workflow requires converting a large TIFF stack into single‑page TIFFs for compatibility with legacy document management software.
 * 4. When a printing service needs to isolate each page of a multi‑page TIFF to apply page‑specific settings without losing resolution or metadata.
 * 5. When a web application generates a multi‑page TIFF report and you want to provide downloadable one‑page TIFFs that retain the original image properties.
 */
