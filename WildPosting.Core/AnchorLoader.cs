using System;
using System.Collections.Generic;

namespace WildPosting.Core;

/// <summary>
/// Loads GPS anchors from the Master folder and applies per-street radius overrides.
/// </summary>
public class AnchorLoader
{
    private readonly GpsExifReader _exifReader;
    private readonly DistanceCalculator _distanceCalc;

    public AnchorLoader(GpsExifReader exifReader, DistanceCalculator distanceCalc)
    {
        _exifReader = exifReader;
        _distanceCalc = distanceCalc;
    }

    /// <summary>
    /// Load anchors for a given street from the Master folder.
    /// Returns (centroid lat/lon, effective radius in feet).
    /// </summary>
    public (double lat, double lon, int radiusFeet)? LoadAnchor(string masterFolderPath, string streetName)
    {
        // TODO: Implement anchor loading
        // 1. Find matching street folder (exact match, then fuzzy match)
        // 2. Read all JPEGs and extract GPS via GpsExifReader
        // 3. Calculate centroid via DistanceCalculator
        // 4. Check for .radius file; if present, parse override value
        // 5. Return centroid + effective radius
        throw new NotImplementedException();
    }

    /// <summary>
    /// Load all anchors for a city.
    /// </summary>
    public Dictionary<string, (double lat, double lon, int radiusFeet)> LoadAllAnchors(
        string masterFolderPath,
        IEnumerable<string> streetNames,
        int globalDefaultRadiusFeet = 35)
    {
        // TODO: Call LoadAnchor for each street and collect results
        throw new NotImplementedException();
    }
}
