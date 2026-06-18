namespace TrafficLight.Lights;

public class RedLight : ILight
{
    public ILight LightOn(TrafficLightManager manager)
    {
        Console.WriteLine("LightOn RedLight");
        manager.SetRedLight();
        return LightOff();
    }

    public  ILight LightOff()
    {
        return new OrangeRedLight();
    }
    
}