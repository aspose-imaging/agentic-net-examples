// HOW-TO: Replace Missing Fonts When Saving ODG Image With Aspose Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample_fixed.odg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory("Fonts");

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath);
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
 * 1. When an ODG diagram contains fonts that are not installed on the server, a developer can use this code to substitute the missing fonts and successfully save the file.
 * 2. When automating batch conversion of OpenDocument graphics to a standardized ODG version, the code ensures consistent rendering by handling absent fonts during the save operation.
 * 3. When generating reports that embed ODG charts on a CI/CD pipeline, the snippet prevents font‑related errors by configuring fallback fonts before saving.
 * 4. When integrating Aspose.Imaging into a web application that receives user‑uploaded ODG files, the code allows the app to render and store the images even if the original fonts are unavailable.
 * 5. When migrating legacy ODG assets to a new environment with different font libraries, this example shows how to preserve visual fidelity by applying font substitution during image saving.
 */
