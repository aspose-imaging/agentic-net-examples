// HOW-TO: Convert OTG Image to JPEG with Standard Quality in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions();
                // Standard quality level (default is 75)
                options.Quality = 75;
                image.Save(outputPath, options);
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
 * 1. When you need to display vector OTG graphics on a web page that only supports JPEG images.
 * 2. When a batch process must convert legacy OTG design files to JPEG thumbnails for a catalog.
 * 3. When an application must export user‑created OTG drawings to JPEG for email attachment with a predictable file size.
 * 4. When integrating Aspose.Imaging into a C# service that generates JPEG previews of OTG files at the default 75% quality.
 * 5. When automating a workflow that validates the existence of an OTG file before safely converting it to a JPEG for downstream processing.
 */
