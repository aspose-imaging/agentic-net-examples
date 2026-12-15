// HOW-TO: Extract PDF Pages As EMF Vector Images Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.FileFormats.Emf.Graphics;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.pdf";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (Image pdfImage = Image.Load(inputPath))
            {
                if (pdfImage is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        using (Image page = multipage.Pages[i])
                        {
                            string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.emf");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                            using (var emfOptions = new EmfOptions())
                            {
                                emfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                                {
                                    BackgroundColor = Color.White,
                                    PageWidth = page.Width,
                                    PageHeight = page.Height
                                };
                                page.Save(outputPath, emfOptions);
                            }
                        }
                    }
                }
                else
                {
                    string outputPath = Path.Combine(outputDirectory, "page_1.emf");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (var emfOptions = new EmfOptions())
                    {
                        emfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = pdfImage.Width,
                            PageHeight = pdfImage.Height
                        };
                        pdfImage.Save(outputPath, emfOptions);
                    }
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
 * 1. When you need to convert each page of a PDF containing vector graphics into separate EMF files for high‑quality scaling in a Windows application.
 * 2. When you want to generate editable vector thumbnails of PDF pages for inclusion in reports or design tools.
 * 3. When you must preserve the original vector data while extracting PDF pages for later editing in Microsoft Office or CAD software.
 * 4. When you are building a batch process that extracts and archives each PDF page as an EMF image for document management systems.
 * 5. When you require programmatic conversion of PDF pages to EMF to maintain crisp lines and colors for printing or print previews.
 */
