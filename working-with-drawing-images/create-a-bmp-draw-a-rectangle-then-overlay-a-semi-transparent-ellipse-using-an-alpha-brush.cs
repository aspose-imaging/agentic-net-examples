// HOW-TO: Create BMP with Rectangle and Semi Transparent Ellipse in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\result.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 3);
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 300, 200));

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillEllipse(brush, new Rectangle(100, 80, 200, 150));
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
 * 1. When you need to generate a BMP report thumbnail that highlights a selected area with a colored rectangle and a semi‑transparent overlay to indicate focus.
 * 2. When building a desktop application that creates custom icons or badges by drawing shapes on a BMP canvas for later use in UI elements.
 * 3. When programmatically adding watermarks or visual cues to scanned documents by overlaying a translucent ellipse on top of a rectangular border.
 * 4. When creating test images for computer‑vision algorithms that require known geometric shapes with varying opacity for calibration.
 * 5. When exporting diagrammatic illustrations from a C# service to BMP format, combining solid lines and partially transparent fills for clearer visual communication.
 */
