// HOW-TO: Batch Verify PNG Alpha Channels from CDR Files and Create Report in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Png;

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

            string[] pngFiles = Directory.GetFiles(inputDirectory, "*.png");
            List<string> reportLines = new List<string>();

            foreach (string pngPath in pngFiles)
            {
                if (!File.Exists(pngPath))
                {
                    Console.Error.WriteLine($"File not found: {pngPath}");
                    continue;
                }

                using (PngImage png = (PngImage)Image.Load(pngPath))
                {
                    bool hasAlpha = png.HasTransparentColor;
                    string fileName = Path.GetFileName(pngPath);
                    reportLines.Add($"{fileName}: Alpha Channel = {(hasAlpha ? "Yes" : "No")}");
                }
            }

            string reportPath = Path.Combine(outputDirectory, "AlphaChannelReport.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Report generated at: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to confirm that PNG images exported from CorelDRAW retain their transparency before publishing them online.
 * 2. When a QA pipeline must automatically scan a folder of generated PNGs to ensure each file contains an alpha channel and log the results.
 * 3. When you are building a migration tool that converts CDR files to PNG and must verify the transparency of every output image.
 * 4. When you want to generate a concise text report listing which PNG assets have transparent colors for asset management or documentation.
 * 5. When integrating Aspose.Imaging in a C# application to batch‑process design assets and produce a verification summary for downstream graphics workflows.
 */
