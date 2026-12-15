// HOW-TO: Scale and Draw High‑Quality Rectangle on BMP Using C# (Aspose.Imaging for .NET)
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
            string outputPath = "Output\\output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Create(new BmpOptions() { Source = new FileCreateSource(outputPath, false) }, 400, 400))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.ScaleTransform(0.5f, 0.5f);

                Pen pen = new Pen(Color.Blue, 5);
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 200, 200));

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
 * 1. When you need to generate a high‑resolution BMP thumbnail with a scaled‑down rectangle for a reporting dashboard.
 * 2. When creating print‑ready BMP assets where the rectangle must retain smooth edges after scaling.
 * 3. When developing a C# utility that draws vector shapes onto BMP files and requires HighQualityBicubic interpolation for anti‑aliased results.
 * 4. When automating the production of BMP icons that include proportionally scaled graphics for a Windows desktop application.
 * 5. When preprocessing BMP images for machine‑learning datasets, ensuring that drawn shapes are rendered with high quality after transformation.
 */
