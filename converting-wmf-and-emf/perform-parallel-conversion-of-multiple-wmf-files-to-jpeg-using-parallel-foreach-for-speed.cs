// HOW-TO: Convert Multiple WMF Files to JPEG in Parallel with C# (Aspose.Imaging for .NET)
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

namespace WmfToJpegParallel
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\InputWmf";
                string outputDirectory = @"C:\OutputJpeg";

                // Get all WMF files in the input directory
                string[] inputFiles = Directory.GetFiles(inputDirectory, "*.wmf");

                Parallel.ForEach(inputFiles, inputPath =>
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var jpegOptions = new JpegOptions();
                        image.Save(outputPath, jpegOptions);
                    }
                });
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
 * 1. When a desktop application needs to quickly generate thumbnail JPEGs from a large collection of legacy WMF icons for a UI gallery.
 * 2. When a server‑side batch job must convert thousands of WMF diagrams to JPEG for web publishing while minimizing processing time.
 * 3. When an automated build pipeline has to transform WMF assets into JPEG format for inclusion in a mobile app’s resource bundle.
 * 4. When a document‑management system imports WMF drawings and stores them as JPEGs to enable preview in browsers.
 * 5. When a data‑migration script processes user‑uploaded WMF files in parallel to reduce latency before storing them in a cloud storage bucket.
 */
