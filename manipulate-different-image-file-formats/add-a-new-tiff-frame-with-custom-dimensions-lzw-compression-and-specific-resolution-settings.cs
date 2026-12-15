// HOW-TO: Add a Custom Sized LZW Compressed TIFF Frame in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        try
        {
            using (TiffImage tiff = (TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                // Options for the new frame with LZW compression
                TiffOptions frameOptions = new TiffOptions(TiffExpectedFormat.Default);
                frameOptions.Compression = TiffCompressions.Lzw;

                // Custom dimensions for the new frame
                int newWidth = 800;
                int newHeight = 600;

                // Create a new blank frame
                TiffFrame newFrame = new TiffFrame(frameOptions, newWidth, newHeight);

                // Fill the new frame with white pixels
                using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Create(frameOptions, newWidth, newHeight))
                {
                    Aspose.Imaging.Color white = Aspose.Imaging.Color.White;
                    int[] pixels = new int[newWidth * newHeight];
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        pixels[i] = white.ToArgb();
                    }

                    Aspose.Imaging.Rectangle rect = new Aspose.Imaging.Rectangle(0, 0, newWidth, newHeight);
                    raster.SaveArgb32Pixels(rect, pixels);
                    newFrame.SavePixels(rect, raster.LoadPixels(raster.Bounds));
                }

                // Add the new frame to the TIFF image
                tiff.AddFrame(newFrame);

                // Set specific resolution settings
                tiff.HorizontalResolution = 300;
                tiff.VerticalResolution = 300;

                // Save the modified TIFF
                tiff.Save(outputPath);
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
 * 1. When you need to generate a multi‑page TIFF document and insert a blank page of a specific width and height with LZW compression using C#.
 * 2. When you must create a high‑resolution printable TIFF where each frame has its own resolution settings and you want to ensure lossless compression.
 * 3. When an application has to add a white background page to an existing TIFF file for padding or layout purposes without altering the original pages.
 * 4. When you are automating archival of scanned images and require each new frame to be compressed with LZW to reduce file size while preserving image quality.
 * 5. When a reporting tool needs to programmatically build a TIFF report that includes custom‑sized frames for charts or diagrams generated on the fly.
 */
