// HOW-TO: Batch Convert SVG Logos To Multi‑Size ICO Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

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
            int[] sizes = new int[] { 16, 32, 48, 256 };

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                if (!inputPath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                    continue;

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    foreach (int sz in sizes)
                    {
                        string outputPath = Path.Combine(outputDirectory, $"{Path.GetFileNameWithoutExtension(inputPath)}_{sz}.ico");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        var icoOptions = new IcoOptions
                        {
                            VectorRasterizationOptions = new SvgRasterizationOptions
                            {
                                PageWidth = sz,
                                PageHeight = sz,
                                BackgroundColor = Aspose.Imaging.Color.White
                            }
                        };

                        image.Save(outputPath, icoOptions);
                    }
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
 * 1. When a developer needs to generate Windows application icons from vector SVG logos for different display resolutions.
 * 2. When an automated build process must create .ico files of 16, 32, 48, and 256 pixels for each SVG asset in a folder.
 * 3. When a branding team requires batch conversion of brand SVG symbols into standard Windows icon formats for software installers.
 * 4. When a C# utility must rasterize scalable graphics into multiple icon sizes without manually editing each file.
 * 5. When a deployment script needs to ensure all SVG resources are available as .ico files for legacy Windows UI compatibility.
 */
