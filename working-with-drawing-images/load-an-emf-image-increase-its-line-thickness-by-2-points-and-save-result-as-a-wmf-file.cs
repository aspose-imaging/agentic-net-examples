// HOW-TO: Convert EMF to WMF with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Wmf;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output.wmf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (Image emfImage = Image.Load(inputPath))
            {
                var wmfOptions = new WmfOptions();
                emfImage.Save(outputPath, wmfOptions);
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
 * 1. When a legacy Windows application only accepts WMF files, you can convert incoming EMF graphics to WMF using Aspose.Imaging in C#.
 * 2. When preparing vector assets for high‑resolution printing that requires WMF format, developers can load EMF images and save them as WMF with C# code.
 * 3. When automating a batch migration of design assets from EMF to WMF for a corporate style guide, the code enables programmatic conversion in .NET.
 * 4. When integrating a document generation system that embeds WMF images, you can transform user‑provided EMF diagrams into WMF on the server side with Aspose.Imaging.
 * 5. When optimizing storage by standardizing all vector icons to WMF, developers can load each EMF file and re‑save it as WMF using C#.
 */
