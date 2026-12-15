// HOW-TO: Batch Crop Images to 16:9 Aspect Ratio and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = "input";
            string outputDirectory = "output";

            // Ensure the output base directory exists
            Directory.CreateDirectory(outputDirectory);

            // Get all files in the input directory
            string[] files = Directory.GetFiles(inputDirectory, "*.*", SearchOption.TopDirectoryOnly);
            foreach (var file in files)
            {
                // Simple filter for common image extensions
                string ext = Path.GetExtension(file).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp" && ext != ".gif" && ext != ".tiff")
                    continue;

                string inputPath = file;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    int width = image.Width;
                    int height = image.Height;
                    double targetAspect = 16.0 / 9.0;
                    double currentAspect = (double)width / height;

                    int left = 0, right = 0, top = 0, bottom = 0;

                    if (currentAspect > targetAspect)
                    {
                        // Image is too wide – crop left and right
                        int newWidth = (int)Math.Round(height * targetAspect);
                        int cropTotal = width - newWidth;
                        left = cropTotal / 2;
                        right = cropTotal - left;
                    }
                    else if (currentAspect < targetAspect)
                    {
                        // Image is too tall – crop top and bottom
                        int newHeight = (int)Math.Round(width / targetAspect);
                        int cropTotal = height - newHeight;
                        top = cropTotal / 2;
                        bottom = cropTotal - top;
                    }

                    if (left != 0 || right != 0 || top != 0 || bottom != 0)
                    {
                        image.Crop(left, right, top, bottom);
                    }

                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var svgOptions = new SvgOptions();
                    image.Save(outputPath, svgOptions);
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
 * 1. When you need to automatically resize a folder of product photos to a 16:9 widescreen format before embedding them as scalable SVG graphics on a website.
 * 2. When a marketing team requires all campaign images in JPEG, PNG, or BMP to be uniformly cropped to 16:9 and exported as SVG for high‑resolution print and digital ads.
 * 3. When a desktop application must process user‑uploaded screenshots, trim them to a 16:9 viewable area, and store them as vector SVG files for later editing.
 * 4. When a content management system has to convert a mixed batch of image files into SVG while ensuring each image matches the 16:9 aspect ratio for consistent layout rendering.
 * 5. When an automated build pipeline needs to prepare game assets by cropping each texture to 16:9 and converting them to SVG to reduce file size and enable resolution‑independent rendering.
 */
