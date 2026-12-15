// HOW-TO: Extract JPEG EXIF Thumbnails and Create a Contact Sheet in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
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
            string outputDirectory = "Output";
            string contactSheetPath = Path.Combine(outputDirectory, "ContactSheet.jpg");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            string[] allFiles = Directory.GetFiles(inputDirectory);
            var jpegFiles = allFiles.Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)).ToArray();

            if (jpegFiles.Length == 0)
            {
                Console.WriteLine("No JPEG files found.");
                return;
            }

            List<Aspose.Imaging.RasterImage> thumbnails = new List<Aspose.Imaging.RasterImage>();
            List<Aspose.Imaging.Size> thumbSizes = new List<Aspose.Imaging.Size>();
            List<JpegImage> sourceImages = new List<JpegImage>();

            foreach (string filePath in jpegFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                JpegImage img = (JpegImage)Aspose.Imaging.Image.Load(filePath);
                sourceImages.Add(img);
                Aspose.Imaging.Exif.ExifData exif = img.ExifData;
                if (exif != null && exif.Thumbnail != null)
                {
                    Aspose.Imaging.RasterImage thumb = (Aspose.Imaging.RasterImage)exif.Thumbnail;
                    thumbnails.Add(thumb);
                    thumbSizes.Add(thumb.Size);
                }
            }

            if (thumbnails.Count == 0)
            {
                Console.WriteLine("No EXIF thumbnails found.");
                foreach (var img in sourceImages) img.Dispose();
                return;
            }

            int columns = 5;
            int rows = (int)Math.Ceiling((double)thumbnails.Count / columns);
            int maxWidth = thumbSizes.Max(s => s.Width);
            int maxHeight = thumbSizes.Max(s => s.Height);
            int canvasWidth = columns * maxWidth;
            int canvasHeight = rows * maxHeight;

            JpegOptions options = new JpegOptions()
            {
                Source = new FileCreateSource(contactSheetPath, false),
                Quality = 90
            };

            using (JpegImage canvas = (JpegImage)Aspose.Imaging.Image.Create(options, canvasWidth, canvasHeight))
            {
                for (int i = 0; i < thumbnails.Count; i++)
                {
                    int col = i % columns;
                    int row = i / columns;
                    int offsetX = col * maxWidth;
                    int offsetY = row * maxHeight;

                    Aspose.Imaging.RasterImage thumb = thumbnails[i];
                    Aspose.Imaging.Rectangle bounds = new Aspose.Imaging.Rectangle(offsetX, offsetY, thumb.Width, thumb.Height);
                    canvas.SaveArgb32Pixels(bounds, thumb.LoadArgb32Pixels(thumb.Bounds));
                }
                canvas.Save();
            }

            foreach (var thumb in thumbnails) thumb.Dispose();
            foreach (var img in sourceImages) img.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to quickly generate a preview grid of photos for a digital asset management system by pulling embedded thumbnails from many JPEGs.
 * 2. When building a photo‑gallery web page that shows small preview images without loading full‑size files, using the EXIF thumbnails to reduce bandwidth.
 * 3. When creating a printable contact sheet for photographers to review a shoot, extracting each image’s thumbnail and arranging them in a single JPEG.
 * 4. When migrating legacy image collections and you want to archive the original EXIF thumbnail data into a consolidated sheet for quick visual reference.
 * 5. When developing a desktop utility that scans a folder of JPEGs, extracts their embedded thumbnails, and saves them as a single contact sheet for easy sharing with clients.
 */
