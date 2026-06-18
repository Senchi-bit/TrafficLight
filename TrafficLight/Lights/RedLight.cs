using TrafficLight.Interfaces;
using TrafficLight.Settings;

namespace TrafficLight.Lights;

public class RedLight : ILight
{
    public string Name => nameof(RedLight);

    public TrafficLightColor ActiveColor => TrafficLightColor.Red;

    public ILight LightOn(TrafficLightManager manager)
    {
        manager.SetSignal(ActiveColor, Name);
        return LightOff();
    }

    public ILight LightOff()
    {
        return new YellowBeforeGreenLight();
    }

    public TimeSpan GetDuration(TrafficLightTimings timings)
    {
        return timings.RedDuration;
    }
}