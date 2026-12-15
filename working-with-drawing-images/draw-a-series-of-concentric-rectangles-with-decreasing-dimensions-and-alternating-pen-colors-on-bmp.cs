// HOW-TO: Create Concentric Colored Rectangles on BMP with Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int canvasWidth = 500;
            int canvasHeight = 500;

            BmpOptions bmpOptions = new BmpOptions
            {
                Source = new FileCreateSource(outputPath, false)
            };

            using (Image image = Image.Create(bmpOptions, canvasWidth, canvasHeight))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                int rectCount = 10;
                int step = 20;
                for (int i = 0; i < rectCount; i++)
                {
                    int offset = i * step;
                    int rectWidth = canvasWidth - 2 * offset;
                    int rectHeight = canvasHeight - 2 * offset;
                    if (rectWidth <= 0 || rectHeight <= 0)
                        break;

                    Aspose.Imaging.Color penColor = (i % 2 == 0) ? Aspose.Imaging.Color.Red : Aspose.Imaging.Color.Blue;
                    Pen pen = new Pen(penColor, 3);
                    Rectangle rect = new Rectangle(offset, offset, rectWidth, rectHeight);
                    graphics.DrawRectangle(pen, rect);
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
 * 1. When you need to generate a BMP file that visualizes nested borders for UI mock‑ups or testing graphics pipelines.
 * 2. When you want to programmatically create a pattern of alternating red and blue frames for a game level map or sprite sheet.
 * 3. When you must produce a printable diagram with multiple concentric rectangles to illustrate scaling or margin guidelines.
 * 4. When you are building an automated report that includes a BMP illustration of step‑by‑step layout boundaries.
 * 5. When you need to benchmark drawing performance by repeatedly rendering shapes with different pen colors in a .NET application.
 */
