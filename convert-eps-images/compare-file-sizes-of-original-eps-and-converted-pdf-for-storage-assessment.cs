// HOW-TO: Compare EPS and PDF File Sizes After Conversion in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new PdfOptions());
            }

            long epsSize = new FileInfo(inputPath).Length;
            long pdfSize = new FileInfo(outputPath).Length;

            Console.WriteLine($"EPS file size: {epsSize} bytes");
            Console.WriteLine($"PDF file size: {pdfSize} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to evaluate whether converting legacy EPS artwork to PDF reduces storage requirements for a digital asset library.
 * 2. When performing a batch migration of vector graphics and want to log the size difference between the original EPS files and the generated PDFs for cost analysis.
 * 3. When building a document management system that must enforce maximum file size limits and you need to compare EPS and PDF sizes before accepting uploads.
 * 4. When creating a reporting tool that tracks how much space is saved by converting EPS logos to PDF for web publishing.
 * 5. When troubleshooting storage issues on a server and want to quickly measure the impact of converting EPS files to PDFs using Aspose.Imaging in a C# application.
 */
