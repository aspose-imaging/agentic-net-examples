// HOW-TO: Extract EPS Preview Image and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "preview.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (Image preview = epsImage.GetPreviewImage())
                {
                    preview.Save(outputPath, new PngOptions());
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
 * 1. When you need to generate a thumbnail of an EPS vector file for a web gallery, you can extract its preview image and convert it to PNG using Aspose.Imaging in C#.
 * 2. When a printing workflow requires a rasterized preview of a PostScript EPS document to display in a PDF preview pane, this code creates the PNG preview quickly.
 * 3. When an e‑commerce platform must show a low‑resolution preview of uploaded EPS logos without rendering the full vector, you can use this method to produce a PNG snapshot.
 * 4. When automating batch processing of design assets, you can extract each EPS file’s preview and save it as PNG for indexing or cataloguing purposes.
 * 5. When a desktop application needs to validate that an EPS file contains a preview image before further processing, this snippet loads the EPS, retrieves the preview, and saves it for inspection.
 */
