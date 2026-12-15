// HOW-TO: Extract Each Page From Multi-Page SVG And Save As Separate EMF Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
            string inputPath = "input.svg";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    int pageCount = multipage.PageCount;
                    for (int i = 0; i < pageCount; i++)
                    {
                        Image pageImage = multipage.Pages[i];
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.emf");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        EmfOptions options = new EmfOptions();
                        pageImage.Save(outputPath, options);
                        pageImage.Dispose();
                    }
                }
                else
                {
                    string outputPath = Path.Combine(outputDir, "page_1.emf");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    EmfOptions options = new EmfOptions();
                    image.Save(outputPath, options);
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
 * 1. When you need to convert a multi-page SVG diagram into individual EMF files for use in Microsoft Office documents.
 * 2. When you must programmatically split a complex SVG illustration into separate vector pages for printing or editing in vector graphics tools.
 * 3. When an application generates SVG reports with multiple pages and you need to export each page as a Windows Metafile for high-quality scaling.
 * 4. When you want to automate the extraction of SVG layers into standalone EMF assets for inclusion in a .NET reporting system.
 * 5. When you are migrating legacy SVG assets to EMF format to maintain vector fidelity in a Windows-based workflow.
 */
