// HOW-TO: Batch Convert EPS to PDF with Confidential Watermark in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.eps");

            foreach (string file in files)
            {
                string inputPath = file;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(file) + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
                {
                    Graphics graphics = new Graphics(epsImage);
                    Font font = new Font("Arial", 48);
                    SolidBrush brush = new SolidBrush(Color.Yellow);
                    PointF point = new PointF(epsImage.Width - 300, epsImage.Height - 60);
                    graphics.DrawString("CONFIDENTIAL", font, brush, point);

                    epsImage.Save(outputPath, new PdfOptions());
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
 * 1. When a company needs to automatically turn a folder of EPS design files into PDF documents while marking each as confidential.
 * 2. When a legal team wants to generate PDF versions of vector drawings and embed a "CONFIDENTIAL" stamp before sharing them externally.
 * 3. When an automated build pipeline must convert EPS assets to PDFs and add a watermark to comply with data‑security policies.
 * 4. When a desktop application processes multiple EPS logos, converts them to PDFs, and applies a yellow confidential label for internal use.
 * 5. When a document management system requires batch conversion of EPS files to PDF with a visible watermark to prevent unauthorized distribution.
 */
