// HOW-TO: Batch Convert Raster Images In Folder To SVG With C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ImageBatchConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output folders
                string inputFolder = @"C:\Images\Input";
                string outputFolder = @"C:\Images\Output";

                // Supported raster image extensions
                var supportedExtensions = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".tif", ".tiff", ".gif" };

                // Process each file in the input folder
                foreach (var filePath in Directory.GetFiles(inputFolder))
                {
                    string inputPath = filePath;
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string extension = Path.GetExtension(inputPath).ToLowerInvariant();
                    if (!supportedExtensions.Contains(extension))
                    {
                        continue;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".svg");

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new SvgOptions();
                        image.Save(outputPath, options);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate scalable vector versions of a large set of product photos stored as PNG or JPEG for responsive web design.
 * 2. When you want to automate conversion of scanned documents (TIFF, BMP) to SVG for easier editing in vector graphics tools.
 * 3. When you must preserve original filenames while batch exporting raster assets to SVG for inclusion in a design system.
 * 4. When you are building a CI pipeline that transforms image assets in a repository into SVG format for cross‑platform UI rendering.
 * 5. When you need to process user‑uploaded images on a server, converting them to SVG to reduce file size and enable infinite scaling.
 */
