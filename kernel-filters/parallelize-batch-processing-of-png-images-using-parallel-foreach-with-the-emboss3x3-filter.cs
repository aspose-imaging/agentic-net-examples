// HOW-TO: Parallel Apply Emboss3x3 Filter To PNG Batch In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            System.Threading.Tasks.Parallel.ForEach(files, file =>
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileName(file));
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(file))
                {
                    var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                        Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3);

                    raster.Filter(raster.Bounds, filterOptions);

                    var saveOptions = new PngOptions();
                    raster.Save(outputPath, saveOptions);
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to quickly add an emboss effect to hundreds of PNG images on a server.
 * 2. When you want to accelerate image preprocessing for a machine‑learning pipeline by applying the Emboss3x3 filter to PNG files in parallel.
 * 3. When you are creating a desktop tool that processes user‑uploaded PNGs with an emboss filter without freezing the UI.
 * 4. When you automate a game‑asset build step that embosses all PNG textures before packaging.
 * 5. When you generate stylized thumbnails for a web gallery by concurrently applying the Emboss3x3 filter to each PNG file.
 */
