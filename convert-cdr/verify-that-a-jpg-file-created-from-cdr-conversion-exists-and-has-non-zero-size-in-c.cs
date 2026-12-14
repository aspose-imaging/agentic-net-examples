// HOW-TO: Check If JPG Created From CDR Conversion Exists And Is Not Empty In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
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
            string inputPath = "input.cdr";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions();
                image.Save(outputPath, options);
            }

            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine("JPG file created successfully and has non-zero size.");
                }
                else
                {
                    Console.Error.WriteLine("JPG file size is zero.");
                }
            }
            else
            {
                Console.Error.WriteLine($"File not found: {outputPath}");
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
 * 1. When you need to confirm that a CorelDRAW (CDR) file was successfully converted to a JPEG and the output file is actually written to disk.
 * 2. When an automated batch process must validate each generated JPEG after converting multiple CDR files to ensure no empty files are produced.
 * 3. When integrating Aspose.Imaging into a C# application you want to log an error if the conversion result is missing or has zero bytes.
 * 4. When building a CI/CD pipeline that checks image assets after conversion to guarantee they are usable in downstream publishing steps.
 * 5. When troubleshooting a conversion workflow and you need to programmatically verify the existence and size of the JPEG before further image processing.
 */
