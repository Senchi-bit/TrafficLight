using TrafficLight.Interfaces;
using TrafficLight.Settings;

namespace TrafficLight.Lights;

public class GreenLight : ILight
{
    public string Name => nameof(GreenLight);

    public TrafficLightColor ActiveColor => TrafficLightColor.Green;

    public ILight LightOn(TrafficLightManager manager)
    {
        manager.SetSignal(ActiveColor, Name);
        return LightOff();
    }

    public ILight LightOff()
    {
        return new YellowBeforeRedLight();
    }

    public TimeSpan GetDuration(TrafficLightTimings timings)
    {
        return timings.GreenDuration;
    }
}