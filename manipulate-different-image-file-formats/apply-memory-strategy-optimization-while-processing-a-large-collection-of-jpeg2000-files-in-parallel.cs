// HOW-TO: Parallel Process Large JPEG2000 Files With Memory Optimization In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg2000;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            var jpeg2000Files = files.Where(f =>
                f.EndsWith(".jp2", StringComparison.OrdinalIgnoreCase) ||
                f.EndsWith(".j2k", StringComparison.OrdinalIgnoreCase) ||
                f.EndsWith(".jpx", StringComparison.OrdinalIgnoreCase)).ToList();

            System.Threading.Tasks.Parallel.ForEach(jpeg2000Files, filePath =>
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileName(filePath));
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(filePath, new LoadOptions() { BufferSizeHint = 100 }))
                {
                    Jpeg2000Options options = new Jpeg2000Options();
                    image.Save(outputPath, options);
                }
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
 * 1. When you need to convert or re‑save thousands of JP2, J2K, or JPX images quickly on a server without exhausting RAM.
 * 2. When a batch image pipeline must read JPEG2000 files in parallel while limiting memory usage for large‑scale medical imaging archives.
 * 3. When an automated workflow has to copy or re‑encode JPEG2000 assets into a new folder while preserving file names.
 * 4. When a cloud‑based service processes user‑uploaded JPEG2000 pictures concurrently and wants to control buffer size to avoid out‑of‑memory errors.
 * 5. When a desktop utility needs to scan a directory, load each JPEG2000 image with a small buffer, and save it unchanged for downstream processing.
 */
