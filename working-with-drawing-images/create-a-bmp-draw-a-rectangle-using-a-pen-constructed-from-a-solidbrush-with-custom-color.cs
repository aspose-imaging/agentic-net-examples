// HOW-TO: Create BMP Image With Custom Colored Rectangle Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);
            int width = 300;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                // Create a custom color
                Color customColor = Color.FromArgb(255, 0, 128, 255); // Opaque custom color

                using (SolidBrush brush = new SolidBrush(customColor))
                {
                    Pen pen = new Pen(brush, 5);
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Color.White);
                    graphics.DrawRectangle(pen, new Rectangle(20, 20, 260, 160));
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
 * 1. Generate a BMP file for a technical report and highlight a specific area with a custom‑colored rectangle.
 * 2. Create placeholder graphics for UI prototypes by programmatically drawing a rectangle with a custom ARGB color onto a BMP.
 * 3. Add a colored frame around scanned documents before saving them as BMP files for archival purposes.
 * 4. Batch‑process product images to stamp a custom‑colored rectangle border onto each BMP for branding consistency.
 * 5. Draw simple shapes with precise ARGB colors in a BMP for a Windows desktop application using Aspose.Imaging in C#.
 */
