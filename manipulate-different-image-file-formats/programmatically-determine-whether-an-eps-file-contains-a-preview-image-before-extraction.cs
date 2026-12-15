// HOW-TO: Check If EPS File Has Preview Image Before Extraction In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.eps";
        string outputPath = "output.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (var eps = (Aspose.Imaging.FileFormats.Eps.EpsImage)Aspose.Imaging.Image.Load(inputPath))
            {
                var previews = eps.PreviewImages;
                bool hasPreview = previews != null && previews.Length > 0;
                File.WriteAllText(outputPath, hasPreview ? "Preview image exists." : "No preview image.");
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
 * 1. When you need to verify that an incoming EPS design contains an embedded preview before attempting to extract or display it in a .NET application.
 * 2. When processing a batch of EPS files to generate thumbnails, you can skip files without preview images to avoid unnecessary processing.
 * 3. When validating user‑uploaded EPS documents on a web service, checking for a preview ensures the file meets the required visual preview standards.
 * 4. When converting EPS files to other formats, detecting a preview first helps decide whether to use the preview as a raster source or render the vector content.
 * 5. When logging or auditing graphic assets, recording whether each EPS file includes a preview image provides useful metadata for asset management systems.
 */
