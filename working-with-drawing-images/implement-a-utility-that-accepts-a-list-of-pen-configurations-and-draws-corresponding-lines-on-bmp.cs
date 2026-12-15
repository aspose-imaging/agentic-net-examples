// HOW-TO: Draw Multiple Colored Lines on BMP from Text File in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "pen_config.txt";
            string outputPath = "output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Read pen configurations
            var lines = File.ReadAllLines(inputPath);
            var penConfigs = new List<(int x1, int y1, int x2, int y2, Color color, float width)>();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 8)
                    continue; // skip invalid lines

                int x1 = int.Parse(parts[0]);
                int y1 = int.Parse(parts[1]);
                int x2 = int.Parse(parts[2]);
                int y2 = int.Parse(parts[3]);
                int r = int.Parse(parts[4]);
                int g = int.Parse(parts[5]);
                int b = int.Parse(parts[6]);
                float width = float.Parse(parts[7]);

                var color = Color.FromArgb(255, r, g, b);
                penConfigs.Add((x1, y1, x2, y2, color, width));
            }

            // Determine canvas size (simple approach: fixed size)
            int canvasWidth = 800;
            int canvasHeight = 600;

            var bmpOptions = new BmpOptions
            {
                Source = new FileCreateSource(outputPath, false)
            };

            using (var image = Image.Create(bmpOptions, canvasWidth, canvasHeight))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);

                foreach (var cfg in penConfigs)
                {
                    var pen = new Pen(cfg.color, cfg.width);
                    graphics.DrawLine(pen, new Point(cfg.x1, cfg.y1), new Point(cfg.x2, cfg.y2));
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
 * 1. When you need to generate a BMP diagram by reading line coordinates, colors, and widths from a configuration file.
 * 2. When you want to programmatically create technical schematics or wiring diagrams where each line’s style is defined externally.
 * 3. When you must batch‑draw multiple colored strokes onto a bitmap for automated report graphics in a .NET application.
 * 4. When you require a simple way to visualize GPS path data or vector routes by converting CSV‑like data into a BMP image.
 * 5. When you are building a custom charting tool that renders user‑defined lines with varying thickness on a fixed‑size bitmap using Aspose.Imaging.
 */
