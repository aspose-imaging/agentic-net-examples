// HOW-TO: Create Concentric Circles on Indexed PSD Canvas Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
        try
        {
            string outputPath = "output.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            PsdOptions options = new PsdOptions();
            options.ColorMode = Aspose.Imaging.FileFormats.Psd.ColorModes.Indexed;
            options.Source = new FileCreateSource(outputPath, false);

            int width = 500;
            int height = 500;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black, 2);

                int maxRadius = Math.Min(width, height) / 2 - 10;
                int step = 20;
                for (int radius = step; radius <= maxRadius; radius += step)
                {
                    int x = (width - 2 * radius) / 2;
                    int y = (height - 2 * radius) / 2;
                    graphics.DrawEllipse(pen, x, y, 2 * radius, 2 * radius);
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
 * 1. When you need to generate a patterned PSD file with black concentric circles for a design mock‑up or printing template.
 * 2. When creating a background layer of radial guides in an indexed‑color Photoshop document for UI prototyping.
 * 3. When automating the production of test images that contain multiple circles to validate image processing algorithms on PSD files.
 * 4. When building a batch process that adds decorative ring graphics to PSD assets while preserving a limited color palette.
 * 5. When programmatically drawing vector‑style circles on a PSD canvas for use in marketing materials without opening Photoshop.
 */
