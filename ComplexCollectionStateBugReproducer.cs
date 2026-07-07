using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace EFCoreComplexCollectionBug;

/// <summary>
/// Reproducer for EF Core bug
/// "Complex entry original ordinal ''-1'' is invalid for property ... as it''s outside of the collection of length ''0''."
/// </summary>
public class ComplexCollectionStateBugReproducer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task nested_complex_collection_state_coercion_should_not_fail_ordinal_validation_memory()
    {
        var docId = "doc-1";
        var cmd = LoadCommandMemory();
        var document = LoadDeviceConfigurationMemory();

        var databaseName = $"EFCoreComplexCollectionBug_Test_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<BugReproDbContext>()
            .UseSqlite($"Data Source={databaseName}.db")
            .Options;

        // Step 1: Seed the DeviceConfigurations table.
        await using (var context = new BugReproDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();

            var row = new DeviceConfigurationsTable
            {
                Id = docId,
                Document = document
            };

            await context.AddAsync(row);
            await context.SaveChangesAsync();
        }

        // Step 2: Load and update - trigger the exception
        await using (var context = new BugReproDbContext(options))
        {
            var row = await context.DeviceConfigurations.FirstAsync(c => c.Id == docId);

            row.Document = cmd;

            context.ChangeTracker.DetectChanges();

            await context.SaveChangesAsync();
        }

        // Cleanup
        File.Delete($"{databaseName}.db");
    }


    static LocalizationConfiguration LoadCommandMemory()
    {
        return new LocalizationConfiguration
        {
            SpotlightZonesParameters = new List<LocalizationSpotlightZoneConfiguration>
                {
                    new LocalizationSpotlightZoneConfiguration
                    {
                        Name = "Building D - ON - NIGHT",
                        ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                        SpotlightActivationPolicy = new SpotlightPolicy
                        {
                            Intervals = new List<SpotlightPolicyInterval>
                            {
                                new() { FromOffsetMinutes = -30, FromSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunset, ToOffsetMinutes = 30, ToSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunrise }
                            }
                        }
                    },
                    new LocalizationSpotlightZoneConfiguration
                    {
                        Name = "Building C - ON - DAY",
                        ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                        SpotlightActivationPolicy = new SpotlightPolicy
                        {
                            Intervals = new List<SpotlightPolicyInterval>
                            {
                                new() { FromOffsetMinutes = -35, FromSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunrise, ToOffsetMinutes = 35, ToSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunset }
                            }
                        }
                    },
                    new LocalizationSpotlightZoneConfiguration
                    {
                        Name = "Building BD - ON - DAY",
                        ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                        SpotlightActivationPolicy = new SpotlightPolicy
                        {
                            Intervals = new List<SpotlightPolicyInterval>
                            {
                                new() { FromOffsetMinutes = -30, FromSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunrise, ToOffsetMinutes = 30, ToSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunset }
                            }
                        }
                    },
                    new LocalizationSpotlightZoneConfiguration
                    {
                        Name = "Building AF - ON - NIGHT",
                        ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                        SpotlightActivationPolicy = new SpotlightPolicy
                        {
                            Intervals = new List<SpotlightPolicyInterval>
                            {
                                new() { FromOffsetMinutes = -30, FromSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunset, ToOffsetMinutes = 30, ToSunPosition = LocalizationSpotlightZoneIntervalEnum.Sunrise }
                            }
                        }
                    }

            }
        };
    }

    static LocalizationConfiguration LoadDeviceConfigurationMemory()
    {
        return new LocalizationConfiguration
        {
            SpotlightZonesParameters = new List<LocalizationSpotlightZoneConfiguration>
                        {
                            new LocalizationSpotlightZoneConfiguration
                            {
                                Name = "AREA B1B, B2B - ON - NIGHT",
                                ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                                SpotlightActivationPolicy = new SpotlightPolicy { Intervals = new List<SpotlightPolicyInterval>() }
                            },
                            new LocalizationSpotlightZoneConfiguration
                            {
                                Name = "AREA B4T - ON - DAY",
                                ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                                SpotlightActivationPolicy = new SpotlightPolicy { Intervals = new List<SpotlightPolicyInterval>() }
                            },
                            new LocalizationSpotlightZoneConfiguration
                            {
                                Name = "AREA B3T - ON - DAY",
                                ZonePolygon = new Polygon { Vertices = new List<Vector2> { new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 } } },
                                SpotlightActivationPolicy = new SpotlightPolicy { Intervals = new List<SpotlightPolicyInterval>() }
                            }
                        }



        };
    }
}
