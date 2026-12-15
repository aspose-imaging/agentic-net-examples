// HOW-TO: Batch Convert EPS Files to JPG PNG or PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Pdf;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.eps");

            if (files.Length == 0)
            {
                Console.WriteLine("No EPS files found in the Input directory.");
                return;
            }

            Console.WriteLine("Select output format:");
            Console.WriteLine("1) JPG");
            Console.WriteLine("2) PNG");
            Console.WriteLine("3) PDF");
            Console.Write("Enter choice (1-3): ");
            string choice = Console.ReadLine();

            string selectedExtension;
            ImageOptionsBase selectedOptions;

            switch (choice)
            {
                case "1":
                    selectedExtension = "jpg";
                    selectedOptions = new JpegOptions();
                    break;
                case "2":
                    selectedExtension = "png";
                    selectedOptions = new PngOptions();
                    break;
                case "3":
                    selectedExtension = "pdf";
                    selectedOptions = new PdfOptions();
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + "." + selectedExtension);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var image = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
                {
                    using (var options = selectedOptions)
                    {
                        image.Save(outputPath, options);
                    }
                }

                Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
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
 * 1. When a designer needs to quickly turn a folder of EPS artwork into web‑ready JPG or PNG images using a C# utility.
 * 2. When an automated build process must generate PDF previews of vector EPS files for documentation without manual intervention.
 * 3. When a legacy system stores graphics as EPS and a developer wants to batch convert them to modern raster formats for a mobile app.
 * 4. When a print shop requires a simple console tool to let users choose the output format for multiple EPS logos before sending them to clients.
 * 5. When a data‑migration script has to process dozens of EPS files and save them in a consistent format using Aspose.Imaging in .NET.
 */
