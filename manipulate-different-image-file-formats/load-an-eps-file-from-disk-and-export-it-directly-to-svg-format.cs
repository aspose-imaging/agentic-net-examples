// HOW-TO: Convert EPS File To SVG Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

namespace EpsToSvg
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new SvgOptions());
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to display a high‑resolution EPS logo on a web page that only supports SVG, you can convert the EPS to SVG with this code.
 * 2. When integrating a design workflow that receives EPS assets from designers and must store them as scalable SVG files for downstream processing, this snippet automates the conversion.
 * 3. When building a C# desktop application that imports EPS illustrations and exports them to SVG for editing in vector‑graphics editors, the code provides a simple one‑step conversion.
 * 4. When creating an automated build script that validates the presence of EPS files and generates corresponding SVG versions for documentation generation, this example shows how to perform the conversion programmatically.
 * 5. When developing a server‑side service that receives EPS uploads via an API and needs to return SVG responses for client‑side rendering, the code demonstrates the required load‑and‑save operation.
 */
