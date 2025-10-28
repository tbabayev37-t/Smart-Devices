using System;

namespace Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Device device = new Smartphone();
            device.StartDevice();
            device.DisplayInfo();
            Console.WriteLine(device);
            


            /*Device device1 = new SmartWatch();
            device1.StartDevice();
            device1.DisplayInfo();
            Console.WriteLine(device1);*/
        }
    }
}
public abstract class Device
{
    public string Brand {  get; set; }
    public string Model {  get; set; }

     public void  DisplayInfo()
    {
        //Console.WriteLine($"Brand: {Brand}  Model: {Model}");
    }
    public abstract void StartDevice();
    
}
public interface IConnectable
{
    void ConnectTOWifi();
    void DissConnectWifi();
}
public class Smartphone:Device, IConnectable
{
    public override void StartDevice()
    {
        Console.WriteLine("Cihaz ise dusdu");
    }
    public void ConnectTOWifi()
    {
        Console.WriteLine("Wifi elaqe yaradildi");
    }

    public void DissConnectWifi()
    {
        Console.WriteLine("Wifi elaqe kesildi");
    }

}
public class SmartWatch : Device, IConnectable
{
    public override void StartDevice()
    {
        Console.WriteLine("Cihaz ise dusdu");
    }
    public  void ConnectTOWifi()
    {
        Console.WriteLine("Wifi elaqe yaradildi");
    }
    public  void DissConnectWifi()
    {
        Console.WriteLine("Wifi elaqe yaradildi");
    }

}
