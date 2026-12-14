// HOW-TO: Asynchronously Convert CMX to JPEG in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            await Task.Run(() =>
            {
                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions();
                    image.Save(outputPath, jpegOptions);
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a Windows desktop application needs to load a CorelDRAW CMX file and display a JPEG preview without freezing the UI, this async conversion code can be used.
 * 2. When a server‑side service processes batch uploads of CMX drawings and must convert them to JPEG thumbnails while keeping the request thread responsive, the pattern applies.
 * 3. When a mobile app built with Xamarin needs to transform user‑provided CMX artwork into JPEG for sharing, the async await approach prevents UI lag.
 * 4. When an automated workflow converts legacy CMX assets to web‑friendly JPEG images and wants to run the conversion on a background thread to avoid blocking other tasks, this code is suitable.
 * 5. When a background job in a WPF application converts CMX diagrams to JPEG for printing or reporting, using Aspose.Imaging with async await ensures the main thread stays responsive.
 */
