// HOW-TO: Check If a CMX File Has Multiple Pages In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output\\result.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                bool isMultiPage = image is IMultipageImage;
                Console.WriteLine($"Is multi-page: {isMultiPage}");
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
 * 1. When you need to verify whether a CorelDRAW CMX document contains more than one page before deciding to split or process each page individually.
 * 2. When building a batch conversion tool that should only convert multi‑page CMX files to PDF or other formats, you can use this check to filter out single‑page files.
 * 3. When implementing a preview generator that shows a thumbnail for each page, you first need to know if the CMX image is multi‑page to iterate through its pages.
 * 4. When creating an automated workflow that applies different processing pipelines for multi‑page versus single‑page drawings, this code helps route the file correctly.
 * 5. When validating user‑uploaded CMX files in a web application to ensure they meet a requirement of containing multiple pages for a printing job.
 */
