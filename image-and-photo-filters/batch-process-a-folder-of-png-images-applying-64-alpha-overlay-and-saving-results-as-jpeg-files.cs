// HOW-TO: Batch Apply 64% Transparent Overlay To PNGs And Convert To JPEG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".jpg");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage background = (RasterImage)Image.Load(inputPath))
                {
                    Graphics graphics = new Graphics(background);
                    SolidBrush brush = new SolidBrush(Color.FromArgb(64, 255, 255, 255));
                    graphics.FillRectangle(brush, new Rectangle(0, 0, background.Width, background.Height));

                    JpegOptions jpegOptions = new JpegOptions
                    {
                        Source = new FileCreateSource(outputPath, false),
                        Quality = 90
                    };

                    background.Save(outputPath, jpegOptions);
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
 * 1. When you need to add a semi‑transparent white watermark to a collection of PNG assets before delivering them as smaller JPEG files for web use.
 * 2. When you want to automate the conversion of product‑catalog PNG images into JPEGs with a consistent 64‑alpha overlay for brand‑consistent background shading.
 * 3. When a photo‑editing tool must process user‑uploaded PNG screenshots, apply a light overlay, and store the results as compressed JPEGs for faster loading.
 * 4. When you are preparing a batch of PNG icons for an email campaign and need to ensure they appear with a subtle translucent overlay while being saved in JPEG format to meet size limits.
 * 5. When a server‑side service has to read PNG files from a directory, apply a uniform 64‑alpha fill, and output JPEG versions for downstream reporting or archival.
 */
