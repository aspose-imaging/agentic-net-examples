// HOW-TO: Merge Multiple JPEG Images Horizontally into a PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string[] inputPaths = new string[] { "input1.jpg", "input2.jpg" };
            string outputPath = "merged.png";

            // Validate input files
            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(string.IsNullOrEmpty(outputDir) ? "." : outputDir);

            // Calculate canvas size (horizontal merge)
            int totalWidth = 0;
            int maxHeight = 0;
            foreach (string inputPath in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(inputPath))
                {
                    totalWidth += img.Width;
                    if (img.Height > maxHeight)
                        maxHeight = img.Height;
                }
            }

            // Create PNG canvas
            Source source = new FileCreateSource(outputPath, false);
            PngOptions pngOptions = new PngOptions() { Source = source };
            using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                foreach (string inputPath in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(inputPath))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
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
 * 1. When you need to combine several JPEG photos side‑by‑side into a single PNG for web galleries, this code creates a horizontal canvas and merges them safely.
 * 2. When generating a composite image for a product brochure where source pictures are JPEGs and the final output must be a lossless PNG, the example shows how to calculate dimensions and render the merge.
 * 3. When building an automated batch process that reads multiple JPEG files, merges them, and ensures all Image objects are disposed to avoid memory leaks, the using statements handle resource cleanup.
 * 4. When preparing a printable sprite sheet from individual JPEG assets and requiring the result in PNG format with Aspose.Imaging, the code demonstrates canvas creation and image placement.
 * 5. When developing a C# service that validates input files, creates the output directory, and merges images while managing file streams efficiently, this snippet provides a complete workflow.
 */
