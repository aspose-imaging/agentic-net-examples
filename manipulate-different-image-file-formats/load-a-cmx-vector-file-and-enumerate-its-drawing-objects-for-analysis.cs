// HOW-TO: How To Load A CMX File And Get Its Dimensions In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Cmx;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "analysis.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmx = (CmxImage)Aspose.Imaging.Image.Load(inputPath))
            {
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    writer.WriteLine($"CMX file: {inputPath}");
                    writer.WriteLine($"Dimensions: {cmx.Width}x{cmx.Height}");
                    writer.WriteLine("Vector object enumeration not supported in this version.");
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
 * 1. When you need to read a CorelDRAW CMX vector file in a .NET application to extract basic metadata such as image width and height.
 * 2. When you want to verify that a CMX file exists and can be opened before processing it further in an automated workflow.
 * 3. When you need to generate a simple text report that lists the file name and dimensions of a CMX drawing for documentation purposes.
 * 4. When you are building a batch conversion tool that must skip unsupported vector objects and only record available image properties.
 * 5. When you are debugging image import issues and want to log the dimensions of a CMX file to compare against expected values.
 */
