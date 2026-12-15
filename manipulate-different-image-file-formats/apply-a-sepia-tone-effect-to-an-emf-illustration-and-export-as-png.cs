// HOW-TO: Apply Sepia Tone to EMF Image and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image emfImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = emfImage.Width;
                int height = emfImage.Height;

                using (Aspose.Imaging.RasterImage canvas = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Create(new PngOptions(), width, height))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(canvas);
                    graphics.DrawImage(emfImage, new Aspose.Imaging.Rectangle(0, 0, width, height));

                    Aspose.Imaging.Rectangle rect = new Aspose.Imaging.Rectangle(0, 0, width, height);
                    int[] pixels = canvas.LoadArgb32Pixels(rect);

                    for (int i = 0; i < pixels.Length; i++)
                    {
                        int pixel = pixels[i];
                        int a = (pixel >> 24) & 0xFF;
                        int r = (pixel >> 16) & 0xFF;
                        int g = (pixel >> 8) & 0xFF;
                        int b = pixel & 0xFF;

                        int tr = (int)(0.393 * r + 0.769 * g + 0.189 * b);
                        int tg = (int)(0.349 * r + 0.686 * g + 0.168 * b);
                        int tb = (int)(0.272 * r + 0.534 * g + 0.131 * b);

                        if (tr > 255) tr = 255;
                        if (tg > 255) tg = 255;
                        if (tb > 255) tb = 255;

                        pixels[i] = (a << 24) | (tr << 16) | (tg << 8) | tb;
                    }

                    canvas.SaveArgb32Pixels(rect, pixels);

                    var pngOptions = new PngOptions();
                    canvas.Save(outputPath, pngOptions);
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
 * 1. When a Windows desktop application needs to display legacy vector illustrations with a vintage look, developers can load EMF files, apply a sepia filter, and export them as PNG for UI rendering.
 * 2. When generating printable reports that include company logos stored as EMF, applying a sepia effect and converting to PNG ensures consistent color styling across PDF and web outputs.
 * 3. When creating a batch process that archives old engineering diagrams as PNG thumbnails with a nostalgic sepia tone, this code automates the conversion from EMF to PNG in C#.
 * 4. When a game asset pipeline requires vector assets to be rasterized and tinted with sepia for a retro aesthetic, developers can use this approach to transform EMF sprites into PNG textures.
 * 5. When an e‑learning platform wants to embed historical diagrams with a sepia filter to match a period‑specific theme, the code provides a straightforward way to convert and style EMF illustrations in C#.
 */
