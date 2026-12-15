// HOW-TO: Measure EPS to PNG Conversion Time With Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            string[] inputPaths = { "input1.eps", "input2.eps" };
            string outputDirectory = "output";

            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                Stopwatch stopwatch = Stopwatch.StartNew();

                using (Image image = Image.Load(inputPath))
                {
                    PngOptions pngOptions = new PngOptions
                    {
                        ColorType = PngColorType.Grayscale
                    };
                    image.Save(outputPath, pngOptions);
                }

                stopwatch.Stop();

                Console.WriteLine($"Converted {inputPath} to {outputPath} in {stopwatch.ElapsedMilliseconds} ms");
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
 * 1. When you need to benchmark how long converting a batch of EPS files to grayscale PNG takes in a C# application.
 * 2. When you want to log conversion durations for each EPS file to identify performance bottlenecks in an automated image processing pipeline.
 * 3. When you are comparing the speed of different image options, such as grayscale versus color, for EPS to PNG conversion using Aspose.Imaging.
 * 4. When you need to record conversion times to generate reports for SLA compliance in a document‑to‑web workflow.
 * 5. When you are profiling the impact of hardware or server configuration on EPS to PNG conversion performance in a .NET environment.
 */
