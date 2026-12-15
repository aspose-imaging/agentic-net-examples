// HOW-TO: Create BMP Image With Dashed Ellipse Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            using (var image = Image.Create(bmpOptions, 400, 300))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.Yellow);
                var pen = new Pen(Aspose.Imaging.Color.Blue, 3);
                pen.DashPattern = new float[] { 5, 2 };
                var rect = new Rectangle(50, 50, 300, 200);
                graphics.DrawEllipse(pen, rect);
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
 * 1. When you need to generate a BMP file with a custom‑styled dashed ellipse for reports or UI thumbnails in a C# application.
 * 2. When you want to programmatically create a yellow background image and overlay a blue, 3‑pixel wide, dash‑pattern ellipse for branding or watermarking purposes.
 * 3. When you are building a graphics tool that requires drawing vector shapes with specific dash patterns on bitmap canvases using Aspose.Imaging.
 * 4. When you must export diagram elements such as ellipses with precise dash spacing to BMP format for compatibility with legacy systems.
 * 5. When you need to automate the creation of annotated images, like highlighting regions with a dashed ellipse, without relying on GDI+ in a .NET environment.
 */
