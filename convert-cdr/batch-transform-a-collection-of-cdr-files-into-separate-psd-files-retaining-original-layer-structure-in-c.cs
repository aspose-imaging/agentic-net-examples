// HOW-TO: Batch Convert CDR Files to PSD with Separate Layers in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.cdr");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".psd");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    using (PsdOptions psdOptions = new PsdOptions())
                    {
                        psdOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = image.Width,
                            PageHeight = image.Height
                        };

                        psdOptions.VectorizationOptions = new PsdVectorizationOptions
                        {
                            VectorDataCompositionMode = VectorDataCompositionMode.SeparateLayers
                        };

                        image.Save(outputPath, psdOptions);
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
 * 1. When a design studio needs to migrate a library of CorelDRAW (.cdr) artwork into Photoshop (.psd) files while preserving each vector layer for further editing.
 * 2. When an automated build process must generate layered PSD assets from CDR sources for a web publishing pipeline without manual intervention.
 * 3. When a conversion tool is required to batch‑process client‑provided CDR logos into separate‑layer PSDs for branding guidelines.
 * 4. When a digital asset management system needs to index CDR files as PSDs to enable Photoshop‑based preview and editing.
 * 5. When a SaaS platform offers on‑the‑fly conversion of uploaded CDR drawings to editable PSD files for end‑users.
 */
