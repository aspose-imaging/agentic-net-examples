// HOW-TO: Apply Emboss Filter With Swappable Kernels Using Dependency Injection In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        const string inputPath = "input.jpg";
        const string outputPath = "output\\output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            IEmbossKernelProvider kernelProvider = GetKernelProvider();
            double[,] kernel = kernelProvider.GetKernel();

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);
                var jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static IEmbossKernelProvider GetKernelProvider()
    {
        bool usePredefined = true; // set to false to use custom kernel
        if (usePredefined)
        {
            return new PredefinedEmbossKernelProvider(PredefinedEmbossKernelProvider.KernelType.Emboss3x3);
        }
        else
        {
            return new CustomEmbossKernelProvider();
        }
    }
}

interface IEmbossKernelProvider
{
    double[,] GetKernel();
}

class PredefinedEmbossKernelProvider : IEmbossKernelProvider
{
    public enum KernelType { Emboss3x3, Emboss5x5 }

    private readonly KernelType _type;

    public PredefinedEmbossKernelProvider(KernelType type)
    {
        _type = type;
    }

    public double[,] GetKernel()
    {
        switch (_type)
        {
            case KernelType.Emboss3x3:
                return Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3;
            case KernelType.Emboss5x5:
                return Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss5x5;
            default:
                throw new NotSupportedException();
        }
    }
}

class CustomEmbossKernelProvider : IEmbossKernelProvider
{
    public double[,] GetKernel()
    {
        return new double[,]
        {
            { -2, -1, 0 },
            { -1, 1, 1 },
            { 0, 1, 2 }
        };
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to apply an emboss effect to user‑uploaded JPEG photos and want to switch between built‑in and custom kernels without changing the processing code.
 * 2. When building a photo‑editing web service that must support different emboss styles (3×3 or 5×5) selected at runtime via configuration.
 * 3. When creating a batch‑processing tool that processes images from a folder and requires the ability to test new custom emboss kernels without recompiling.
 * 4. When integrating Aspose.Imaging into a .NET application that lets end‑users choose between preset and personalized emboss effects for product images.
 * 5. When developing a plug‑in architecture where third‑party developers can provide their own emboss kernels and the main app loads them through dependency injection.
 */
