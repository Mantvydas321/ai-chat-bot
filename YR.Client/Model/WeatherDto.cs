using System.Text.Json.Serialization;

namespace YR.Client.Model;


public class WeatherDto
{
    [JsonPropertyName("type")] public string Type { get; set; }

    [JsonPropertyName("properties")] public Properties Properties { get; set; }
}

public class Properties
{
    [JsonPropertyName("meta")] public Meta Meta { get; set; }

    [JsonPropertyName("timeseries")] public List<TimeSeries> TimeSeries { get; set; }
}

public class Meta
{
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; set; }

    [JsonPropertyName("units")] public Units Units { get; set; }
}

public class Units
{
    [JsonPropertyName("air_pressure_at_sea_level")]
    public string AirPressureAtSeaLevel { get; set; }

    [JsonPropertyName("air_temperature")] public string AirTemperature { get; set; }

    [JsonPropertyName("cloud_area_fraction")]
    public string CloudAreaFraction { get; set; }

    [JsonPropertyName("precipitation_amount")]
    public string PrecipitationAmount { get; set; }

    [JsonPropertyName("relative_humidity")]
    public string RelativeHumidity { get; set; }

    [JsonPropertyName("wind_from_direction")]
    public string WindFromDirection { get; set; }

    [JsonPropertyName("wind_speed")] public string WindSpeed { get; set; }
}

public class TimeSeries
{
    [JsonPropertyName("time")] public DateTime Time { get; set; }

    [JsonPropertyName("data")] public Data Data { get; set; }
}

public class Data
{
    [JsonPropertyName("instant")] public Instant Instant { get; set; }

    [JsonPropertyName("next_12_hours")] public Forecast Next12Hours { get; set; }

    [JsonPropertyName("next_1_hours")] public Forecast Next1Hours { get; set; }

    [JsonPropertyName("next_6_hours")] public Forecast Next6Hours { get; set; }
}

public class Instant
{
    [JsonPropertyName("details")] public WeatherDetails Details { get; set; }
}

public class Forecast
{
    [JsonPropertyName("summary")] public Summary Summary { get; set; }

    [JsonPropertyName("details")] public ForecastDetails Details { get; set; }
}

public class Summary
{
    [JsonPropertyName("symbol_code")] public string SymbolCode { get; set; }
}

public class WeatherDetails
{
    [JsonPropertyName("air_pressure_at_sea_level")]
    public double AirPressureAtSeaLevel { get; set; }

    [JsonPropertyName("air_temperature")] public double AirTemperature { get; set; }

    [JsonPropertyName("cloud_area_fraction")]
    public double CloudAreaFraction { get; set; }

    [JsonPropertyName("relative_humidity")]
    public double RelativeHumidity { get; set; }

    [JsonPropertyName("wind_from_direction")]
    public double WindFromDirection { get; set; }

    [JsonPropertyName("wind_speed")] public double WindSpeed { get; set; }
}

public class ForecastDetails
{
    [JsonPropertyName("precipitation_amount")]
    public double? PrecipitationAmount { get; set; }
}