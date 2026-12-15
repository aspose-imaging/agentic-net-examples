// HOW-TO: Create BMP Image With Nested Colored Rectangles In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/nested_rectangles.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 500;
            int height = 500;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                int rectCount = 10;
                int marginStep = 20;

                for (int i = 0; i < rectCount; i++)
                {
                    int margin = i * marginStep;
                    int rectWidth = width - 2 * margin;
                    int rectHeight = height - 2 * margin;
                    if (rectWidth <= 0 || rectHeight <= 0) break;

                    Color rectColor = (i % 2 == 0) ? Color.Red : Color.Blue;
                    Pen pen = new Pen(rectColor, 3);
                    graphics.DrawRectangle(pen, new Rectangle(margin, margin, rectWidth, rectHeight));
                }

                image.Save();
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
 * 1. When you need to generate a BMP placeholder graphic with concentric colored frames for UI mock‑ups or testing layout algorithms.
 * 2. When you want to programmatically create a printable pattern of alternating red and blue borders for branding or watermarking purposes.
 * 3. When you are building a diagnostic tool that visualizes image processing steps by drawing successive rectangles on a bitmap.
 * 4. When you require an automated way to produce thumbnail overlays that highlight margins or safe‑area boundaries in a BMP file.
 * 5. When you need to generate a series of nested shapes for educational demos of the Aspose.Imaging Graphics API in C#.
 */
