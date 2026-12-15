// HOW-TO: Merge Multiple JPEG Images Horizontally While Preserving EXIF Metadata in C# (Aspose.Imaging for .NET)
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
            string inputDirectory = "Input";
            string outputPath = "Output\\merged.jpg";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Get JPEG files
            string[] imageFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            if (imageFiles.Length == 0)
            {
                Console.WriteLine("No JPEG files found in the input directory.");
                return;
            }

            // Validate input files
            foreach (string file in imageFiles)
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }
            }

            // Collect sizes and load first image's EXIF
            List<Size> sizes = new List<Size>();
            Aspose.Imaging.Exif.JpegExifData firstExif = null;

            using (RasterImage firstImage = (RasterImage)Image.Load(imageFiles[0]))
            {
                sizes.Add(firstImage.Size);
                firstExif = ((JpegImage)firstImage).ExifData;
            }

            for (int i = 1; i < imageFiles.Length; i++)
            {
                using (RasterImage img = (RasterImage)Image.Load(imageFiles[i]))
                {
                    sizes.Add(img.Size);
                }
            }

            // Calculate canvas size (horizontal merge)
            int canvasWidth = sizes.Sum(s => s.Width);
            int canvasHeight = sizes.Max(s => s.Height);

            // Create output JPEG canvas
            Source outputSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = outputSource, Quality = 100 };
            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetX = 0;
                foreach (string file in imageFiles)
                {
                    using (RasterImage img = (RasterImage)Image.Load(file))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }

                // Preserve EXIF from first image
                if (firstExif != null)
                {
                    canvas.ExifData = firstExif;
                }

                // Save the bound image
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
 * 1. When you need to create a side‑by‑side photo strip for a wedding album while keeping the original camera information intact.
 * 2. When an e‑commerce site wants to combine product photos into a single horizontal image for a catalog but must retain the first image’s EXIF for SEO and provenance.
 * 3. When generating before‑and‑after comparison images for a medical or cosmetic application and you want the merged JPEG to carry the original EXIF data for audit trails.
 * 4. When building a social‑media collage from multiple JPEGs and you need the output file to preserve the first photo’s orientation, date, and GPS tags.
 * 5. When archiving scanned documents as one merged JPEG while ensuring the first page’s EXIF metadata (scan date, device model) remains available for future reference.
 */
