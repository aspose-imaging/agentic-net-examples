// HOW-TO: Convert PSD File to PDF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.psd";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    image.Save(outputPath, pdfOptions);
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
 * 1. When a designer needs to programmatically convert layered Photoshop PSD files to PDF documents for client review using Aspose.Imaging in C#.
 * 2. When an automated build pipeline must generate PDF reports from PSD assets without manual export in Adobe Photoshop, leveraging Aspose.Imaging for .NET.
 * 3. When a web service receives PSD uploads and must return a PDF version for preview in browsers that only support PDF, implemented in C# with Aspose.Imaging.
 * 4. When a desktop application needs to batch‑convert a folder of PSD images to PDF for printing or distribution, using Aspose.Imaging's Image.Load and Save methods.
 * 5. When a document management system stores source PSD files but requires PDF renditions for searchable indexing and compliance, achieved through Aspose.Imaging in C#.
 */
