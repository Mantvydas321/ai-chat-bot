using YR.Client;

var url = $"https://api.met.no/weatherapi/locationforecast/2.0/compact?lat=66.3137&lon=14.1420";

using var yrClient = new YrClient();

var item = await yrClient.GetWeatherForecast("66.3137", "14.1420");
    

//Console.WriteLine($"Time: {item.Time}");
Console.WriteLine($"Pressure: {item.AirPressureAtSeaLevel} hPa");
Console.WriteLine($"Temperature: {item.AirTemperature}C");
Console.WriteLine($"Cloudiness: {item.CloudAreaFraction}%");
Console.WriteLine($"Humidity: {item.RelativeHumidity}%");
Console.WriteLine($"Wind Direction: {item.WindFromDirection} degrees");
Console.WriteLine($"Wind Speed: {item.WindSpeed} m/s");
