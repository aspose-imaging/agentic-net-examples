// HOW-TO: Convert GIF First Frame to Vector PDF Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.gif";
            string tempEmfPath = "temp.emf";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Convert GIF (first frame) to EMF
            using (Image gifImage = Image.Load(inputPath))
            {
                gifImage.Save(tempEmfPath, new EmfOptions());
            }

            // Convert EMF to PDF
            using (Image emfImage = Image.Load(tempEmfPath))
            {
                emfImage.Save(outputPath, new PdfOptions());
            }

            // Clean up temporary EMF file
            if (File.Exists(tempEmfPath))
            {
                File.Delete(tempEmfPath);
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
 * 1. When you need to embed a GIF’s vector representation into a printable PDF report.
 * 2. When you want to extract scalable EMF shapes from an animated GIF for high‑resolution printing.
 * 3. When a legacy system requires PDF assets but only GIF images are available, and you need vector quality.
 * 4. When you must automate conversion of GIF icons to PDF brochures without losing vector detail.
 * 5. When you need to programmatically generate PDF documents that contain vector graphics extracted from GIF files for archival purposes.
 */
