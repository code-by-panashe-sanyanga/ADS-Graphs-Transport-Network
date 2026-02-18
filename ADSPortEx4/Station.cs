using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx4
{
    class Station : IComparable
    {
        // Private fields to store the station name and passenger capacity.
        private string name;
        private int passengerCapacity;

        // This constructor creates a new station with a name and passenger capacity.
        // It stores these values so the station can be used in the metro graph system.
        public Station(string name, int passengerCapacity)
        {
            this.name = name;
            this.passengerCapacity = passengerCapacity;
        }

        // This property allows reading and writing the station name.
        // It provides controlled access to the private name field.
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // This property allows reading and writing the passenger capacity.
        // It provides controlled access to the private passengerCapacity field.
        public int PassengerCapacity
        {
            get { return passengerCapacity; }
            set { passengerCapacity = value; }
        }

        // This method compares this station with another station by name.
        // It returns a value indicating which station comes first alphabetically.
        public int CompareTo(object obj)
        {
            if (obj == null)
                return 1;

            Station other = obj as Station;
            if (other == null)
                throw new ArgumentException("Object is not a Station");

            return this.name.CompareTo(other.name);
        }
    }
}
