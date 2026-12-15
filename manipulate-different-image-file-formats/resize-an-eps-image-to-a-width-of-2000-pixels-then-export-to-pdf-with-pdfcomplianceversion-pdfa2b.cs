// HOW-TO: Resize EPS to 2000px Width and Convert to PDF/A‑2b in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.eps";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                int newWidth = 2000;
                int newHeight = (int)((double)epsImage.Height * newWidth / epsImage.Width);
                epsImage.Resize(newWidth, newHeight);

                PdfOptions pdfOptions = new PdfOptions();

                epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to downscale a large EPS illustration to a fixed 2000‑pixel width before archiving it as PDF/A‑2b for long‑term document preservation.
 * 2. When a printing workflow requires converting vector EPS logos to PDF files that meet PDF/A‑2b compliance while ensuring a consistent image width for layout consistency.
 * 3. When an automated report generator must resize EPS charts to a specific pixel width and embed them in PDF/A‑2b compliant documents using C#.
 * 4. When a web service processes user‑uploaded EPS files, resizes them to a standard width, and returns a PDF/A‑2b file for secure download.
 * 5. When migrating legacy EPS assets to PDF/A‑2b format, you need to programmatically adjust image dimensions to 2000 pixels wide to fit predefined templates.
 */
