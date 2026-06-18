using TrafficLight.Interfaces;
using TrafficLight.Settings;

namespace TrafficLight.Lights;

public sealed class YellowBeforeRedLight : ILight
{
    public string Name => nameof(YellowBeforeRedLight);

    public TrafficLightColor ActiveColor => TrafficLightColor.Yellow;

    public ILight LightOn(TrafficLightManager manager)
    {
        manager.SetSignal(ActiveColor, Name);
        return LightOff();
    }

    public ILight LightOff()
    {
        return new RedLight();
    }

    public TimeSpan GetDuration(TrafficLightTimings timings)
    {
        return timings.YellowDuration;
    }
}
