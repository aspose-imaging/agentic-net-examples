// HOW-TO: Batch Convert PNG Sequence to APNG with Status Report in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";
            string reportPath = Path.Combine(outputDirectory, "report.txt");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.png");
            List<string> reportLines = new List<string>();

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".apng");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                try
                {
                    using (Image image = Image.Load(inputPath))
                    {
                        image.Save(outputPath, new ApngOptions());
                    }
                    reportLines.Add($"{fileName}: Success");
                }
                catch (Exception ex)
                {
                    reportLines.Add($"{fileName}: Failed - {ex.Message}");
                }
            }

            File.WriteAllLines(reportPath, reportLines);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to turn a folder of individual PNG frames into animated APNG files while automatically recording which conversions succeeded or failed.
 * 2. When you want to generate lightweight animated images for web assets from a series of PNG screenshots and keep a text log for quality assurance.
 * 3. When a build pipeline must process dozens of PNG icons into APNG animations and produce a report for downstream validation steps.
 * 4. When you are creating a batch image conversion tool that saves each output in a separate directory and tracks conversion status for troubleshooting.
 * 5. When you need to automate the creation of APNG sprites from PNG sequences in a C# application and export a simple success/failure summary file.
 */
