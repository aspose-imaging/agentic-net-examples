// HOW-TO: How To Handle Error Saving BMP To Read‑Only Stream In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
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
        const string outputPath = "output/output.bmp";

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a simple BMP image in memory
            var bmpOptions = new BmpOptions();
            using (Image image = Image.Create(bmpOptions, 100, 100))
            {
                // Ensure the output file exists so we can open it as read‑only
                using (var createStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Create an empty placeholder file
                }

                // Open the file as a read‑only stream
                using (var readOnlyStream = new FileStream(outputPath, FileMode.Open, FileAccess.Read))
                {
                    // Attempt to save the image to the read‑only stream (will raise an exception)
                    image.Save(readOnlyStream);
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
 * 1. When a program needs to generate a BMP image and write it to a file that might already be opened as read‑only by another process.
 * 2. When you want your image‑processing code to catch and report permission errors instead of crashing when the destination file is locked.
 * 3. When deploying an application that saves BMP files to a network share with restricted write permissions and you must handle the resulting exception.
 * 4. When writing unit tests that deliberately save to a read‑only stream to verify your error‑handling logic works correctly.
 * 5. When integrating Aspose.Imaging into a workflow that must log detailed error messages if saving a BMP fails due to insufficient file access rights.
 */
