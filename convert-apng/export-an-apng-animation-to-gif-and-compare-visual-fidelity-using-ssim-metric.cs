// HOW-TO: Convert APNG Animation to GIF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/input.apng";
        string outputPath = "output/output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image apngImage = Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                apngImage.Save(outputPath, gifOptions);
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
 * 1. When you need to display an animated PNG on browsers or platforms that only support GIF, you can convert the APNG to a GIF with Aspose.Imaging in C#.
 * 2. When preparing assets for email newsletters that require GIF format, you can transform APNG animations into GIFs programmatically.
 * 3. When building a game that loads sprite animations from GIF files, you can pre‑process APNG sequences into GIF using C# to simplify runtime loading.
 * 4. When creating a batch conversion tool to migrate legacy APNG assets to GIF for a content management system, this code provides the core conversion logic.
 * 5. When evaluating visual fidelity after format conversion, you can generate a GIF from an APNG and then compare the two files with an SSIM metric in a separate analysis step.
 */
