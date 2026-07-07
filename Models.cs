using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EFCoreComplexCollectionBug;

public class DeviceConfigurationsTable
{
    public string Id { get; set; } = string.Empty;
    public LocalizationConfiguration Document { get; set; }


    public DeviceConfigurationsTable()
    {
        Document = new LocalizationConfiguration();
    }
}




public class LocalizationConfiguration
{
    public List<LocalizationSpotlightZoneConfiguration> SpotlightZonesParameters { get; set; }

    public LocalizationConfiguration()
    {
        SpotlightZonesParameters = new List<LocalizationSpotlightZoneConfiguration>();
    }
}

public class LocalizationSpotlightZoneConfiguration
{
    public string Name { get; set; }
    public Polygon ZonePolygon { get; set; }
    public SpotlightPolicy SpotlightActivationPolicy { get; set; }

    public LocalizationSpotlightZoneConfiguration()
    {
        Name = string.Empty;
        ZonePolygon = new Polygon();
        SpotlightActivationPolicy = new SpotlightPolicy();
    }
}

public class Polygon
{
    public List<Vector2> Vertices { get; set; }

    public Polygon()
    {
        Vertices = new List<Vector2>();
    }
}

public class Vector2
{
    public double X { get; set; }
    public double Y { get; set; }
}

public class SpotlightPolicy
{
    public List<SpotlightPolicyInterval> Intervals { get; set; }

    public SpotlightPolicy()
    {
        Intervals = new List<SpotlightPolicyInterval>();
    }
}

public class SpotlightPolicyInterval
{
    public int FromOffsetMinutes { get; set; }
    public LocalizationSpotlightZoneIntervalEnum FromSunPosition { get; set; }
    public int ToOffsetMinutes { get; set; }
    public LocalizationSpotlightZoneIntervalEnum ToSunPosition { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LocalizationSpotlightZoneIntervalEnum
{
    Sunset = 0,
    Sunrise = 1
}

