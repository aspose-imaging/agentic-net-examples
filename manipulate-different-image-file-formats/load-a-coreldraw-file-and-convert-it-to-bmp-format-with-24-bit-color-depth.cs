// HOW-TO: Convert CorelDRAW CDR to 24‑Bit BMP in C# (Aspose.Imaging for .NET)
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

namespace CorelDrawToBmp
{
    class Program
    {
        static void Main()
        {
            const string inputPath = "input.cdr";
            const string outputPath = "output.bmp";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var bmpOptions = new BmpOptions
                    {
                        BitsPerPixel = 24
                    };
                    image.Save(outputPath, bmpOptions);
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
 * 1. When a desktop publishing workflow requires converting legacy CorelDRAW CDR artwork to 24‑bit BMP files for Windows‑based printing systems.
 * 2. When an automated batch job must transform multiple CDR designs into BMP images to be used as textures in a game engine that only accepts 24‑bit BMP.
 * 3. When a web service needs to generate thumbnail previews of CDR files in BMP format for compatibility with older browsers that do not support vector formats.
 * 4. When a migration project moves graphic assets from CorelDRAW to a legacy Windows application that only reads BMP files with a specific color depth.
 * 5. When a C# application integrates Aspose.Imaging to programmatically convert user‑uploaded CDR files into BMP for further processing in image analysis pipelines.
 */
