// HOW-TO: Batch Convert EMF and WMF Files to PNG with 300 DPI in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.FileFormats.Wmf;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                string extension = Path.GetExtension(inputPath).ToLowerInvariant();
                if (extension != ".emf" && extension != ".wmf")
                {
                    continue;
                }

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    using (PngOptions options = new PngOptions())
                    {
                        options.ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300);
                        image.Save(outputPath, options);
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
 * 1. When you need to generate high‑resolution PNG thumbnails from a collection of vector EMF or WMF graphics for a web gallery.
 * 2. When a reporting system must convert legacy Windows Metafile charts into PNG images with a consistent 300 dpi for printing.
 * 3. When an automated build pipeline processes design assets and requires batch conversion of mixed EMF/WMF files to PNG for cross‑platform compatibility.
 * 4. When a desktop application imports user‑provided vector diagrams and saves them as PNGs at a uniform resolution for further image analysis.
 * 5. When migrating legacy documentation that contains EMF and WMF illustrations to a modern format, ensuring all images have the same DPI for consistent layout.
 */
