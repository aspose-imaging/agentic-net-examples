// HOW-TO: Load CMX Image and Get Dimensions Using Aspose Imaging in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.cmx";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (var image = Image.Load(inputPath))
            {
                Console.WriteLine($"Loaded CMX image. Width: {image.Width}, Height: {image.Height}");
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
 * 1. When a developer needs to read a CorelDRAW CMX file in a .NET application to display its size before further processing.
 * 2. When an automated workflow must verify that a CMX vector file exists and retrieve its width and height for layout calculations.
 * 3. When converting legacy CMX drawings to other formats, the first step is to load the file and inspect its dimensions using Aspose.Imaging.
 * 4. When building a preview generator that shows basic metadata of CMX files, loading the image and reading its Width and Height is required.
 * 5. When troubleshooting image import errors, developers can use this code to confirm that the CMX file can be opened and its dimensions are read correctly.
 */
