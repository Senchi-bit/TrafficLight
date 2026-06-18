namespace TrafficLight.Lights;

public class GreenLight : ILight
{
    public ILight LightOn(TrafficLightManager manager)
    {
        Console.WriteLine("LightOn GreenLight");
        manager.SetGreenLight();
        return LightOff();
    }

    public ILight LightOff()
    {
        return new OrangeGreenLight();
    }
}