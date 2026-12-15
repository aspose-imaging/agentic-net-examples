// HOW-TO: Convert PNG to SVG and Export High Resolution PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
            string pngPath = "Input/input.png";
            string svgPath = "Output/output.svg";
            string pdfPath = "Output/output.pdf";

            if (!File.Exists(pngPath))
            {
                Console.Error.WriteLine($"File not found: {pngPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(svgPath));
            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath));

            using (Image pngImage = Image.Load(pngPath))
            {
                using (SvgOptions svgOptions = new SvgOptions())
                {
                    pngImage.Save(svgPath, svgOptions);
                }
            }

            using (Image svgImage = Image.Load(svgPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    pdfOptions.ResolutionSettings = new ResolutionSetting(300, 300);
                    pdfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height
                    };
                    svgImage.Save(pdfPath, pdfOptions);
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
 * 1. When a developer needs to embed a raster logo from a PNG into a vector‑based PDF for print‑ready documents.
 * 2. When an application must transform user‑uploaded PNG icons into scalable SVG graphics before generating a PDF catalog.
 * 3. When a reporting tool requires converting PNG charts to SVG to preserve quality when rendering them in a high‑resolution PDF.
 * 4. When a web service needs to provide downloadable PDFs that contain vector versions of PNG images for better scaling on different devices.
 * 5. When automating batch processing of PNG assets to create SVG files and then produce 300 DPI PDFs for archival or compliance purposes.
 */
