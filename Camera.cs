using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionApp
{
    // Bundles the three values that used to live in the parallel arrays
    // (names, lengthS, lengthP) into a single object so they can only ever
    // be defined together, one camera per line.
    class Camera
    {
        public string Name { get; }
        public double SensorLength { get; }   // formerly lengthS
        public double Pixels { get; }          // formerly lengthP

        public Camera(string name, double sensorLength, double pixels)
        {
            Name = name;
            SensorLength = sensorLength;
            Pixels = pixels;
        }

        // Used by the combo boxes for display.
        public override string ToString()
        {
            return Name;
        }
    }
}
