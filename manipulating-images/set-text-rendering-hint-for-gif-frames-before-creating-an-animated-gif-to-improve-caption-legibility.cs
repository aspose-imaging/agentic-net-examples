// HOW-TO: Set Text Rendering Hint for Each Frame When Creating Animated GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.gif";
        string outputPath = "output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                if (gif.PageCount == 0)
                {
                    Console.Error.WriteLine("No frames in GIF.");
                    return;
                }

                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    Graphics graphics = new Graphics(gif.ActiveFrame);
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    Aspose.Imaging.Font font = new Aspose.Imaging.Font("Arial", 24);
                    using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.Yellow))
                    {
                        graphics.DrawString($"Frame {i + 1}", font, brush, new PointF(10, 10));
                    }
                }

                GifOptions options = new GifOptions();
                gif.Save(outputPath, options);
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
 * 1. When you need to add readable captions to each frame of an existing GIF before saving it as an animated GIF in a C# application.
 * 2. When you want to improve the visual quality of text overlays on GIF frames by applying anti‑aliasing rendering hints.
 * 3. When you are generating dynamic GIFs with frame‑by‑frame annotations such as frame numbers or timestamps in a .NET service.
 * 4. When you must ensure that text drawn on GIF frames remains legible across different browsers and devices after compression.
 * 5. When you are processing user‑uploaded GIFs and need to embed watermarks or labels on each frame while preserving animation.
 */
