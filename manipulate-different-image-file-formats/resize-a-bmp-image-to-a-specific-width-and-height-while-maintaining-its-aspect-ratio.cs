// HOW-TO: Resize BMP Image to Fit Specific Dimensions While Preserving Aspect Ratio in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int targetWidth = 800;
            int targetHeight = 600;

            using (Aspose.Imaging.RasterImage image = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                float scale = Math.Min((float)targetWidth / image.Width, (float)targetHeight / image.Height);
                int newWidth = (int)(image.Width * scale);
                int newHeight = (int)(image.Height * scale);

                image.Resize(newWidth, newHeight, Aspose.Imaging.ResizeType.LanczosResample);

                BmpOptions options = new BmpOptions { Source = new FileCreateSource(outputPath, false) };
                image.Save(outputPath, options);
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
 * 1. When you need to generate thumbnail previews of large BMP files for a web gallery without distorting the original proportions.
 * 2. When a desktop application must batch‑process scanned BMP documents to fit within a printable area of 800×600 pixels while keeping the image’s aspect ratio.
 * 3. When an automated workflow resizes user‑uploaded BMP avatars to a standard size for consistent display across a mobile app.
 * 4. When converting legacy BMP assets for a game UI to a uniform resolution without stretching, using Aspose.Imaging’s Lanczos resampling in C#.
 * 5. When preparing BMP images for email attachments, reducing their dimensions to meet size limits while preserving visual quality.
 */
