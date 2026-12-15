// HOW-TO: Batch Convert Multiple CDR Files to 24‑Bit BMP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace CdrToBmpBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = @"C:\InputCdr";
                string outputDirectory = @"C:\OutputBmp";

                string[] cdrFiles = Directory.GetFiles(inputDirectory, "*.cdr");

                foreach (string inputPath in cdrFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".bmp");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var bmpOptions = new BmpOptions
                        {
                            BitsPerPixel = 24
                        };
                        image.Save(outputPath, bmpOptions);
                    }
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
 * 1. When you need to migrate a library of CorelDRAW (.cdr) artwork to standard 24‑bit BMP images for legacy Windows applications.
 * 2. When an automated build process must generate bitmap previews of multiple CDR designs for documentation or QA testing.
 * 3. When a desktop utility has to batch‑convert client‑provided CDR logos into BMP format with consistent color depth before printing.
 * 4. When a server‑side service processes uploaded CDR files and stores them as BMP files for downstream image analysis.
 * 5. When you want to create a script that scans a folder, loads each CDR with Aspose.Imaging, and saves them as 24‑bit BMPs without manual intervention.
 */
