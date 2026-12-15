// HOW-TO: Convert EPS to PSD with Custom Output Filename in C# (Aspose.Imaging for .NET)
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

namespace EpsToPsdConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = $"output/{Path.GetFileNameWithoutExtension(inputPath)}_converted.psd";

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new PsdOptions();
                    image.Save(outputPath, options);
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
 * 1. When you need to batch‑process vector EPS artwork and save each file as a layered PSD with a naming convention that matches the original file name.
 * 2. When an automated publishing pipeline must convert incoming EPS logos to PSD format and store them in a dedicated output folder using a generated file name.
 * 3. When a desktop application allows users to import EPS drawings and export them as PSD files while preserving the original base name for easy identification.
 * 4. When a server‑side service validates the existence of an EPS file, converts it to PSD using Aspose.Imaging, and creates the output directory on the fly.
 * 5. When you want to handle conversion errors gracefully while converting EPS to PSD and logging any issues in a C# application.
 */
