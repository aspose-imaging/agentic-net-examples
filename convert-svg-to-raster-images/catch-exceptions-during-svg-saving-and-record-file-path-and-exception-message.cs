// HOW-TO: How To Save PNG As SVG With Error Handling In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
            string inputPath = "input.png";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new SvgOptions();

                try
                {
                    image.Save(outputPath, options);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving SVG for file {outputPath}: {ex.Message}");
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
 * 1. When you need to convert a PNG file to SVG in a .NET application while ensuring the program logs any failures and continues running.
 * 2. When your service processes user‑uploaded images and must create the output folder automatically before saving the SVG.
 * 3. When you want to verify that the source image exists and provide a clear error message if it is missing.
 * 4. When you must catch and record specific exceptions that occur during the Aspose.Imaging Save operation to aid debugging.
 * 5. When you are building a batch conversion tool that should handle individual file errors without stopping the entire process.
 */
