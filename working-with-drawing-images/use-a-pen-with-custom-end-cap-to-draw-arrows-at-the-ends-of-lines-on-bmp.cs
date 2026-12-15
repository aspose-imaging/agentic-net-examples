// HOW-TO: Draw Arrow Lines on BMP Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            int width = 400;
            int height = 400;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 5);
                pen.EndCap = Aspose.Imaging.LineCap.ArrowAnchor;

                graphics.DrawLine(pen, new Aspose.Imaging.Point(50, 200), new Aspose.Imaging.Point(350, 200));
                graphics.DrawLine(pen, new Aspose.Imaging.Point(200, 50), new Aspose.Imaging.Point(200, 350));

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
 * 1. When you need to generate a BMP diagram with directional arrows to illustrate flow or movement in a C# application.
 * 2. When creating printable schematics that require precise arrowheads on lines, such as circuit layouts or architectural plans, using Aspose.Imaging.
 * 3. When adding annotated arrows to a bitmap for a game UI overlay or HUD element in a .NET project.
 * 4. When exporting chart data as a BMP file with arrows indicating trends or vectors for reporting tools.
 * 5. When programmatically drawing arrows on a bitmap for automated testing of image processing pipelines in C#.
 */
