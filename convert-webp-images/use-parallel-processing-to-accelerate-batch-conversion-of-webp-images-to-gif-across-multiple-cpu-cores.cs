// HOW-TO: Parallel Batch Convert WebP Images to GIF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            var inputFiles = Directory.GetFiles(inputFolder, "*.webp", SearchOption.TopDirectoryOnly);

            Parallel.ForEach(inputFiles, inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName + ".gif");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new GifOptions();
                    image.Save(outputPath, options);
                }

                Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate GIF versions of a large set of WebP files to ensure compatibility with browsers or tools that do not support WebP, using parallel processing to speed up the conversion.
 * 2. When a server‑side application must transform user‑uploaded WebP photos into GIFs for legacy email clients, and you want to utilize all CPU cores for faster throughput.
 * 3. When building a command‑line migration utility that batch‑converts WebP assets to GIF for a digital asset management system, leveraging Aspose.Imaging and Parallel.ForEach for optimal performance.
 * 4. When scheduling a nightly batch job that converts WebP graphics to GIF for a reporting dashboard that only accepts GIF images, and you need the process to run efficiently across multiple cores.
 * 5. When creating a script to replace WebP icons with GIF equivalents in a Windows desktop application that only supports GIF, and you want the conversion to run concurrently for large icon libraries.
 */
