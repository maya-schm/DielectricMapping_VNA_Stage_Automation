using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading; //enables use of Thread.Sleep() “wait” method
using Thorlabs.MotionControl.DeviceManagerCLI;
using Thorlabs.MotionControl.GenericMotorCLI.Settings; //this will specifically target only the commands contained within the .Settings sub-class library in *.GenericMotorCLI.dll.
using Thorlabs.MotionControl.KCube.DCServoCLI;
using System.Xml.Linq;

namespace KDC101Console
{
    internal class Program
    {
        static void Main()
        {
            string serialNo_x = "27600404";
            string serialNo_y = "27261088";
            string serialNo_z = "27260822";
            //double moveTimeout = 60.0;
            DeviceManagerCLI.BuildDeviceList();
            KCubeDCServo device_x = KCubeDCServo.CreateKCubeDCServo(serialNo_x);
            KCubeDCServo device_y = KCubeDCServo.CreateKCubeDCServo(serialNo_y);
            KCubeDCServo device_z = KCubeDCServo.CreateKCubeDCServo(serialNo_z);
            Console.WriteLine("Opening device x {0}", serialNo_x);
            Console.WriteLine("Opening device y {0}", serialNo_y);
            Console.WriteLine("Opening device z {0}", serialNo_z);
            device_x.Connect(serialNo_x);
            device_y.Connect(serialNo_y);
            device_z.Connect(serialNo_z);
            device_x.WaitForSettingsInitialized(5000);
            device_y.WaitForSettingsInitialized(5000);
            device_z.WaitForSettingsInitialized(5000);
            MotorConfiguration motorSettings_x = device_x.LoadMotorConfiguration(serialNo_x, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);
            MotorConfiguration motorSettings_y = device_y.LoadMotorConfiguration(serialNo_y, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);
            MotorConfiguration motorSettings_z = device_z.LoadMotorConfiguration(serialNo_z, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);
            device_x.StartPolling(250);
            device_y.StartPolling(250);
            device_z.StartPolling(250);
            device_x.EnableDevice();
            device_y.EnableDevice();
            device_z.EnableDevice();
            Thread.Sleep(500);
            Console.WriteLine("actuators are homing");
            device_x.Home(60000);
            device_y.Home(60000);
            device_z.Home(60000);
            //Console.WriteLine("Homing Done!");
            //Thread.Sleep(500);

            device_x.MoveTo(0, 60000);
            device_y.MoveTo(0, 60000);
            device_z.MoveTo(0, 60000);

            //Console.WriteLine("Actuators are Moving");
            //device_x.MoveTo(5, 60000);
            //device_y.MoveTo(10, 60000);
            //device_z.MoveTo(12, 60000);
            //Thread.Sleep(5000);
            //device_x.MoveTo(10, 60000);
            //device_y.MoveTo(15, 60000);
            //device_z.MoveTo(20, 60000);
            //Console.WriteLine("Moving Done!");

            //Console.WriteLine("Shutting Down Actuators");
            //device_x.ShutDown();
            //device_y.ShutDown();
            //device_z.ShutDown();

            // Click any key at the end of the program to exit.
            Console.WriteLine("Process complete. Press any key to exit");
            Console.ReadKey();





        }
    }
}
