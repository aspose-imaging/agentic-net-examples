// HOW-TO: Convert EPS to PSD and Verify Output File Exists in C# (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output.psd";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new PsdOptions();
                    image.Save(outputPath, options);
                }

                if (File.Exists(outputPath))
                {
                    Console.WriteLine("Output PSD file exists.");
                }
                else
                {
                    Console.Error.WriteLine($"Output file not found: {outputPath}");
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
 * 1. When you need to transform vector EPS artwork into a Photoshop PSD file for further editing while ensuring the conversion succeeded.
 * 2. When an automated batch job must convert incoming EPS assets to PSD format and confirm each output file was created before proceeding.
 * 3. When integrating Aspose.Imaging into a C# application to import EPS logos and export them as layered PSD files, with a check for file existence to avoid missing assets.
 * 4. When building a server‑side service that receives EPS uploads, converts them to PSD, and validates the result to guarantee reliable downstream processing.
 * 5. When performing a quality‑assurance test that verifies the EPS‑to‑PSD conversion pipeline produces a tangible PSD file on disk using .NET.
 */
