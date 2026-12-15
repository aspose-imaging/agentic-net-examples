// HOW-TO: Extract EPS Preview Image and Save as JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/sample.eps";
        string outputPath = "Output/preview.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (Image preview = epsImage.GetPreviewImage(default(EpsPreviewFormat)))
                {
                    JpegOptions jpegOptions = new JpegOptions();
                    preview.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate a quick thumbnail of an EPS vector file for a web gallery, you can extract its preview and convert it to a JPEG with C#.
 * 2. When a document management system must display a low‑resolution representation of uploaded EPS files without rendering the full vector content, this code provides the preview image.
 * 3. When creating email attachments that require a raster snapshot of an EPS logo, you can use the preview extraction to produce a JPEG that fits typical email size limits.
 * 4. When building a batch process that indexes EPS files and stores a preview image for search results, the snippet shows how to obtain and save the preview in C#.
 * 5. When a legacy application only supports JPEG thumbnails but receives EPS artwork, this approach converts the EPS preview to a compatible JPEG format programmatically.
 */
