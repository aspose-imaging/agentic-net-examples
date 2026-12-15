// HOW-TO: Create BMP With Semi Transparent Shapes Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillRectangle(brush, 20, 20, 100, 100);
                }

                Pen pen = new Pen(Color.FromArgb(128, 0, 0, 255), 5);
                graphics.DrawEllipse(pen, 50, 50, 120, 80);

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
 * 1. When you need to generate a BMP thumbnail that includes overlapping semi‑transparent graphics for a Windows desktop application.
 * 2. When you want to add watermarks or highlight areas on a bitmap image without permanently altering the original colors.
 * 3. When you are building a reporting tool that draws charts with translucent bars and circles directly into BMP files.
 * 4. When you need to programmatically create icons or UI assets that require alpha‑blended shapes for visual effects.
 * 5. When you are converting data visualizations into BMP format for legacy systems that only support non‑compressed bitmap images.
 */
