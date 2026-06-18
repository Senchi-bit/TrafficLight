using TrafficLight.Lights;
using TrafficLight.Settings;

namespace TrafficLight.Interfaces;

public interface ILight
{
    string Name { get; }

    TrafficLightColor ActiveColor { get; }

    ILight LightOn(TrafficLightManager manager);

    ILight LightOff();

    TimeSpan GetDuration(TrafficLightTimings timings);
}