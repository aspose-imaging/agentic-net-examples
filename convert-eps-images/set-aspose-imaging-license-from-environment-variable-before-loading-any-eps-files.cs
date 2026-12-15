// HOW-TO: Load EPS and Convert to PDF Using Env Variable License in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output/output.pdf";

            string licensePath = Environment.GetEnvironmentVariable("ASPOSE_IMAGING_LICENSE");
            if (!string.IsNullOrEmpty(licensePath))
            {
                var license = new Aspose.Imaging.License();
                license.SetLicense(licensePath);
            }

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = (Aspose.Imaging.FileFormats.Eps.EpsImage)Aspose.Imaging.Image.Load(inputPath))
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

/*
 * Real-World Use Cases:
 * 1. When you need to automate conversion of vector EPS artwork to PDF in a CI pipeline while keeping the Aspose.Imaging license secure in an environment variable.
 * 2. When a desktop application must load EPS files on different machines without hard‑coding the license path, using an environment variable to apply the Aspose.Imaging license at runtime.
 * 3. When a server‑side service processes user‑uploaded EPS files and generates PDF reports, ensuring the license is loaded before any image operations to avoid evaluation limitations.
 * 4. When you want to create a batch script that converts multiple EPS files to PDFs on a build server, and you prefer to manage the license centrally via an environment variable for easier deployment.
 * 5. When integrating Aspose.Imaging into a Docker container, you can set the license path as an environment variable so the container can safely convert EPS to PDF without exposing the license file path in code.
 */
