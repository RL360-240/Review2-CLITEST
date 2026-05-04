using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Review2
{
    internal class RentalRecords
    {
        string clientNit;
        string vehiclePlate;
        DateTime rentalDate;
        DateTime dueDate;
        double usedKm;

        public string ClientNit { get => clientNit; set => clientNit = value; }
        public string VehiclePlate { get => vehiclePlate; set => vehiclePlate = value; }
        public DateTime RentalDate { get => rentalDate; set => rentalDate = value; }
        public DateTime DueDate { get => dueDate; set => dueDate = value; }
        public double UsedKm { get => usedKm; set => usedKm = value; }
    }
}
