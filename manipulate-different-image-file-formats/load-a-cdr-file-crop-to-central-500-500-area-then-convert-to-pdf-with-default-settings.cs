// HOW-TO: Crop Central 500x500 Area From CDR And Save As PDF In C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine("Input", "sample.cdr");
            string outputPath = Path.Combine("Output", "output.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int cropWidth = 500;
                int cropHeight = 500;
                int x = (image.Width - cropWidth) / 2;
                int y = (image.Height - cropHeight) / 2;
                Rectangle cropRect = new Rectangle(x, y, cropWidth, cropHeight);
                image.Crop(cropRect);
                PdfOptions pdfOptions = new PdfOptions();
                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract a specific region from a CorelDRAW file and embed it in a PDF report.
 * 2. When generating thumbnails of a fixed size from CDR designs for preview galleries.
 * 3. When preparing a printable PDF that contains only the central portion of a large CDR illustration.
 * 4. When automating batch conversion of CDR files to PDFs while focusing on a consistent central crop.
 * 5. When integrating CDR content into a document workflow that requires PDF output with a predefined crop area.
 */
