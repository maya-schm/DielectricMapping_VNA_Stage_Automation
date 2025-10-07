using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Thorlabs.MotionControl.DeviceManagerCLI;
using Thorlabs.MotionControl.GenericMotorCLI.Settings;
using Thorlabs.MotionControl.KCube.DCServoCLI;
using MaterialsMeasLib;

namespace GridMeasurementApp
{
    class Program
    {
        static void Main()
        {
            // === Initialize Thorlabs Devices ===
            string serialNo_x = "27600404";
            string serialNo_y = "27261088";
            string serialNo_z = "27260822";

            DeviceManagerCLI.BuildDeviceList();

            var device_x = KCubeDCServo.CreateKCubeDCServo(serialNo_x);
            var device_y = KCubeDCServo.CreateKCubeDCServo(serialNo_y);
            var device_z = KCubeDCServo.CreateKCubeDCServo(serialNo_z);

            Console.WriteLine("Connecting devices...");
            device_x.Connect(serialNo_x);
            device_y.Connect(serialNo_y);
            device_z.Connect(serialNo_z);

            device_x.WaitForSettingsInitialized(5000);
            device_y.WaitForSettingsInitialized(5000);
            device_z.WaitForSettingsInitialized(5000);

            device_x.LoadMotorConfiguration(serialNo_x, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);
            device_y.LoadMotorConfiguration(serialNo_y, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);
            device_z.LoadMotorConfiguration(serialNo_z, DeviceConfiguration.DeviceSettingsUseOptionType.UseFileSettings);

            device_x.StartPolling(250);
            device_y.StartPolling(250);
            device_z.StartPolling(250);

            device_x.EnableDevice();
            device_y.EnableDevice();
            device_z.EnableDevice();

            Thread.Sleep(500);

            Console.WriteLine("Homing actuators...");
            device_x.Home(60000);
            device_y.Home(60000);
            device_z.Home(60000);

            // === Initialize Measurement System ===
            var material = new CoaxialProbe();
            int n = 40;
            float f_start = 5e8f, f_stop = 20e9f, temp = 22.5f;
            material.Init();
            material.SetMeasurement(f_start, f_stop, n, 0);
            material.SetTemperature(temp);
            material.SetProbeType(2);
            material.CalibrateProbe();

            // Get path where Program.cs (the executable) is located
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(basePath, "../../Measurements");

            // Create the Measurements folder if it doesn't exist
            Directory.CreateDirectory(folderPath);


            // === Generate Zigzag Grid ===
            double x0 = 0, y0 = 0, z0=15.0, dx = 2.5, dy = 2.5;
            int xCount = 5, yCount = 5;
            var grid = GenerateZigzagGrid(x0, y0, xCount, yCount, dx, dy);

            float f = 0f, er = 0f, ei = 0f;

            // === Iterate Over Grid Points ===
            foreach (var point in grid)
            {
                Console.WriteLine($"Moving to Index {point.index}: X={point.x}, Y={point.y}");

                //To bring probe higher and move then bring lower
                device_z.MoveTo((decimal)(z0 - 2.0), 60000);
                device_x.MoveTo((decimal)point.x, 60000);
                device_y.MoveTo((decimal)point.y, 60000);
                device_z.MoveTo((decimal)z0 , 60000);

                Thread.Sleep(1000); // Wait for movement

                material.TriggerProbe();

                string filePath = Path.Combine(folderPath, $"measurement_{point.index}.txt");
                using (var tw = new StreamWriter(filePath))
                {
                    tw.WriteLine($"Index: {point.index}, X: {point.x}, Y: {point.y}");
                    for (int i = 0; i < n; i++)
                    {
                        material.GetMeasurement(i, ref f, ref er, ref ei);
                        tw.WriteLine($"{f},{er},{ei}");
                    }
                }

                Console.WriteLine($"Measurement saved to {filePath}");
            }

        }

        public static List<(int index, double x, double y)> GenerateZigzagGrid(
            double x0, double y0, int xCount, int yCount, double dx, double dy)
        {
            var gridPoints = new List<(int index, double x, double y)>();
            int index = 0;

            for (int j = 0; j < yCount; j++)
            {
                bool leftToRight = j % 2 == 0;
                for (int i = 0; i < xCount; i++)
                {
                    int xi = leftToRight ? i : (xCount - 1 - i);
                    double x = x0 + xi * dx;
                    double y = y0 + j * dy;
                    gridPoints.Add((index++, x, y));
                }
            }
            return gridPoints;
        }
    }
}
