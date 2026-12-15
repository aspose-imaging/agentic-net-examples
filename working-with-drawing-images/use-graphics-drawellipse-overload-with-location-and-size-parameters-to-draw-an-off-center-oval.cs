// HOW-TO: Draw an Off‑Center Oval on a BMP Image Using C# (Aspose.Imaging for .NET)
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
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 3);
                graphics.DrawEllipse(pen, 50, 30, 200, 100);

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
 * 1. When you need to programmatically generate a BMP diagram that highlights a specific region with an off‑center blue oval, such as marking a sensor area in an industrial report.
 * 2. When creating custom thumbnails for a document management system and you want to overlay an ellipse to indicate a focus area without centering it.
 * 3. When building a Windows desktop application that draws diagnostic graphics on a bitmap canvas, using Aspose.Imaging to render an ellipse at precise coordinates.
 * 4. When automating the production of printable assets where a non‑central oval must be placed on a white background for branding or watermark purposes.
 * 5. When testing image‑processing pipelines and you require a simple BMP file containing a known off‑center shape to verify shape detection algorithms.
 */
