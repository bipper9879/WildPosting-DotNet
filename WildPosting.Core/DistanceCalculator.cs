using System;
using System.Collections.Generic;

namespace WildPosting.Core;

/// <summary>
/// Haversine-based distance calculator for GPS coordinates.
/// All distances returned in feet.
/// </summary>
public class DistanceCalculator
{
    private const double EarthRadiusMiles = 3959.0;
    private const double FeetPerMile = 5280.0;

    /// <summary>
    /// Calculate great-circle distance between two GPS points in feet.
    /// </summary>
    public double CalculateDistanceFeet(double lat1, double lon1, double lat2, double lon2)
    {
        // TODO: Implement haversine formula
        // Convert degrees to radians, apply haversine, return distance in feet
        // Formula: d = 2 * R * arcsin(sqrt(sin²((lat2-lat1)/2) + cos(lat1)*cos(lat2)*sin²((lon2-lon1)/2)))
        throw new NotImplementedException();
    }

    /// <summary>
    /// Get the centroid (average GPS) of multiple coordinates.
    /// </summary>
    public (double latitude, double longitude) GetCentroid(IEnumerable<(double lat, double lon)> points)
    {
        // TODO: Calculate average latitude and longitude
        throw new NotImplementedException();
    }
}
