// HOW-TO: Rotate JPEG Images 90 Degrees Clockwise and Merge Vertically in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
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
            string outputPath = "Output/merged.jpg";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Get JPEG files
            string[] jpegFiles = Directory.GetFiles(inputDirectory, "*.jpg")
                .Concat(Directory.GetFiles(inputDirectory, "*.jpeg"))
                .ToArray();

            if (jpegFiles.Length == 0)
            {
                Console.Error.WriteLine("No JPEG files found.");
                return;
            }

            var imagesInfo = new List<(int Width, int Height, int[] Pixels)>();

            foreach (string filePath in jpegFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                using (JpegImage img = (JpegImage)Image.Load(filePath))
                {
                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    int[] pixels = img.LoadArgb32Pixels(img.Bounds);
                    imagesInfo.Add((img.Width, img.Height, pixels));
                }
            }

            int maxWidth = imagesInfo.Max(i => i.Width);
            int totalHeight = imagesInfo.Sum(i => i.Height);

            // Create JPEG canvas bound to output file
            Source outputSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = outputSource, Quality = 90 };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, maxWidth, totalHeight))
            {
                int offsetY = 0;
                foreach (var info in imagesInfo)
                {
                    Rectangle rect = new Rectangle(0, offsetY, info.Width, info.Height);
                    canvas.SaveArgb32Pixels(rect, info.Pixels);
                    offsetY += info.Height;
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
 * 1. When you need to reorient scanned photos taken in portrait mode and combine them into a single tall image for printing or web display.
 * 2. When building a batch processing tool that automatically rotates uploaded JPEGs and creates a vertical collage for a product catalog.
 * 3. When preparing image assets for a mobile app that requires all pictures to be landscape and stacked vertically in one file.
 * 4. When generating a continuous scrollable banner from multiple JPEG screenshots that must be rotated and merged before publishing.
 * 5. When automating archival of security camera snapshots, rotating them for correct orientation and merging them to save storage space.
 */
