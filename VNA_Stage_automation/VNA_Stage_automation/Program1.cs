using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialsMeasLib;


namespace _2022_N1500A_004
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            MaterialsMeasLib.CoaxialProbe material = new MaterialsMeasLib.CoaxialProbe();
            int n = 40;
            float f_start = 500000000;
            float f_stop = 20000000000;
            float temp = 22.5f;

            float f = 0f;
            float er = 0f;
            float ei = 0f;
            int index = 0;
            material.Init();
            material.SetMeasurement(f_start, f_stop, n, 0);
            material.SetTemperature(temp);
            material.SetProbeType(2); //A_PROBE = 0, HIGH_TEMP_PROBE = 1, SLIM_FORM_PROBE = 2, PERFORMANCE_PROBE = 3

            material.CalibrateProbe();

            material.TriggerProbe();

            TextWriter tw = new StreamWriter("measurement_" + index.ToString() + ".txt");
            string header = "sample header_"+ index.ToString();
            tw.WriteLine(header);

            for (int i = 0; i < n; i++)
            {
                material.GetMeasurement(i, ref f, ref er, ref ei);

                tw.WriteLine(f+","+er+","+ei);
            }
            tw.Close();

            System.Diagnostics.Debugger.Break();

            material.TriggerProbe();

            index = 1;
            tw = new StreamWriter("measurement_" + index.ToString() + ".txt");
            header = "sample header_" + index.ToString();
            tw.WriteLine(header);

            for (int i = 0; i < n; i++)
            {
                material.GetMeasurement(i, ref f, ref er, ref ei);

                tw.WriteLine(f + "," + er + "," + ei);
            }
            tw.Close();



            MessageBox.Show("In Main");

        }
    }
}
