namespace TrafficLight;

public interface ILight
{

    public ILight LightOn(TrafficLightManager manager);

    internal ILight LightOff();
}