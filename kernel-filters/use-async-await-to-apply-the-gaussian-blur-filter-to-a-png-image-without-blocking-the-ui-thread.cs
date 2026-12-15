// HOW-TO: Apply Gaussian Blur to PNG Asynchronously in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static async Task Main()
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            await Task.Run(() =>
            {
                using (Image image = Image.Load(inputPath))
                {
                    using (RasterImage raster = (RasterImage)image)
                    {
                        var options = new GaussianBlurFilterOptions(5, 1.0);
                        raster.Filter(raster.Bounds, options);
                        raster.Save(outputPath);
                    }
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
 * 1. When you need to blur a user‑uploaded PNG in a WPF or WinForms app without freezing the UI thread.
 * 2. When processing large batches of screenshots and you want to apply a softening effect while keeping the application responsive.
 * 3. When creating preview thumbnails with a Gaussian blur for a photo‑gallery website using C# and Aspose.Imaging.
 * 4. When implementing a background task that adds a subtle blur to PNG assets before saving them to cloud storage.
 * 5. When building a desktop tool that lets users adjust image sharpness on the fly, using async/await to keep the interface smooth.
 */
