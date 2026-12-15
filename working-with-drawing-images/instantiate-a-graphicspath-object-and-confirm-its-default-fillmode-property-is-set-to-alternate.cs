// HOW-TO: Check Default FillMode of GraphicsPath in Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var graphicsPath = new GraphicsPath();
            var defaultFillMode = graphicsPath.FillMode;
            Console.WriteLine($"Default FillMode: {defaultFillMode}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to verify the initial fill rule of a GraphicsPath before drawing complex polygons with Aspose.Imaging in C#.
 * 2. When debugging a custom rendering pipeline that depends on the FillMode setting of a newly created GraphicsPath object.
 * 3. When building a library that conditionally changes the FillMode based on user preferences and must confirm the default state first.
 * 4. When ensuring compatibility with legacy code that assumes the default FillMode of a GraphicsPath is Alternate.
 * 5. When writing unit tests to confirm that a freshly instantiated GraphicsPath starts with the expected FillMode value.
 */
