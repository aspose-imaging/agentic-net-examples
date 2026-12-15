// HOW-TO: Generate Multiple Rotated BMP Images from a Base Shape in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);

            string basePath = Path.Combine(outputDir, "base.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(basePath));

            // Create base BMP with a rectangle shape
            BmpOptions baseOptions = new BmpOptions()
            {
                Source = new FileCreateSource(basePath, false)
            };
            using (BmpImage baseImage = (BmpImage)Image.Create(baseOptions, 200, 200))
            {
                Graphics graphics = new Graphics(baseImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 100, 100));
                baseImage.Save();
            }

            // Verify base image exists
            if (!File.Exists(basePath))
            {
                Console.Error.WriteLine($"File not found: {basePath}");
                return;
            }

            int[] angles = { 0, 90, 180, 270 };
            foreach (int angle in angles)
            {
                string rotatedPath = Path.Combine(outputDir, $"rotated_{angle}.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(rotatedPath));

                using (BmpImage img = (BmpImage)Image.Load(basePath))
                {
                    if (!img.IsCached)
                        img.CacheData();

                    img.Rotate(angle, true, Color.White);

                    BmpOptions rotOptions = new BmpOptions()
                    {
                        Source = new FileCreateSource(rotatedPath, false)
                    };
                    img.Save(rotatedPath, rotOptions);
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
 * 1. When you need to create a set of BMP icons that show the same logo at 0°, 90°, 180°, and 270° for a desktop application’s toolbar.
 * 2. When you must produce rotated bitmap assets for a game’s sprite sheet without manually editing each file.
 * 3. When an automated build process has to generate orientation‑specific BMP previews of a diagram for documentation.
 * 4. When a reporting tool requires BMP images of a chart rotated to match page layout constraints.
 * 5. When a batch conversion service must output BMP files with a rectangle shape rotated for quality‑control testing of image‑processing pipelines.
 */
