// HOW-TO: Create BMP Image With Dark Gray Background And Yellow Diagonal Line In C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            string outputPath = "output.bmp";

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                int width = 200;
                int height = 200;

                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.BitsPerPixel = 32;
                bmpOptions.Source = new FileCreateSource(outputPath, false);

                using (Image image = Image.Create(bmpOptions, width, height))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Aspose.Imaging.Color.FromArgb(255, 64, 64, 64));
                    Pen pen = new Pen(Aspose.Imaging.Color.Yellow, 1);
                    graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                    image.Save();
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate a simple BMP placeholder graphic with a custom background color and a highlighted diagonal for UI mock‑ups or testing image pipelines in C#.
 * 2. When an application must programmatically create a 32‑bit BMP file to embed a colored line marker for diagnostic overlays in a Windows desktop tool.
 * 3. When you want to produce a low‑resolution bitmap with a dark gray canvas and a bright yellow guide line for printing sample patterns using Aspose.Imaging.
 * 4. When a game developer requires a quick way to draw a colored diagonal on a BMP texture at runtime without loading external assets.
 * 5. When an automated report generator has to add a visual separator line to a BMP chart background before saving it to disk in a .NET environment.
 */
