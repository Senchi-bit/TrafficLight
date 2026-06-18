using TrafficLight.Interfaces;
using TrafficLight.Settings;

namespace TrafficLight.Lights;

public sealed class YellowBeforeGreenLight : ILight
{
    public string Name => nameof(YellowBeforeGreenLight);

    public TrafficLightColor ActiveColor => TrafficLightColor.Yellow;

    public ILight LightOn(TrafficLightManager manager)
    {
        manager.SetSignal(ActiveColor, Name);
        return LightOff();
    }

    public ILight LightOff()
    {
        return new GreenLight();
    }

    public TimeSpan GetDuration(TrafficLightTimings timings)
    {
        return timings.YellowDuration;
    }
}
