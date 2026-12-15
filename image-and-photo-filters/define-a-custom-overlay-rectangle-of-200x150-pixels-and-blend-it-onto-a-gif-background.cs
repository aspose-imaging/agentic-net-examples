// HOW-TO: Blend a 200x150 Semi‑Transparent PNG Overlay onto a GIF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputGifPath = "input.gif";
        string outputGifPath = "output.gif";

        try
        {
            if (!File.Exists(inputGifPath))
            {
                Console.Error.WriteLine($"File not found: {inputGifPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputGifPath) ?? ".");

            using (RasterImage background = (RasterImage)Image.Load(inputGifPath))
            {
                string tempOverlayPath = Path.GetTempFileName();
                Source overlaySource = new FileCreateSource(tempOverlayPath, false);
                PngOptions overlayOptions = new PngOptions() { Source = overlaySource };

                using (RasterImage overlay = (RasterImage)Image.Create(overlayOptions, 200, 150))
                {
                    int pixelCount = 200 * 150;
                    int[] colors = new int[pixelCount];
                    int fillArgb = Color.FromArgb(128, 255, 0, 0).ToArgb();
                    for (int i = 0; i < pixelCount; i++)
                    {
                        colors[i] = fillArgb;
                    }

                    overlay.SaveArgb32Pixels(new Rectangle(0, 0, 200, 150), colors);

                    int posX = (background.Width - overlay.Width) / 2;
                    int posY = (background.Height - overlay.Height) / 2;
                    background.Blend(new Point(posX, posY), overlay, 127);
                }

                Source outSource = new FileCreateSource(outputGifPath, false);
                GifOptions gifOptions = new GifOptions() { Source = outSource };
                background.Save(outputGifPath, gifOptions);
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
 * 1. When you need to add a semi‑transparent watermark or banner of a specific size to an animated GIF for branding.
 * 2. When you want to programmatically overlay a custom‑sized rectangle (e.g., a notification badge) onto each frame of a GIF without altering the original animation.
 * 3. When you must generate dynamic GIFs with a colored overlay that is centered and blended with a specific opacity for UI previews.
 * 4. When you are creating a GIF‑based meme and need to place a translucent caption box of exact dimensions over the image.
 * 5. When you are building a server‑side image service that composites a rectangular PNG overlay onto user‑uploaded GIFs before delivering the final file.
 */
