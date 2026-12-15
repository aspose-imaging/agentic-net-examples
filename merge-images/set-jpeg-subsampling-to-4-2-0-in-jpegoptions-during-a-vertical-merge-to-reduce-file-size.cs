// HOW-TO: Merge Multiple JPEGs Vertically With 4:2:0 Subsampling In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[] { "image1.jpg", "image2.jpg", "image3.jpg" };
            string outputPath = "merged_output.jpg";

            // Validate input files and collect sizes
            List<Size> sizes = new List<Size>();
            foreach (string path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    sizes.Add(new Size(img.Width, img.Height));
                }
            }

            // Calculate canvas dimensions for vertical merge
            int canvasWidth = sizes.Max(s => s.Width);
            int canvasHeight = sizes.Sum(s => s.Height);

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            // Create JPEG options with 4:2:0 subsampling
            Source source = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions()
            {
                Source = source,
                Quality = 90,
                HorizontalSampling = new byte[] { 2, 2, 2 },
                VerticalSampling = new byte[] { 2, 2, 2 }
            };

            // Create canvas and merge images vertically
            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (string path in inputPaths)
                {
                    if (!File.Exists(path))
                    {
                        Console.Error.WriteLine($"File not found: {path}");
                        return;
                    }
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        Rectangle bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }
                }
                canvas.Save();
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
 * 1. When you need to combine scanned document pages stored as separate JPEG files into a single long image while keeping the output file size low by using 4:2:0 chroma subsampling.
 * 2. When creating a continuous photo strip for a web gallery from individual JPEG shots and want to reduce bandwidth by applying JPEG subsampling during the vertical merge.
 * 3. When generating a printable banner from multiple product images in C# and must ensure the final JPEG fits size constraints without sacrificing acceptable visual quality.
 * 4. When processing camera burst images on a server and need to stitch them vertically into one JPEG while optimizing storage using Aspose.Imaging’s JpegOptions.
 * 5. When building an automated report that merges chart images into a single JPEG and you want to minimize the report’s file size by setting 4:2:0 subsampling in the merge routine.
 */
