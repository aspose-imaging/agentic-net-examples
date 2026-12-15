// HOW-TO: Create a Traffic Light BMP Image with Stacked Colored Circles in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/traffic_light.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int circleRadius = 30;
            int circleDiameter = circleRadius * 2;
            int spacing = 10;
            int width = circleDiameter + 20;
            int height = circleDiameter * 3 + spacing * 2 + 20;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.Black);

                Pen pen = new Pen(Aspose.Imaging.Color.White, 2);
                int centerX = width / 2;
                int startY = 10 + circleRadius;

                Aspose.Imaging.Color[] colors = new Aspose.Imaging.Color[]
                {
                    Aspose.Imaging.Color.Red,
                    Aspose.Imaging.Color.Yellow,
                    Aspose.Imaging.Color.Lime
                };

                for (int i = 0; i < 3; i++)
                {
                    int centerY = startY + i * (circleDiameter + spacing);
                    using (SolidBrush brush = new SolidBrush(colors[i]))
                    {
                        graphics.FillEllipse(brush, centerX - circleRadius, centerY - circleRadius, circleDiameter, circleDiameter);
                    }
                    graphics.DrawEllipse(pen, centerX - circleRadius, centerY - circleRadius, circleDiameter, circleDiameter);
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
 * 1. When you need to generate a simple traffic‑light icon as a BMP file for a Windows desktop application’s status indicator.
 * 2. When you want to programmatically draw colored circles on a bitmap to create custom UI symbols without using external image editors.
 * 3. When you are building a simulation or game that requires dynamically generated traffic‑light graphics at runtime in C#.
 * 4. When you need to produce a low‑size BMP asset for embedded systems that only support basic bitmap formats.
 * 5. When you are automating the creation of batch‑processed traffic‑light icons for documentation or testing visual‑recognition algorithms.
 */
