// Create a parking system that has parking spots for certain sized vehicles (small (3), medium (2), big (1))
// Once capacity has been reached, do not allow cars to park

using Assignment_7._4.Models;

ParkingSystem parkingSystem = new ParkingSystem(1, 1, 0);

Console.WriteLine(parkingSystem.AddCar(1)); // true
Console.WriteLine(parkingSystem.AddCar(2)); // true
Console.WriteLine(parkingSystem.AddCar(3)); // false
Console.WriteLine(parkingSystem.AddCar(1)); // false