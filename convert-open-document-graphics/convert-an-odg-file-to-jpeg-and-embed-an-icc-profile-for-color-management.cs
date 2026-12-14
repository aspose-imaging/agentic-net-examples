// HOW-TO: Convert ODG to JPEG With Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = Path.Combine("Input", "sample.odg");
        string outputPath = Path.Combine("Output", "sample.jpg");

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                JpegOptions jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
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
 * 1. When a developer needs to display OpenDocument graphics on a website, they can convert ODG files to JPEG using Aspose.Imaging in C#.
 * 2. When an automated workflow must generate thumbnail previews of ODG drawings for a content management system, this code provides a quick C# conversion to JPEG.
 * 3. When a desktop application imports user‑created ODG diagrams and saves them as JPEG for printing or sharing, the snippet handles the format change.
 * 4. When a batch‑processing service processes a folder of ODG files and outputs JPEG images for archival or backup, the code demonstrates the required steps in C#.
 * 5. When integrating Aspose.Imaging into a .NET service that receives ODG uploads and returns JPEG responses for API consumers, this example shows the core conversion logic.
 */
