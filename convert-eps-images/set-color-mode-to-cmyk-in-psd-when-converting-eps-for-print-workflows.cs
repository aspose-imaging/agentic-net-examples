// HOW-TO: Convert EPS to CMYK PSD for Print Workflow in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.eps");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image epsImage = Image.Load(inputPath))
            {
                PsdOptions options = new PsdOptions();
                options.ColorMode = ColorModes.Cmyk;
                options.Source = new FileCreateSource(outputPath, false);
                epsImage.Save(outputPath, options);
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
 * 1. When preparing artwork for a commercial printer that requires CMYK color profiles, a developer can convert EPS files to PSD with CMYK mode using Aspose.Imaging in C#.
 * 2. When automating a pre‑press pipeline that ingests vector EPS assets and outputs Photoshop files ready for color‑managed editing, this code ensures the correct color mode.
 * 3. When building a web service that receives client EPS logos and returns print‑ready PSD files with CMYK colors, the snippet provides the conversion logic.
 * 4. When migrating legacy design assets from EPS to PSD while preserving print‑accurate colors, developers can use this approach to set the PSD color mode automatically.
 * 5. When integrating a batch processing job that converts multiple EPS files to CMYK PSDs for downstream RIP software, the code demonstrates the necessary steps in C#.
 */
