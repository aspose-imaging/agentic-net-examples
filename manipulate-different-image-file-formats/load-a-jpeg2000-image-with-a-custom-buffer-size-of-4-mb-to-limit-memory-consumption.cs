// HOW-TO: Load JPEG2000 Image with 4 MB Buffer Size in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jp2";
            string outputPath = "output/output.jp2";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath, new LoadOptions() { BufferSizeHint = 4 }))
            {
                Jpeg2000Options options = new Jpeg2000Options();
                image.Save(outputPath, options);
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
 * 1. When processing very large JPEG2000 files on a server with limited RAM, you can set a 4 MB buffer to keep memory usage low.
 * 2. When building a desktop application that previews high‑resolution JPEG2000 images, using a small buffer prevents the UI from freezing due to excessive memory allocation.
 * 3. When converting JPEG2000 images in a batch job on a cloud VM with constrained resources, the BufferSizeHint ensures each image loads within the allocated memory budget.
 * 4. When integrating Aspose.Imaging into an IoT device that captures JPEG2000 photos, limiting the buffer size helps the device stay within its small memory footprint.
 * 5. When developing a web service that receives JPEG2000 uploads and re‑saves them, specifying a 4 MB buffer protects the service from out‑of‑memory errors during processing.
 */
