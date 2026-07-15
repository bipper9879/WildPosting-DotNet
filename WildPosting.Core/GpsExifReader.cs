using System;
using System.Collections.Generic;

namespace WildPosting.Core;

/// <summary>
/// Reads GPS coordinates and metadata from JPEG EXIF data.
/// Uses MetadataExtractor library.
/// </summary>
public class GpsExifReader
{
    /// <summary>
    /// Read GPS coordinates from a JPEG file.
    /// </summary>
    /// <param name="filePath">Path to the JPEG file</param>
    /// <returns>A tuple of (latitude, longitude), or null if no GPS data found</returns>
    public (double latitude, double longitude)? ReadGpsCoordinates(string filePath)
    {
        // TODO: Implement EXIF GPS extraction
        // Use MetadataExtractor.ImageMetadataReader to get EXIF tags
        // Extract GpsLatitude, GpsLongitude, and convert to decimal degrees
        throw new NotImplementedException();
    }

    /// <summary>
    /// Extract timestamp from JPEG EXIF (for timestamp cluster fallback).
    /// </summary>
    public DateTime? ReadTimestamp(string filePath)
    {
        // TODO: Extract DateTime from EXIF
        throw new NotImplementedException();
    }
}
