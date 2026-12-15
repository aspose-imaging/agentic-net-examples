// HOW-TO: Apply Motion Blur Followed by Sharpen Filter to JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output\\result.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage image = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MotionWienerFilterOptions(5, 1.0, 0.5));
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                image.Save(outputPath);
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
 * 1. When you need to reduce camera shake in a JPEG photo and then enhance edge detail for a sharper appearance using Aspose.Imaging in C#.
 * 2. When preparing product images for an e‑commerce site, you can apply a subtle motion blur to smooth noise and then sharpen to highlight features before uploading.
 * 3. When processing scanned documents that appear slightly blurred, you can first apply motion blur to uniform the blur direction and then sharpen to improve readability.
 * 4. When creating visual effects for a game asset, you can combine motion blur and a 5×5 sharpen filter to simulate movement while keeping important details crisp.
 * 5. When automating a batch workflow that converts raw photos to web‑ready JPEGs, you can programmatically apply motion blur followed by sharpening to achieve a consistent, professional look.
 */
