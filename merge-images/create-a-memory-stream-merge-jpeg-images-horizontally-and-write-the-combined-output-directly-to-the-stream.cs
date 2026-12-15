// HOW-TO: Merge Multiple JPEG Images Horizontally into a Memory Stream in C# (Aspose.Imaging for .NET)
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
            // Hardcoded input image paths
            string[] inputPaths = new string[]
            {
                "image1.jpg",
                "image2.jpg",
                "image3.jpg"
            };

            // Validate input files
            foreach (string path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            // Collect sizes of all images
            List<Size> sizes = new List<Size>();
            foreach (string path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    sizes.Add(img.Size);
                }
            }

            // Calculate canvas dimensions for horizontal merge
            int totalWidth = sizes.Sum(s => s.Width);
            int maxHeight = sizes.Max(s => s.Height);

            // Create a memory stream for the output
            using (MemoryStream outputStream = new MemoryStream())
            {
                // Set JPEG options with the stream as source
                JpegOptions jpegOptions = new JpegOptions()
                {
                    Source = new StreamSource(outputStream),
                    Quality = 100
                };

                // Create canvas image
                using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
                {
                    int offsetX = 0;
                    foreach (string path in inputPaths)
                    {
                        using (RasterImage img = (RasterImage)Image.Load(path))
                        {
                            Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                            canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                            offsetX += img.Width;
                        }
                    }

                    // Save the canvas to the bound stream
                    canvas.Save();
                }

                // At this point, outputStream contains the merged JPEG image.
                // The stream can be used further as needed.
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
 * 1. When you need to combine product photos into a single banner without creating temporary files on disk.
 * 2. When generating a composite thumbnail for a photo gallery that must be sent directly over a web response stream.
 * 3. When building an email attachment that contains several JPEG screenshots stitched side‑by‑side.
 * 4. When creating a printable collage of scanned documents in a server‑side service that works only with streams.
 * 5. When developing a cloud function that merges user‑uploaded JPEGs and returns the result as a byte array for further processing.
 */
