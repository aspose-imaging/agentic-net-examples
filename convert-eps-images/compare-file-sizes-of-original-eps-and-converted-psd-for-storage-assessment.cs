// HOW-TO: Compare EPS and PSD File Sizes After Conversion in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

namespace EPSToPSDSizeComparison
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output.psd";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new PsdOptions();
                    image.Save(outputPath, options);
                }

                long epsSize = new FileInfo(inputPath).Length;
                long psdSize = new FileInfo(outputPath).Length;

                Console.WriteLine($"EPS size: {epsSize} bytes");
                Console.WriteLine($"PSD size: {psdSize} bytes");
                Console.WriteLine($"Size difference: {psdSize - epsSize} bytes");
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
 * 1. When a developer needs to evaluate whether converting vector EPS artwork to layered PSD files will increase storage requirements for a digital asset management system.
 * 2. When a migration script must verify that saved PSD versions of EPS designs stay within allocated disk quotas before bulk uploading to a cloud repository.
 * 3. When a build pipeline wants to log the size difference between original EPS logos and their PSD counterparts to decide if compression or alternative formats are needed.
 * 4. When an application audits image assets to ensure that converting EPS to PSD does not exceed the maximum file size limits of a printing workflow.
 * 5. When a developer is creating a report on the impact of format conversion on file size for budgeting storage costs in a media production environment.
 */
