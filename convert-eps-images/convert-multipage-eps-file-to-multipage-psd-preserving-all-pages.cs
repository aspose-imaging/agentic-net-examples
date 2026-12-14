// HOW-TO: Convert Multipage EPS to Multipage PSD Preserving All Pages in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Tiff.Enums;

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

            foreach (var file in files)
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    continue;
                }

                if (!string.Equals(Path.GetExtension(file), ".eps", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                using (Image epsImage = Image.Load(file))
                {
                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(file) + ".psd");
                    string outDir = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrWhiteSpace(outDir))
                    {
                        Directory.CreateDirectory(outDir);
                    }

                    var options = new PsdOptions
                    {
                        VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = epsImage.Width,
                            PageHeight = epsImage.Height
                        }
                    };

                    if (epsImage is IMultipageImage multipage)
                    {
                        options.MultiPageOptions = new MultiPageOptions(new IntRange(1, multipage.PageCount));
                    }

                    epsImage.Save(outputPath, options);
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
 * 1. When you need to import a multi‑page EPS artwork into Photoshop for further editing while keeping each page as a separate PSD layer set.
 * 2. When an automated pipeline must batch‑convert vector EPS documents from a design folder into PSD files for downstream raster processing.
 * 3. When a web service receives EPS files from clients and must store them as PSDs to preserve page structure for archival purposes.
 * 4. When generating print‑ready assets, converting each EPS page to a PSD enables applying Photoshop filters and adjustments per page.
 * 5. When migrating legacy EPS‑based assets to a Photoshop‑centric workflow, this code ensures all pages are retained in the resulting PSD files.
 */
