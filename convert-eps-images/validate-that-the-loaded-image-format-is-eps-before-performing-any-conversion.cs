// HOW-TO: Convert EPS to PDF with Format Validation in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.eps";
            string outputPath = "Output\\sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (!(image is EpsImage))
                {
                    Console.Error.WriteLine("Loaded image is not EPS.");
                    return;
                }

                EpsImage epsImage = (EpsImage)image;
                epsImage.Save(outputPath, new PdfOptions());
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
 * 1. When you need to ensure an uploaded file is a genuine EPS before converting it to a PDF in a C# web application.
 * 2. When automating batch processing of vector graphics where only EPS files should be transformed into PDF documents using Aspose.Imaging.
 * 3. When building a document workflow that validates the source format to prevent errors while generating printable PDFs from EPS assets.
 * 4. When integrating image conversion into a Windows service that checks file existence and type before saving EPS as PDF.
 * 5. When creating a desktop utility that safely converts user‑selected EPS files to PDFs, handling missing files and format mismatches gracefully.
 */
