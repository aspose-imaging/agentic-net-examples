// HOW-TO: Asynchronously Convert Multiple ODG Files To BMP In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static async Task Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputDirectory = "input";
            string outputDirectory = "output";

            // Ensure output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Get all ODG files in the input directory
            string[] inputFiles = Directory.GetFiles(inputDirectory, "*.odg");

            // Create conversion tasks
            var conversionTasks = inputFiles.Select(inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return Task.CompletedTask;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".bmp");
                // Ensure the output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                return ConvertOdgToBmpAsync(inputPath, outputPath);
            }).ToArray();

            // Await all conversions
            await Task.WhenAll(conversionTasks);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    private static Task ConvertOdgToBmpAsync(string inputPath, string outputPath)
    {
        return Task.Run(() =>
        {
            // Load the ODG image
            using (Image image = Image.Load(inputPath))
            {
                // Set BMP options if needed
                var bmpOptions = new BmpOptions();

                // Save as BMP
                image.Save(outputPath, bmpOptions);
            }
        });
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to process a large collection of OpenDocument graphics (ODG) and generate BMP thumbnails without freezing a UI or blocking a web service.
 * 2. When a server‑side C# application must convert user‑uploaded ODG drawings to BMP for downstream reporting while keeping the thread pool free.
 * 3. When an automated build pipeline has to batch‑convert design assets from ODG to BMP as part of asset preparation for a Windows desktop application.
 * 4. When a background worker in a Windows service must transform ODG diagrams into BMP images for archival storage without impacting other tasks.
 * 5. When you want to integrate Aspose.Imaging into an ASP.NET Core API to asynchronously convert multiple ODG files to BMP and return the results to clients efficiently.
 */
