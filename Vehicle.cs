using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Review2
{
    internal class Vehicle
    {
        string licensePlate;
        string carBrand;
        string model;
        string color;
        double pricePerKm;

        public string LicensePlate { get => licensePlate; set => licensePlate = value; }
        public string CarBrand { get => carBrand; set => carBrand = value; }
        public string Model { get => model; set => model = value; }
        public string Color { get => color; set => color = value; }
        public double PricePerKm { get => pricePerKm; set => pricePerKm = value; }
    }
}
