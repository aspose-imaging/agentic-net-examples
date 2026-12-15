// HOW-TO: Load JPEG2000 Image With Limited Buffer And Get Resolution In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jp2";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            var loadOptions = new LoadOptions { BufferSizeHint = 10 };

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                Console.WriteLine($"Resolution: {image.Width}x{image.Height}");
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
 * 1. When processing large JPEG2000 files on a server with constrained memory, you can load the image using a small buffer and read its dimensions.
 * 2. When building a thumbnail generator that first needs to know the original image size before scaling, this code quickly retrieves width and height without loading the full image.
 * 3. When validating uploaded medical imaging files that are often JPEG2000 to ensure they meet size requirements, you can load them with a limited buffer and check resolution.
 * 4. When creating a batch script that logs image resolutions for inventory or reporting, this approach reads each JPEG2000 file efficiently.
 * 5. When developing a mobile or IoT application where memory is scarce, using BufferSizeHint allows safe loading of JPEG2000 images to display their resolution.
 */
