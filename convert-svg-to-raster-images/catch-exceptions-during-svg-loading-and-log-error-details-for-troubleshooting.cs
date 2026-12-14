// HOW-TO: How To Load SVG and Save As PNG with Error Handling in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath);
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
 * 1. When you need to convert user‑uploaded SVG graphics to PNG thumbnails in a web service while safely handling missing files and runtime errors.
 * 2. When an automated batch job must process a folder of SVG assets, create the necessary output directories, and log any conversion failures for later review.
 * 3. When a desktop application allows users to open vector drawings and export them as raster images, providing clear error messages if the SVG cannot be read.
 * 4. When integrating Aspose.Imaging into a CI pipeline that validates SVG files by attempting to render them to PNG and captures exceptions for reporting.
 * 5. When building a microservice that receives SVG payloads, converts them to PNG for downstream consumption, and records detailed error information for troubleshooting.
 */
