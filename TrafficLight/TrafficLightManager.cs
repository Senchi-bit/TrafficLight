using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using TrafficLight.Lights;

namespace TrafficLight;

public class TrafficLightManager(Ellipse redEllipse, Ellipse orangeEllipse, Ellipse greenEllipse)
{
    ILight _currentStateLight = new GreenLight();
    
    public async void Start()
    {
        try
        {
            while (true)
            {
                _currentStateLight = _currentStateLight.LightOn(this);
            
                await Task.Delay(1000);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    
    public void SetGreenLight()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            redEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
            orangeEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
            greenEllipse.Fill = new SolidColorBrush(Colors.LimeGreen);
        });
    }

    public void SetOrangeLight()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            redEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
            orangeEllipse.Fill = new SolidColorBrush(Colors.Yellow);
            greenEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
        });
    }

    public void SetRedLight()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            redEllipse.Fill = new SolidColorBrush(Colors.Red);
            orangeEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
            greenEllipse.Fill = new SolidColorBrush(Colors.DarkGray);
        });
    }
    
    
}