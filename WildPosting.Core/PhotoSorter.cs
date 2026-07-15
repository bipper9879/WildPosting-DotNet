using System;
using System.Collections.Generic;

namespace WildPosting.Core;

/// <summary>
/// Main photo sorting engine: GPS matching + timestamp cluster fallback.
/// Matches photos to streets and moves them into appropriate folders.
/// </summary>
public class PhotoSorter
{
    private readonly GpsExifReader _exifReader;
    private readonly DistanceCalculator _distanceCalc;

    public PhotoSorter(GpsExifReader exifReader, DistanceCalculator distanceCalc)
    {
        _exifReader = exifReader;
        _distanceCalc = distanceCalc;
    }

    /// <summary>
    /// Result of matching a single photo to a street.
    /// </summary>
    public record MatchResult(
        string FileName,
        double? Latitude,
        double? Longitude,
        string? MatchedStreet,
        int? DistanceFeet,
        string? RunnerUpStreet,
        int? RunnerUpDistanceFeet,
        string DestinationPath,
        string LogMessage
    );

    /// <summary>
    /// Sort a single photo against the anchor set.
    /// Applies GPS distance first, then timestamp cluster fallback if needed.
    /// </summary>
    public MatchResult SortPhoto(
        string photoFilePath,
        Dictionary<string, (double lat, double lon, int radiusFeet)> anchors,
        int clusterWindowSeconds = 90)
    {
        // TODO: Implement main sorting logic
        // 1. Read photo's GPS and timestamp
        // 2. Calculate distance to each anchor's centroid
        // 3. Find best match and runner-up
        // 4. If best match is within radius, return [MOVED]
        // 5. If not, apply timestamp cluster fallback
        // 6. If cluster succeeds, return [CLUSTER]
        // 7. Otherwise, return [MANUAL]
        throw new NotImplementedException();
    }

    /// <summary>
    /// Batch process multiple photos.
    /// </summary>
    public IEnumerable<MatchResult> SortPhotos(
        IEnumerable<string> photoFilePaths,
        Dictionary<string, (double lat, double lon, int radiusFeet)> anchors,
        string outputBaseFolder)
    {
        // TODO: Iterate through photos, collect results, move files
        throw new NotImplementedException();
    }
}
