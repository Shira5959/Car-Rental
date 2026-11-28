using Microsoft.EntityFrameworkCore;
using myProject.Models;
using System.Diagnostics;

namespace myProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CarRentalContext context = new CarRentalContext();

            context.Database.Migrate();

            Console.WriteLine("Created !");

            //create - only if the database is empty:
            if (!context.CarTypes.Any())
            {
                //car types:
                CarType private1 = new CarType() { Name = "Private", DailyPrice = 150 };
                CarType commercial = new CarType() { Name = "Commercial", DailyPrice = 250 };
                CarType jeep = new CarType() { Name = "Jeep", DailyPrice = 300 };
                context.CarTypes.AddRange(private1, commercial, jeep);

                //cars:
                Car car1 = new Car() { LicensePlate = "12-345-67", Manufacturer = "Toyota", Model = "Corolla", Year = 2022, CarType = private1 };
                Car car2 = new Car() { LicensePlate = "23-456-78", Manufacturer = "Hyundai", Model = "i20", Year = 2023, CarType = private1 };
                Car car3 = new Car() { LicensePlate = "34-567-89", Manufacturer = "Ford", Model = "Transit", Year = 2021, CarType = commercial };
                Car car4 = new Car() { LicensePlate = "45-678-90", Manufacturer = "Jeep", Model = "Wrangler", Year = 2024, CarType = jeep };
                context.Cars.AddRange(car1, car2, car3, car4);

                //customers:
                Customer c1 = new Customer() { FirstName = "Sara", LastName = "Cohen", IdNumber = "123456789", Phone = "050-1234567", Email = "sara@mail.com", LicenseNumber = "1111111" };
                Customer c2 = new Customer() { FirstName = "Rivka", LastName = "Levi", IdNumber = "987654321", Phone = "052-7654321", Email = "rivka@mail.com", LicenseNumber = "2222222" };
                context.Customers.AddRange(c1, c2);

                //rentals:
                Rental r1 = new Rental()
                {
                    Customer = c1,
                    Car = car1,
                    StartDate = new DateTime(2026, 11, 1),
                    EndDate = new DateTime(2026, 11, 4),
                    TotalPrice = 3 * 150
                };
                context.Rentals.Add(r1);
                car1.IsAvailable = false;

                context.SaveChanges();
                Console.WriteLine("Data added !");
            }

            //1. create:
            Car newCar = new Car() { LicensePlate = "56-789-01", Manufacturer = "Kia", Model = "Picanto", Year = 2025, CarTypeId = 1 };
            if (AddCar(newCar))
                Console.WriteLine("Car added !");
            else
                Console.WriteLine("Error - car not added");

            //2. read:
            List<Car> cars = GetAllCars();
            if (cars != null)
                Console.WriteLine($"There are {cars.Count} cars in the database");
            else
                Console.WriteLine("Error reading cars");

            //3. update:
            if (UpdateCar(2, "i30", 2024))
                Console.WriteLine("Car updated !");
            else
                Console.WriteLine("Car not found or error");

            //4. delete:
            if (DeleteCar(3))
                Console.WriteLine("Car deleted !");
            else
                Console.WriteLine("Car not found or error");
        }

        //read:
        static List<Car> GetAllCars()
        {
            try
            {
                using CarRentalContext ctx = new CarRentalContext();
                List<Car> listOfCars = ctx.Cars.Include(c => c.CarType).ToList();
                return listOfCars;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        //create:
        static bool AddCar(Car car)
        {
            try
            {
                using (CarRentalContext ctx = new CarRentalContext())
                {
                    ctx.Cars.Add(car);
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        //update:
        static bool UpdateCar(int id, string newModel, int newYear)
        {
            try
            {
                using (CarRentalContext ctx = new CarRentalContext())
                {
                    Car car = ctx.Cars.Find(id);
                    if (car == null)
                    {
                        return false;
                    }
                    else
                    {
                        car.Model = newModel;
                        car.Year = newYear;
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        //delete:
        static bool DeleteCar(int id)
        {
            try
            {
                using (CarRentalContext ctx = new CarRentalContext())
                {
                    Car car = ctx.Cars.Find(id);
                    if (car == null)
                    {
                        return false;
                    }
                    else
                    {
                        ctx.Cars.Remove(car);
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
    }
}