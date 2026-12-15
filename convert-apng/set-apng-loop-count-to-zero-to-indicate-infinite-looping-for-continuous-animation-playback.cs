// HOW-TO: Set APNG Loop Count to Infinite for Continuous Animation in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.apng";
            string outputPath = "output\\output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (ApngImage apngImage = (ApngImage)Image.Load(inputPath))
            {
                apngImage.LoopCount = 0; // infinite looping
                apngImage.Save(outputPath);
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
 * 1. When you need an animated PNG that repeats forever on a website or mobile app.
 * 2. When creating a looping banner or splash screen that should never stop playing.
 * 3. When generating a GIF‑like animation for UI feedback that must run continuously without manual restart.
 * 4. When preparing assets for digital signage where the APNG must loop endlessly.
 * 5. When converting existing APNG files to ensure they play infinitely on platforms that respect the loop count metadata.
 */
