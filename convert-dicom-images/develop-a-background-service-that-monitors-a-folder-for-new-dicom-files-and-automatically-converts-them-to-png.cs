// HOW-TO: Automatically Convert New DICOM Files to PNG in C# Background Service (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Dicom;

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

            // Process existing DICOM files
            string[] existingFiles = Directory.GetFiles(inputDirectory, "*.dcm");
            foreach (string filePath in existingFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                using (DicomImage dicom = (DicomImage)Image.Load(filePath))
                {
                    using (var pngOptions = new PngOptions())
                    {
                        string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(filePath) + ".png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        dicom.Save(outputPath, pngOptions);
                    }
                }
            }

            // Watch for new DICOM files
            using (var watcher = new FileSystemWatcher(inputDirectory, "*.dcm"))
            {
                watcher.Created += (s, e) =>
                {
                    // Small delay to ensure file is fully written
                    Thread.Sleep(500);
                    string newFilePath = e.FullPath;
                    if (!File.Exists(newFilePath))
                    {
                        Console.Error.WriteLine($"File not found: {newFilePath}");
                        return;
                    }

                    using (DicomImage dicom = (DicomImage)Image.Load(newFilePath))
                    {
                        using (var pngOptions = new PngOptions())
                        {
                            string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(newFilePath) + ".png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                            dicom.Save(outputPath, pngOptions);
                        }
                    }
                };
                watcher.EnableRaisingEvents = true;

                // Keep the service alive for a short period
                Task.Delay(TimeSpan.FromSeconds(30)).Wait();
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
 * 1. When a hospital’s PACS system needs to generate PNG thumbnails for every newly received DICOM scan without manual intervention.
 * 2. When a research lab wants to automatically convert incoming DICOM files from imaging equipment into PNG for easy viewing in web applications.
 * 3. When a cloud‑based service must monitor an upload folder and transform each DICOM image to PNG for downstream processing pipelines.
 * 4. When a desktop application requires a background task that watches a directory and saves converted PNGs for archiving or reporting purposes.
 * 5. When a developer needs to integrate Aspose.Imaging’s DICOM to PNG conversion into a Windows service that handles real‑time file arrivals.
 */
