// HOW-TO: Asynchronously Convert Multiple OTG Files To BMP In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static async Task Main()
    {
        const string inputPath = "C:\\InputOTG";
        const string outputPath = "C:\\OutputBMP";

        try
        {
            Directory.CreateDirectory(outputPath);

            var otgFiles = Directory.GetFiles(inputPath, "*.otg");
            var tasks = new List<Task>();

            foreach (var file in otgFiles)
            {
                tasks.Add(ProcessFileAsync(file, outputPath));
            }

            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task ProcessFileAsync(string inputFile, string outputDir)
    {
        if (!File.Exists(inputFile))
        {
            Console.Error.WriteLine($"File not found: {inputFile}");
            return;
        }

        string fileName = Path.GetFileNameWithoutExtension(inputFile);
        string outputFile = Path.Combine(outputDir, fileName + ".bmp");

        Directory.CreateDirectory(Path.GetDirectoryName(outputFile));

        await ConvertOtgToBmpAsync(inputFile, outputFile);
    }

    static async Task ConvertOtgToBmpAsync(string inputFile, string outputFile)
    {
        await Task.Run(() =>
        {
            using (var image = Image.Load(inputFile))
            {
                var options = new BmpOptions();
                image.Save(outputFile, options);
            }
        });
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to process a large folder of OTG drawings and generate BMP thumbnails without freezing the UI.
 * 2. When a server application must convert incoming OTG images to BMP format in parallel to improve throughput.
 * 3. When an automated build pipeline should transform OTG assets to BMP for downstream tools while keeping the process asynchronous.
 * 4. When a desktop utility has to batch‑convert user‑selected OTG files to BMP while preserving responsiveness.
 * 5. When you want to integrate Aspose.Imaging into a cloud service that converts OTG files to BMP using async/await for scalable, non‑blocking I/O.
 */
