// HOW-TO: Create BMP Image with Filled Rectangle Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output\\output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Rectangle rect = new Rectangle(50, 50, 100, 100);
                Pen pen = new Pen(Color.Blue, 2);
                graphics.DrawRectangle(pen, rect);

                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    graphics.FillRectangle(brush, rect);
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
 * 1. When you need to programmatically generate a BMP file that contains a colored rectangle for a desktop reporting tool.
 * 2. When you want to create a simple bitmap placeholder with a solid‑filled shape for UI mock‑ups in a C# application.
 * 3. When you are testing image‑processing algorithms and require a known BMP image with a red filled rectangle and a blue border.
 * 4. When you must export legacy graphics to BMP format and need to draw and fill geometric shapes such as rectangles using Aspose.Imaging.
 * 5. When you are building a game asset pipeline that creates BMP sprites with solid‑color rectangles for collision masks.
 */
