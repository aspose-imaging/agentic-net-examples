// HOW-TO: Draw a Full Circle on a BMP Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
        string outputPath = "./circle.bmp";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 5);
                Rectangle rect = new Rectangle(10, 10, width - 20, height - 20);
                graphics.DrawArc(pen, rect, 0, 360);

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
 * 1. When you need to generate a simple diagram with a blue circle on a white BMP file for reports or UI placeholders.
 * 2. When creating test images for computer‑vision algorithms that require a perfect circular shape with known dimensions.
 * 3. When programmatically producing icons or badges where a solid circle outline must be drawn without using external drawing tools.
 * 4. When automating the production of printable assets such as stamps or seals that consist of a circular border.
 * 5. When building a server‑side service that returns dynamically created BMP graphics with a circle for chart markers or map symbols.
 */
