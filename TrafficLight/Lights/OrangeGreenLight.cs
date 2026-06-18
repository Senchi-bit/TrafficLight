namespace TrafficLight.Lights;

public class OrangeGreenLight : ILight
{
    public ILight LightOn(TrafficLightManager manager)
    {
        Console.WriteLine("LightOn OrangeLight");
        manager.SetOrangeLight();
        
        return LightOff();
    }
    public ILight LightOff()
    {
        return new RedLight();
    }
}