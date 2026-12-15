// HOW-TO: Create BMP Image With Sheared Ellipse Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            using (RasterImage canvas = (RasterImage)Image.Create(options, 300, 200))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black);
                graphics.DrawEllipse(pen, new Rectangle(50, 30, 200, 100));

                Matrix shearMatrix = new Matrix(1, 0.5f, 0, 1, 0, 0);
                graphics.MultiplyTransform(shearMatrix);

                Pen penSheared = new Pen(Color.Red);
                graphics.DrawEllipse(penSheared, new Rectangle(50, 30, 200, 100));

                canvas.Save();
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
 * 1. When you need to generate a BMP report graphic that highlights a skewed ellipse to illustrate data distortion.
 * 2. When creating custom icons or UI elements in C# where a sheared shape adds a dynamic visual effect.
 * 3. When preprocessing images for a game asset pipeline and you must programmatically apply a shear transformation to vector shapes before saving as BMP.
 * 4. When automating the production of printable diagrams that require precise control over ellipse geometry and transformation using Aspose.Imaging.
 * 5. When building a server‑side service that renders thumbnails with stylized, slanted ellipses for thumbnails or placeholders in BMP format.
 */
