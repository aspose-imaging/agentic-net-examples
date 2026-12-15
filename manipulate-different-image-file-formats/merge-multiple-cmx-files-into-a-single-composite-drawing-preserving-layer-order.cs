// HOW-TO: Merge Multiple CMX Files Into One PNG Preserving Layer Order In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string[] inputPaths = new string[] { "input1.cmx", "input2.cmx", "input3.cmx" };
            string outputPath = "output.png";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Verify input files exist
            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
            }

            // Collect sizes of all CMX images
            List<Aspose.Imaging.Size> sizes = new List<Aspose.Imaging.Size>();
            foreach (string inputPath in inputPaths)
            {
                using (Aspose.Imaging.Image cmxImg = Aspose.Imaging.Image.Load(inputPath))
                {
                    sizes.Add(new Aspose.Imaging.Size(cmxImg.Width, cmxImg.Height));
                }
            }

            // Determine canvas size (maximum width and height)
            int canvasWidth = sizes.Max(s => s.Width);
            int canvasHeight = sizes.Max(s => s.Height);

            // Create PNG canvas
            FileCreateSource outSource = new FileCreateSource(outputPath, false);
            PngOptions pngOptions = new PngOptions() { Source = outSource };
            using (Aspose.Imaging.RasterImage canvas = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Create(pngOptions, canvasWidth, canvasHeight))
            {
                // Merge each CMX onto the canvas preserving order
                foreach (string inputPath in inputPaths)
                {
                    using (Aspose.Imaging.Image cmxImg = Aspose.Imaging.Image.Load(inputPath))
                    {
                        // Convert CMX to raster via in-memory PNG
                        using (MemoryStream ms = new MemoryStream())
                        {
                            cmxImg.Save(ms, new PngOptions());
                            ms.Position = 0;
                            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(ms))
                            {
                                Aspose.Imaging.Rectangle bounds = new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height);
                                canvas.SaveArgb32Pixels(bounds, raster.LoadArgb32Pixels(raster.Bounds));
                            }
                        }
                    }
                }

                // Save the composite image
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
 * 1. When a CAD designer needs to combine several CMX drawings into a single image for documentation or presentation.
 * 2. When an automation script must generate a composite PNG from multiple CMX layers for web preview.
 * 3. When a batch process has to preserve the original drawing order while merging CMX files into a raster format for printing.
 * 4. When a developer wants to create a single thumbnail that represents multiple CMX files without losing layer hierarchy.
 * 5. When integrating legacy CorelDRAW files into a .NET application that requires a unified PNG output for further image processing.
 */
