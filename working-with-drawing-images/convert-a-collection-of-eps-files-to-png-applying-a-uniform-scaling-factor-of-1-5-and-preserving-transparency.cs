// HOW-TO: Convert EPS Files to Transparent PNG with 1.5 Scaling in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputEps";
            string outputDirectory = "OutputPng";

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

            string[] epsFiles = Directory.GetFiles(inputDirectory, "*.eps");

            foreach (string epsPath in epsFiles)
            {
                if (!File.Exists(epsPath))
                {
                    Console.Error.WriteLine($"File not found: {epsPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(epsPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(epsPath))
                {
                    int newWidth = (int)(epsImage.Width * 1.5);
                    int newHeight = (int)(epsImage.Height * 1.5);
                    epsImage.Resize(newWidth, newHeight);

                    var pngOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new FileCreateSource(outputPath, false)
                    };

                    epsImage.Save(outputPath, pngOptions);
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
 * 1. When you need to batch‑process vector EPS artwork into high‑resolution PNGs for web display while keeping alpha transparency.
 * 2. When a printing workflow requires enlarging EPS logos by 150 % before embedding them in a UI that only supports PNG.
 * 3. When an e‑commerce platform must generate product thumbnails from EPS source files with consistent scaling and transparent backgrounds.
 * 4. When a desktop application automates conversion of legacy EPS assets to PNG for use in mobile apps that cannot render EPS.
 * 5. When a CI/CD pipeline needs to convert and resize EPS diagrams to PNG for documentation generation with preserved transparency.
 */
