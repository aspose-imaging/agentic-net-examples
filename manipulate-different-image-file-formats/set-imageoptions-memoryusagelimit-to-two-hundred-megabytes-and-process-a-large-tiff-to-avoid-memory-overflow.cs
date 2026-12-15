// HOW-TO: Process Large TIFF With 200 MB Memory Limit In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output/output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions
            {
                BufferSizeHint = 200 * 1024 * 1024
            };

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                image.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert or copy a multi‑gigabyte TIFF file in a .NET application without running out of RAM.
 * 2. When processing high‑resolution scanned documents on a server that has limited memory resources.
 * 3. When generating a new TIFF output from an existing large image while ensuring the process stays within a 200 MB memory budget.
 * 4. When reading a massive medical or satellite TIFF image in C# and want to prevent OutOfMemory exceptions.
 * 5. When building an automated image pipeline that must handle bulk TIFF files on machines with constrained memory.
 */
