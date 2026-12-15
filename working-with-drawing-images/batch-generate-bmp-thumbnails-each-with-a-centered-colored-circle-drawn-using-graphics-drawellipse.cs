// HOW-TO: Create BMP Thumbnails With Centered Red Circle Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + "_thumb.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    const int thumbWidth = 150;
                    const int thumbHeight = 150;
                    image.Resize(thumbWidth, thumbHeight);

                    Graphics graphics = new Graphics(image);
                    int diameter = Math.Min(image.Width, image.Height) / 2;
                    int x = (image.Width - diameter) / 2;
                    int y = (image.Height - diameter) / 2;

                    Pen pen = new Pen(Color.Red, 5);
                    graphics.DrawEllipse(pen, x, y, diameter, diameter);

                    BmpOptions options = new BmpOptions();
                    image.Save(outputPath, options);
                }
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
 * 1. When you need to generate small preview images (150 × 150 BMP) of a batch of photos and overlay a red circular highlight to indicate a focal point.
 * 2. When an e‑commerce platform wants to create product thumbnail icons with a colored circle marker for featured items.
 * 3. When a desktop application must automatically produce BMP thumbnails for a folder of images and add a visual cue for quality‑control reviewers.
 * 4. When a reporting tool requires consistent‑sized BMP snapshots of charts with a centered circle to emphasize a data point.
 * 5. When a digital asset management system needs to batch process images, resize them, and embed a red ellipse as a watermark before storing them as BMP files.
 */
