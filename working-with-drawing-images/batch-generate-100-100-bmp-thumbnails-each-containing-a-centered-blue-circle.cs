// HOW-TO: Create 100x100 BMP Thumbnails With Blue Circle Overlay In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            Directory.CreateDirectory(outputFolder);

            string[] files = Directory.GetFiles(inputFolder);
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (RasterImage srcImage = (RasterImage)Image.Load(inputPath))
                {
                    srcImage.Resize(100, 100, ResizeType.NearestNeighbourResample);

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + "_thumb.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    Source canvasSource = new FileCreateSource(outputPath, false);
                    BmpOptions bmpOptions = new BmpOptions() { Source = canvasSource };
                    using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, 100, 100))
                    {
                        Graphics graphics = new Graphics(canvas);
                        graphics.Clear(Aspose.Imaging.Color.White);

                        int[] srcPixels = srcImage.LoadArgb32Pixels(srcImage.Bounds);
                        canvas.SaveArgb32Pixels(new Rectangle(0, 0, 100, 100), srcPixels);

                        Pen bluePen = new Pen(Aspose.Imaging.Color.Blue);
                        Rectangle circleRect = new Rectangle(10, 10, 80, 80);
                        graphics.DrawEllipse(bluePen, circleRect);

                        canvas.Save();
                    }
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
 * 1. When you need to generate small 100×100 BMP preview images for a gallery of user‑uploaded pictures and highlight each with a blue circle marker.
 * 2. When you want to batch‑process a folder of images to produce uniform BMP thumbnails for legacy Windows applications that only accept BMP format.
 * 3. When you have to add a visual cue, such as a blue circle, to each thumbnail for a medical imaging system that uses color‑coded markers.
 * 4. When you are preparing assets for an embedded device that requires fixed‑size BMP files with a simple graphic overlay.
 * 5. When you need to automate creation of thumbnail sprites for a game UI, resizing originals and drawing a blue circle to indicate selectable items.
 */
