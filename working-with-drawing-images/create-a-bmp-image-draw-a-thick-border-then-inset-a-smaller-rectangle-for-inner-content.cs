// HOW-TO: Create BMP Image with Thick Border and Inner Rectangle in C# (Aspose.Imaging for .NET)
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
        string outputPath = "output/output.bmp";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            int width = 400;
            int height = 300;

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                int borderThickness = 10;
                Aspose.Imaging.Pen borderPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, borderThickness);
                int half = borderThickness / 2;
                graphics.DrawRectangle(borderPen, half, half, width - borderThickness, height - borderThickness);

                int inset = 30;
                Aspose.Imaging.Pen innerPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Blue, 2);
                graphics.DrawRectangle(innerPen, half + inset, half + inset, width - borderThickness - 2 * inset, height - borderThickness - 2 * inset);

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
 * 1. When you need to generate a BMP file with a decorative black frame for a report or document.
 * 2. When you want to programmatically add a thick border around an image canvas before inserting content.
 * 3. When you need to draw a smaller colored rectangle inside a bordered image to act as a UI placeholder or content area.
 * 4. When you are creating template graphics for printing where precise border thickness and inset spacing are required.
 * 5. When you must produce a BMP asset with both outer and inner outlines for game sprites or icon design.
 */
