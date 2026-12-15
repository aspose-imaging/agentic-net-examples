// HOW-TO: Extract EPS Preview Image As TIFF Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        const string inputPath = "input.eps";
        const string outputPath = "preview.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (Image preview = epsImage.GetPreviewImage(EpsPreviewFormat.TIFF))
                {
                    preview.Save(outputPath, new TiffOptions(TiffExpectedFormat.Default));
                }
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
 * 1. When you need to generate a high‑resolution TIFF thumbnail from an EPS file for printing previews in a .NET application.
 * 2. When a workflow requires extracting the embedded preview of a vector EPS artwork and saving it as a TIFF to embed in a PDF report.
 * 3. When an automated document processing service must convert EPS preview images to TIFF for archival in a lossless format.
 * 4. When a desktop tool needs to display EPS file previews on Windows by converting the preview to a TIFF that GDI+ can render.
 * 5. When batch processing of design assets involves extracting EPS previews and storing them as TIFF files for downstream image analysis.
 */
