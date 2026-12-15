// HOW-TO: Convert Uploaded BMP To PNG With Error Handling In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.bmp");
            string outputPath = Path.Combine("Output", "output.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new PngOptions());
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
 * 1. When a web application receives a BMP file from a user and needs to convert it to PNG for browser‑compatible display while safely handling unsupported format errors.
 * 2. When a desktop utility processes batch image uploads, converting each BMP to PNG and logging any files that cannot be loaded by Aspose.Imaging.
 * 3. When an API endpoint accepts image uploads, validates the file exists, and returns a PNG version, ensuring the service does not crash on corrupted or unsupported BMP files.
 * 4. When integrating Aspose.Imaging into a C# service that must create thumbnails from BMP sources, the code gracefully catches exceptions and reports the problem to the caller.
 * 5. When migrating legacy BMP assets to a modern PNG workflow, developers can use this pattern to automatically convert files and handle format‑specific exceptions without manual intervention.
 */
