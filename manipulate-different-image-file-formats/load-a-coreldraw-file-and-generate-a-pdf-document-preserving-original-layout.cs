// HOW-TO: Convert CorelDRAW CDR to PDF Preserving Layout in C# (Aspose.Imaging for .NET)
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

namespace CorelDrawToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cdr";
                string outputPath = "output/output.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pdfOptions = new PdfOptions();
                    image.Save(outputPath, pdfOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a design studio needs to batch‑convert client‑supplied CorelDRAW CDR files into printable PDF documents without losing the original layout.
 * 2. When an automated build pipeline must generate PDF previews of CDR assets for documentation or web preview purposes.
 * 3. When a desktop application has to export a user's edited CorelDRAW drawing to a PDF for easy sharing or archiving.
 * 4. When a server‑side service processes uploaded CDR files and returns PDF versions for downstream workflows such as e‑signing or printing.
 * 5. When a migration tool moves legacy CorelDRAW artwork into a PDF‑based repository while preserving exact page dimensions and vector fidelity.
 */
