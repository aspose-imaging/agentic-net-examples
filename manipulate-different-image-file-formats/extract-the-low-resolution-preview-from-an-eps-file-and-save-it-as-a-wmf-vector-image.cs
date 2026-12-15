// HOW-TO: Extract EPS Preview and Save as WMF Vector Image in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/preview.wmf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image epsImg = Image.Load(inputPath))
            {
                var epsImage = epsImg as Aspose.Imaging.FileFormats.Eps.EpsImage;
                if (epsImage == null)
                {
                    Console.Error.WriteLine("The loaded file is not an EPS image.");
                    return;
                }

                using (Image preview = epsImage.GetPreviewImage())
                {
                    preview.Save(outputPath, new WmfOptions());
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
 * 1. When you need to generate a quick thumbnail of an EPS illustration for a catalog or UI without rendering the full vector data.
 * 2. When a legacy Windows application only accepts WMF files, and you must convert EPS previews to WMF for compatibility.
 * 3. When creating a preview pane in a document management system that shows low‑resolution EPS previews as scalable WMF graphics.
 * 4. When automating batch processing of design assets to extract EPS previews and store them as WMF for faster loading in reports.
 * 5. When you want to embed a low‑resolution EPS preview into a Microsoft Office document that requires WMF vector format.
 */
