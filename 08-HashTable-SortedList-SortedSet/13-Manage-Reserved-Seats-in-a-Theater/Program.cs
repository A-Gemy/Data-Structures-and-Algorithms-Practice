using System;
using System.Collections.Generic;

namespace Manage_Reserved_Seats_in_a_Theater
{
    class Program
    {
        static void Main()
        {
            SortedSet<int> reservedSeats = new SortedSet<int>
            {
                3, 8, 5, 3, 8, 1, 10
            };

            Console.WriteLine("Reserved Seats:");
            foreach (var seat in reservedSeats)
            {
                Console.WriteLine("Seat " + seat);
            }

            var seatNumber = 7;
            if (!reservedSeats.Add(seatNumber))
                Console.WriteLine($"\nSeat {seatNumber} is already reserved!");
            else
                Console.WriteLine($"\nSeat {seatNumber} reserved sucessfullly.");

            Console.WriteLine("\nReserved Seats:");
            foreach (var seat in reservedSeats)
            {
                Console.WriteLine("Seat " + seat);
            }

            seatNumber = 10;
            if (!reservedSeats.Add(seatNumber))
                Console.WriteLine($"\nSeat {seatNumber} is already reserved!");
            else
                Console.WriteLine($"\nSeat {seatNumber} reserved sucessfullly.");


            Console.ReadKey();
        }
    }
}
