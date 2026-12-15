// HOW-TO: Create BMP with Custom Dashed Line Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output/dashed_line.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 100;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 5);
                pen.DashStyle = Aspose.Imaging.DashStyle.Custom;
                pen.DashPattern = new float[] { 10, 5 };

                graphics.DrawLine(pen, 0, height / 2, width, height / 2);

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
 * 1. When you need to generate a bitmap report that highlights measurement intervals with a custom dashed line.
 * 2. When you want to add a stylized separator to a generated BMP image for UI mock‑ups or documentation screenshots.
 * 3. When an engineering application must render a scale bar with a specific dash pattern on a BMP canvas.
 * 4. When creating test images for computer‑vision algorithms that require known dashed line patterns in BMP format.
 * 5. When automating the production of printable forms where a custom dashed line indicates where users should write or cut.
 */
