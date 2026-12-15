// HOW-TO: Asynchronously Convert CorelDRAW CDR to PDF in C# for Responsive UI (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static async Task Main()
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            await Task.Run(() =>
            {
                using (Image image = Image.Load(inputPath))
                {
                    var pdfOptions = new PdfOptions();
                    image.Save(outputPath, pdfOptions);
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a desktop application needs to load a CorelDRAW file and generate a PDF without freezing the UI, this async conversion can be used.
 * 2. When a web service processes user‑uploaded CDR files and must return PDFs quickly while keeping the request thread free, the pattern applies.
 * 3. When an automated batch job runs in the background to convert large numbers of CDR drawings to PDFs without blocking other scheduled tasks, this code is suitable.
 * 4. When a WPF or WinForms program lets users preview a CDR document as a PDF preview pane, the asynchronous save ensures smooth interaction.
 * 5. When integrating Aspose.Imaging into a mobile‑friendly .NET MAUI app that converts design files to PDF on the device, using Task.Run keeps the UI responsive.
 */
