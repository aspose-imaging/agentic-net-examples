---
name: converting-wmf-and-emf
description: C# examples for Converting WMF and EMF using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Converting WMF and EMF

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Converting WMF and EMF** category.
This folder contains standalone C# examples for Converting WMF and EMF operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (29/29 files)
- `using System.IO;` (29/29 files)
- `using Aspose.Imaging;` (29/29 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (27/29 files) ← category-specific
- `using Aspose.Imaging.Sources;` (5/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (5/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (4/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (4/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Wmf;` (3/29 files) ← category-specific
- `using System.Net.Http;` (2/29 files)
- `using Aspose.Imaging.FileFormats.Emf;` (2/29 files) ← category-specific
- `using System.Threading.Tasks;` (2/29 files)
- `using System.IO.Compression;` (1/29 files)
- `using System.Drawing.Drawing2D;` (1/29 files)
- `using System.Drawing.Text;` (1/29 files)
- `using Aspose.Imaging.FileFormats.Bmp;` (1/29 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-wmf-file-from-disk-and-save-it-as-a-high-resolution-png-image.cs](./load-a-wmf-file-from-disk-and-save-it-as-a-high-resolution-png-image.cs) | `PngOptions`, `WmfRasterizationOptions` | Load a WMF file from disk and save it as a high‑resolution PNG image. |
| [load-an-emf-image-from-a-memory-stream-and-export-it-to-tiff-with-lzw-compression.cs](./load-an-emf-image-from-a-memory-stream-and-export-it-to-tiff-with-lzw-compression.cs) | `TiffOptions` | Load an EMF image from a memory stream and export it to TIFF with LZW compressio... |
| [load-wmf-from-a-url-stream-and-save-it-directly-to-a-byte-array-in-bmp-format.cs](./load-wmf-from-a-url-stream-and-save-it-directly-to-a-byte-array-in-bmp-format.cs) | `BmpOptions` | Load WMF from a URL stream and save it directly to a byte array in BMP format. |
| [load-wmf-from-a-compressed-zip-archive-and-convert-each-entry-to-bmp-format.cs](./load-wmf-from-a-compressed-zip-archive-and-convert-each-entry-to-bmp-format.cs) |  | Load WMF from a compressed zip archive and convert each entry to BMP format. |
| [load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs](./load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs) | `PngOptions` | Load EMF from a network stream, convert to PNG, and write output directly to res... |
| [convert-wmf-to-png-while-preserving-metadata-such-as-author-and-creation-date.cs](./convert-wmf-to-png-while-preserving-metadata-such-as-author-and-creation-date.cs) | `PngOptions` | Convert WMF to PNG while preserving metadata such as author and creation date. |
| [convert-wmf-to-png-with-transparent-background-ensuring-the-alpha-channel-is-retained.cs](./convert-wmf-to-png-with-transparent-background-ensuring-the-alpha-channel-is-retained.cs) | `PngOptions`, `WmfRasterizationOptions` | Convert WMF to PNG with transparent background, ensuring the alpha channel is re... |
| [convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs](./convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs) | `PngOptions`, `WmfRasterizationOptions` | Convert a WMF file to PNG and apply a custom scaling factor of 0.5 during raster... |
| [resize-a-wmf-image-during-conversion-to-png-setting-width-and-height-to-800-pixels-each.cs](./resize-a-wmf-image-during-conversion-to-png-setting-width-and-height-to-800-pixels-each.cs) | `PngOptions`, `WmfRasterizationOptions` | Resize a WMF image during conversion to PNG, setting width and height to 800 pix... |
| [set-dpi-to-300-when-rasterizing-wmf-to-jpeg-to-improve-print-quality.cs](./set-dpi-to-300-when-rasterizing-wmf-to-jpeg-to-improve-print-quality.cs) | `JpegOptions`, `WmfRasterizationOptions` | Set DPI to 300 when rasterizing WMF to JPEG to improve print quality. |
| [convert-wmf-to-jpeg-with-progressive-encoding-to-enable-incremental-loading-in-browsers.cs](./convert-wmf-to-jpeg-with-progressive-encoding-to-enable-incremental-loading-in-browsers.cs) | `JpegOptions` | Convert WMF to JPEG with progressive encoding to enable incremental loading in b... |
| [convert-wmf-to-pdf-embedding-the-vector-data-to-retain-scalability-in-the-resulting-document.cs](./convert-wmf-to-pdf-embedding-the-vector-data-to-retain-scalability-in-the-resulting-document.cs) | `PdfOptions` | Convert WMF to PDF, embedding the vector data to retain scalability in the resul... |
| [convert-wmf-to-bmp-with-24-bit-color-depth-to-ensure-full-color-representation.cs](./convert-wmf-to-bmp-with-24-bit-color-depth-to-ensure-full-color-representation.cs) | `BmpOptions` | Convert WMF to BMP with 24‑bit color depth to ensure full color representation. |
| [convert-emf-to-png-using-anti-aliasing-to-smooth-edges-and-improve-visual-fidelity.cs](./convert-emf-to-png-using-anti-aliasing-to-smooth-edges-and-improve-visual-fidelity.cs) | `PngOptions`, `VectorRasterizationOptions` | Convert EMF to PNG using anti‑aliasing to smooth edges and improve visual fideli... |
| [convert-emf-to-png-and-embed-icc-color-profile-for-consistent-display-across-devices.cs](./convert-emf-to-png-and-embed-icc-color-profile-for-consistent-display-across-devices.cs) | `PngOptions` | Convert EMF to PNG and embed ICC color profile for consistent display across dev... |
| [use-a-custom-color-profile-when-converting-emf-to-jpeg-to-maintain-color-accuracy.cs](./use-a-custom-color-profile-when-converting-emf-to-jpeg-to-maintain-color-accuracy.cs) | `JpegOptions` | Use a custom color profile when converting EMF to JPEG to maintain color accurac... |
| [export-emf-as-a-high-quality-jpeg-using-a-quality-setting-of-95-percent.cs](./export-emf-as-a-high-quality-jpeg-using-a-quality-setting-of-95-percent.cs) | `JpegOptions` | Export EMF as a high‑quality JPEG using a quality setting of 95 percent. |
| [apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs](./apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs) | `JpegOptions`, `VectorRasterizationOptions` | Apply a custom background color when converting transparent EMF files to JPEG fo... |
| [convert-emf-to-gif-with-a-limited-color-palette-of-256-colors.cs](./convert-emf-to-gif-with-a-limited-color-palette-of-256-colors.cs) | `GifOptions` | Convert EMF to GIF with a limited color palette of 256 colors. |
| [convert-emf-to-jpeg-and-embed-exif-metadata-for-camera-information.cs](./convert-emf-to-jpeg-and-embed-exif-metadata-for-camera-information.cs) | `JpegImage`, `JpegOptions` | Convert EMF to JPEG and embed EXIF metadata for camera information. |
| [apply-a-grayscale-filter-during-conversion-of-emf-to-bmp-to-produce-monochrome-output.cs](./apply-a-grayscale-filter-during-conversion-of-emf-to-bmp-to-produce-monochrome-output.cs) | `BmpOptions`, `Graphics`, `RasterImage` | Apply a grayscale filter during conversion of EMF to BMP to produce monochrome o... |
| [export-emf-to-tiff-using-ccitt-group-4-compression-for-black-and-white-images.cs](./export-emf-to-tiff-using-ccitt-group-4-compression-for-black-and-white-images.cs) | `TiffOptions`, `VectorRasterizationOptions` | Export EMF to TIFF using CCITT Group 4 compression for black‑and‑white images. |
| [batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs](./batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs) | `TiffOptions` | Batch convert EMF files to TIFF, applying LZW compression and setting resolution... |
| [batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs](./batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs) |  | Batch process a folder of WMF files, converting each to BMP while preserving ori... |
| [batch-convert-wmf-files-to-png-jpeg-and-bmp-in-a-single-operation-using-format-enumeration.cs](./batch-convert-wmf-files-to-png-jpeg-and-bmp-in-a-single-operation-using-format-enumeration.cs) | `BmpOptions`, `JpegOptions`, `PngOptions` | Batch convert WMF files to PNG, JPEG, and BMP in a single operation using format... |
| [perform-parallel-conversion-of-multiple-wmf-files-to-jpeg-using-parallel-foreach-for-speed.cs](./perform-parallel-conversion-of-multiple-wmf-files-to-jpeg-using-parallel-foreach-for-speed.cs) | `JpegOptions` | Perform parallel conversion of multiple WMF files to JPEG using Parallel.ForEach... |
| [perform-asynchronous-conversion-of-wmf-files-to-jpeg-using-a-task-based-programming-model.cs](./perform-asynchronous-conversion-of-wmf-files-to-jpeg-using-a-task-based-programming-model.cs) | `JpegOptions` | Perform asynchronous conversion of WMF files to JPEG using a Task‑based programm... |
| [convert-a-multi-page-emf-document-to-a-series-of-png-files-one-per-page.cs](./convert-a-multi-page-emf-document-to-a-series-of-png-files-one-per-page.cs) | `MultiPageOptions`, `PngOptions` | Convert a multi‑page EMF document to a series of PNG files, one per page. |
| [set-image-rotation-angle-to-90-degrees-while-converting-emf-to-png.cs](./set-image-rotation-angle-to-90-degrees-while-converting-emf-to-png.cs) | `PngOptions` | Set image rotation angle to 90 degrees while converting EMF to PNG. |

## Category Statistics
- Total examples: 29
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `BmpImage`
- `BmpOptions`
- `EmfImage`
- `EmfRasterizationOptions`
- `GifOptions`
- `Graphics`
- `JpegImage`
- `JpegOptions`
- `MultiPageOptions`
- `PdfOptions`
- `PngOptions`
- `RasterImage`
- `TiffOptions`
- `VectorRasterizationOptions`
- `WmfImage`
- `WmfRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- A desktop publishing tool needs to import legacy Windows Metafile (WMF) assets and export them as high‑resolution PNGs for web use, requiring reliable WMF → PNG conversion in C# with Aspose.Imaging.  
- An enterprise reporting system generates charts as EMF files and must batch‑convert them to PDF for archival, leveraging EMF → PDF conversion capabilities in a .NET environment.  
- A migration script for a legacy application extracts WMF icons from old resource files and converts them to SVG to support modern UI frameworks, using WMF conversion C# code.  
- A cloud‑based document processing service receives user‑uploaded EMF diagrams and needs to rasterize them to JPEG for thumbnail previews, employing Windows metafile conversion in dotnet.  
- A GIS application exports map overlays as EMF and requires automated conversion to TIFF for high‑precision printing, utilizing Aspose.Imaging’s EMF → TIFF conversion in C#.

## Related Categories  
The conversion utilities in this folder complement the **Image Format Conversion** examples, where you can see how to move between raster and vector formats beyond WMF and EMF. If you need to manipulate the visual content before conversion, the **Image Editing** category offers cropping, resizing, and color adjustments that can be applied to the metafile data. For scenarios that involve rendering WMF or EMF files onto other canvases, the **Graphics Rendering** examples demonstrate drawing metafiles onto PDFs or other image types, providing a natural next step after conversion. Together, these sections give a complete workflow for handling Windows metafiles in .NET applications.


## Operations Covered
- Convert EMF to JPEG with custom background color  
- Apply grayscale filter while converting EMF to BMP  
- Batch‑convert EMF files to TIFF using LZW compression  
- Set image resolution to 150 DPI during TIFF conversion  
- Batch‑convert WMF files to PNG, JPEG and BMP in one pass  
- Preserve original dimensions when converting WMF to BMP  
- Export each page of a multi‑page EMF document to separate PNG files  
- Scale WMF rasterization by 50 % when converting to PNG

## Supported Formats
- **EMF** – source vector format for several conversion examples  
- **WMF** – source vector format for batch and scaling examples  
- **JPEG** – target format when applying custom background color  
- **BMP** – target format for grayscale and batch conversions  
- **TIFF** – target format with LZW compression and DPI setting  
- **PNG** – target format for multi‑page export and scaling operations

## API Classes Used
- `Image` — core class for loading vector files (EMF/WMF) and saving raster images.  
- `JpegOptions` — configures JPEG‑specific settings such as background color.  
- `BmpOptions` — configures BMP‑specific settings, e.g., pixel format.  
- `PngOptions` — configures PNG‑specific settings, including scaling factors.  
- `TiffOptions` — configures TIFF‑specific settings, such as compression type.  
- `RasterizationOptions` — defines how vector images are rasterized (resolution, scaling, background).  
- `Color` — represents a color value used for background or other color‑related settings.  
- `FileFormat` enums (e.g., `TiffCompression`) — specify compression methods like LZW.  
- `Image.Load` — loads a source EMF/WMF file into an `Image` object.  
- `Image.Save` — saves the processed image to the desired format with the provided options.


## Developer Q&A

### Q: How can I set a custom background color when converting a transparent EMF to JPEG using Aspose.Imaging in C#?  
Use `Image.Load` to read the EMF and save it with `JpegOptions` where the `BackgroundColor` property is set to the desired `Color`. → See: `apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs`

### Q: How do I batch convert multiple EMF files to TIFF with LZW compression and 150 DPI using Aspose.Imaging in .NET?  
Loop through the EMF files, load each with `Image.Load`, and call `image.Save` with `TiffOptions` specifying `Compression = Compression.Lzw` and `Resolution = new Resolution(150)`. → See: `batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs`

### Q: What is the way to convert a folder of WMF images to BMP while keeping their original dimensions with Aspose.Imaging in C#?  
Load each WMF via `Image.Load` and directly save it as BMP; the original width and height are preserved automatically. → See: `batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs`

### Q: How can I scale a WMF image to 50 % during rasterization when converting it to PNG with Aspose.Imaging?  
Load the WMF, set `RasterizationOptions.ScaleX` and `ScaleY` to `0.5`, and save using `PngOptions`. → See: `convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs`

### Q: How do I embed EXIF DateTimeOriginal metadata into a JPEG generated from an EMF file using Aspose.Imaging in C#?  
After loading the EMF, create `JpegOptions`, add an `ExifTag` for `DateTimeOriginal` to `options.ExifData`, then save the image as JPEG. → See: `convert-emf-to-jpeg-and-embed-exif-metadata-for-camera-information.cs`

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261215_040421` | Examples: 29
<!-- AUTOGENERATED:END -->