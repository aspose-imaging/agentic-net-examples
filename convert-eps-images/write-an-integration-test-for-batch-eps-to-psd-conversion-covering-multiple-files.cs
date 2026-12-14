// HOW-TO: How to Batch Convert EPS Files to PSD Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace BatchEpsToPsdTest
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "TestData/Input";
                string outputDirectory = "TestData/Output";

                string[] epsFiles = new[]
                {
                    "sample1.eps",
                    "sample2.eps",
                    "sample3.eps"
                };

                foreach (var fileName in epsFiles)
                {
                    string inputPath = Path.Combine(inputDirectory, fileName);
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    string outputPath = Path.Combine(outputDirectory, Path.ChangeExtension(fileName, ".psd"));
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new PsdOptions();
                        image.Save(outputPath, options);
                    }

                    if (File.Exists(outputPath))
                    {
                        Console.WriteLine($"Successfully converted: {inputPath} -> {outputPath}");
                    }
                    else
                    {
                        Console.Error.WriteLine($"Conversion failed for: {inputPath}");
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
 * 1. When you need to automatically convert a collection of EPS illustrations to editable PSD layers in a C# build pipeline.
 * 2. When you want to verify that multiple EPS assets are correctly transformed to Photoshop files during continuous integration testing.
 * 3. When a graphics workflow requires generating PSD previews from EPS source files for downstream design tools.
 * 4. When you must ensure that missing or corrupted EPS files are gracefully handled while processing a batch conversion.
 * 5. When you are setting up a server‑side service that processes incoming EPS uploads and stores the resulting PSD files in a specified output folder.
 */
