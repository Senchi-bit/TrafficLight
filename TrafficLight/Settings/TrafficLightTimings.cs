namespace TrafficLight.Settings;

public sealed class TrafficLightTimings
{
    public TimeSpan GreenDuration { get; init; } = TimeSpan.FromSeconds(3);

    public TimeSpan YellowDuration { get; init; } = TimeSpan.FromSeconds(1);

    public TimeSpan RedDuration { get; init; } = TimeSpan.FromSeconds(3);

    public static TrafficLightTimings CreateFromSeconds(int greenSeconds, int yellowSeconds, int redSeconds)
    {
        return new TrafficLightTimings
        {
            GreenDuration = TimeSpan.FromSeconds(Math.Max(1, greenSeconds)),
            YellowDuration = TimeSpan.FromSeconds(Math.Max(1, yellowSeconds)),
            RedDuration = TimeSpan.FromSeconds(Math.Max(1, redSeconds))
        };
    }
}
