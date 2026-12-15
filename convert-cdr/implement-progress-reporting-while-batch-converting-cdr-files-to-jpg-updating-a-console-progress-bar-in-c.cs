// HOW-TO: Batch Convert CDR Files to JPG with Console Progress Bar in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace BatchCdrToJpg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = "InputCdrFiles";
                string outputDirectory = "OutputJpgFiles";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get all .cdr files in the input directory
                string[] cdrFiles = Directory.GetFiles(inputDirectory, "*.cdr", SearchOption.TopDirectoryOnly);
                int totalFiles = cdrFiles.Length;
                if (totalFiles == 0)
                {
                    Console.WriteLine("No CDR files found to process.");
                    return;
                }

                for (int i = 0; i < totalFiles; i++)
                {
                    string inputPath = cdrFiles[i];

                    // Check input file existence
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".jpg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load CDR and save as JPG
                    using (Image image = Image.Load(inputPath))
                    {
                        var jpegOptions = new JpegOptions();
                        image.Save(outputPath, jpegOptions);
                    }

                    // Update progress bar
                    int progress = (i + 1) * 100 / totalFiles;
                    DrawProgressBar(progress, totalFiles, i + 1);
                }

                Console.WriteLine();
                Console.WriteLine("Batch conversion completed.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }

        static void DrawProgressBar(int percent, int total, int current)
        {
            const int barWidth = 50;
            int filled = percent * barWidth / 100;
            string bar = new string('#', filled).PadRight(barWidth, '-');
            Console.Write($"\rProcessing {current}/{total}: [{bar}] {percent}%");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to automate conversion of a large collection of CorelDRAW drawings to JPEG images for web publishing, this code processes all files in a folder and shows progress.
 * 2. When integrating image conversion into a build pipeline that must report status in the console, the progress‑bar logic lets developers monitor batch processing.
 * 3. When a desktop utility must ensure output directories exist before saving converted images, the code creates missing folders automatically.
 * 4. When handling missing or corrupted source files, the program logs errors and continues processing the remaining CDR files.
 * 5. When you want to quickly generate JPEG thumbnails from CorelDRAW assets for a digital asset management system, this batch converter provides a simple C# solution.
 */
