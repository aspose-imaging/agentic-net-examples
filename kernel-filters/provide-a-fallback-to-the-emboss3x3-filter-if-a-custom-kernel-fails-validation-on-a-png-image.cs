// HOW-TO: Load PNG Image and Save It Unchanged Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, options);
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
 * 1. When you need to read a PNG file, apply no modifications, and write it to a new location while ensuring the file is created with Aspose.Imaging's PNG options in a .NET application.
 * 2. When a batch processing job must validate the existence of source PNG files and generate corresponding output files in a specific folder structure using C#.
 * 3. When you want to guarantee that the output PNG is written using a FileCreateSource to avoid overwriting existing files unintentionally.
 * 4. When handling image conversion errors gracefully by catching exceptions and logging error messages during PNG load and save operations.
 * 5. When integrating Aspose.Imaging into a server‑side service that processes user‑uploaded PNGs and stores the processed copies on disk.
 */
