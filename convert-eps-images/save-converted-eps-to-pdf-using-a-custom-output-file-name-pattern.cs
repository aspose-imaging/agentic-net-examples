// HOW-TO: Convert EPS to PDF with Custom Output Filename in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample_converted.pdf";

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
 * 1. When a publishing system needs to transform vector EPS artwork into PDF for client delivery while naming the files according to a specific pattern.
 * 2. When an automated build pipeline must generate PDF previews of EPS logos and store them in a designated output folder.
 * 3. When a web service receives EPS uploads and must convert them to PDF on the server using Aspose.Imaging for further processing.
 * 4. When a desktop application allows users to select an EPS file and save it as a PDF with a custom filename chosen by the user.
 * 5. When a batch job processes a directory of EPS files, converting each to PDF and creating corresponding output files in a separate folder.
 */
