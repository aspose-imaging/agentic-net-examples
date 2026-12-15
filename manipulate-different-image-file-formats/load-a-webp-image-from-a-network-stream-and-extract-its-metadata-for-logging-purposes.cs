// HOW-TO: Load WebP Image from URL Stream and Read Metadata in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string url = "https://example.com/sample.webp";

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                using (var stream = httpClient.GetStreamAsync(url).GetAwaiter().GetResult())
                {
                    using (var webpImage = Image.Load(stream) as WebPImage)
                    {
                        if (webpImage == null)
                        {
                            Console.Error.WriteLine("Failed to load WebP image.");
                            return;
                        }

                        Console.WriteLine($"Format: {webpImage.FileFormat}");
                        Console.WriteLine($"Width: {webpImage.Width}");
                        Console.WriteLine($"Height: {webpImage.Height}");
                        Console.WriteLine($"BitsPerPixel: {webpImage.BitsPerPixel}");
                        Console.WriteLine($"Frames: {webpImage.Pages?.Length ?? 0}");
                    }
                }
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
 * 1. When you need to log the dimensions and format of a WebP image downloaded from a remote server for analytics.
 * 2. When you want to verify that a WebP file retrieved via HTTP meets expected pixel depth before processing it further.
 * 3. When an application must extract basic metadata such as width, height, and bit depth from user‑provided WebP URLs for validation.
 * 4. When you are building a monitoring tool that records image properties of WebP assets served by a CDN.
 * 5. When you need to ensure a streamed WebP image can be loaded successfully and its frame count is captured for debugging animated WebP files.
 */
