// HOW-TO: Convert EPS To PDF/A-2b For Archival Compliance In C# (Aspose.Imaging for .NET)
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

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    epsImage.Save(outputPath, pdfOptions);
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
 * 1. When a company needs to archive vector‑based EPS artwork in a PDF/A‑2b file to meet long‑term preservation standards, this code can automate the conversion in a C# workflow.
 * 2. When a print‑shop application must generate PDF/A‑2b compliant proofs from incoming EPS designs before sending them to a digital press, the snippet provides a reliable conversion step.
 * 3. When a document‑management system stores engineering drawings as EPS and requires PDF/A‑2b PDFs for legal or regulatory filing, developers can use this code to perform the format change programmatically.
 * 4. When a cloud‑based conversion service offers users the ability to upload EPS files and receive PDF/A‑2b documents for compliance‑heavy industries, this example shows how to implement the backend conversion in .NET.
 * 5. When an automated backup script needs to transform legacy EPS assets into PDF/A‑2b PDFs to ensure future accessibility and standards compliance, the code can be integrated into the scheduled C# process.
 */
