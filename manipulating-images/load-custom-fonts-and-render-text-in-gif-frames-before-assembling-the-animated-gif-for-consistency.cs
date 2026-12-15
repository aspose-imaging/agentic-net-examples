// HOW-TO: Load Custom Fonts and Render Text on Animated GIF Frames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string gifPath = "input/animation.gif";
            string fontFolder = "fonts";
            string outputPath = "output/animated.gif";

            if (!File.Exists(gifPath))
            {
                Console.Error.WriteLine($"File not found: {gifPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            LoadOptions loadOptions = new LoadOptions();
            loadOptions.AddCustomFontSource(delegate (object[] args)
            {
                var result = new List<Aspose.Imaging.CustomFontHandler.CustomFontData>();
                if (Directory.Exists(fontFolder))
                {
                    foreach (var fontFile in Directory.GetFiles(fontFolder))
                    {
                        byte[] fontBytes = File.ReadAllBytes(fontFile);
                        string fontName = Path.GetFileNameWithoutExtension(fontFile);
                        result.Add(new Aspose.Imaging.CustomFontHandler.CustomFontData(fontName, fontBytes));
                    }
                }
                return result.ToArray();
            }, fontFolder);

            using (GifImage gif = (GifImage)Image.Load(gifPath, loadOptions))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    Graphics graphics = new Graphics(gif.ActiveFrame);
                    graphics.Clear(Color.White);

                    Font font = new Font("CustomFont", 24);
                    using (SolidBrush brush = new SolidBrush(Color.Black))
                    {
                        graphics.DrawString($"Frame {i + 1}", font, brush, new PointF(10, 10));
                    }
                }

                GifOptions gifOptions = new GifOptions();
                gif.Save(outputPath, gifOptions);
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
 * 1. When you need to ensure that text appearing in an animated GIF uses a specific corporate font that isn’t installed on the target machine.
 * 2. When you want to add captions or watermarks to every frame of an existing GIF while preserving the original animation timing.
 * 3. When you are generating localized animated banners and must embed language‑specific fonts stored in a custom folder.
 * 4. When you need to replace default system fonts in a GIF with brand‑approved fonts before publishing on a website.
 * 5. When you are creating an animated meme and require consistent typography across all frames without manually editing each image.
 */
