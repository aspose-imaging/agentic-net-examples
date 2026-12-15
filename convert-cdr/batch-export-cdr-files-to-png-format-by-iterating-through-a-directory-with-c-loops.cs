// HOW-TO: Batch Convert CorelDRAW CDR Files To PNG In C# (Aspose.Imaging for .NET)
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

namespace BatchCdrToPng
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\CdrInput";
                string outputDirectory = "C:\\PngOutput";

                Directory.CreateDirectory(outputDirectory);

                string[] cdrFiles = Directory.GetFiles(inputDirectory, "*.cdr", SearchOption.TopDirectoryOnly);

                foreach (string inputPath in cdrFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        PngOptions options = new PngOptions();
                        image.Save(outputPath, options);
                    }

                    Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to automatically convert a folder of CorelDRAW drawings into web‑ready PNG images for a publishing pipeline.
 * 2. When you want to generate thumbnails from multiple CDR files to display in a file‑browser or gallery application.
 * 3. When a migration project requires bulk exporting legacy CDR assets to PNG so they can be used in a .NET reporting system.
 * 4. When an automated build script must transform design assets stored as CDR into PNG for inclusion in documentation PDFs.
 * 5. When a server‑side service processes user‑uploaded CDR files and needs to return PNG previews without manual intervention.
 */
