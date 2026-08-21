using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7._4.Models
{
    public class ParkingSystem
    {
        public int BigCarSlot { get; set; }
        public int SmallCarSlot { get; set; }
        public int MediumCarSlot { get; set; }

        public ParkingSystem(int big, int medium, int small)
        {
            BigCarSlot = big;
            MediumCarSlot = medium;
            SmallCarSlot = small;
        }

        public bool AddCar(int carType)
        {
            if (carType < 1 || carType > 3)
            {
                Console.WriteLine("Please enter a valid car type (1-3).");
                return false;
            }
            switch (carType)
            {
                case 1:
                    // if there's at least one big slot, use it and return true
                    if (BigCarSlot > 0)
                    {
                        BigCarSlot--;
                        return true;
                    }
                    break;
                case 2:
                    if (MediumCarSlot > 0)
                    {
                        MediumCarSlot--;
                        return true;
                    }
                    break;
                case 3:
                    if (SmallCarSlot > 0)
                    {
                        SmallCarSlot--;
                        return true;
                    }
                    break;
            }

            return false;
        }
    }
}
