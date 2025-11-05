using Exceptio_Practice.Services.Interfaces;
using Exceptio_Practice.Services.Exceptions;
using Exceptio_Practice.Models;

namespace Exceptio_Practice.Services;

internal class TransportService : ITransport
{
    Transport[] tr = new Transport[0];
    public void CreateTransport(string model, string brand, int year, string title)
    {
        while (true)
        {
            Console.WriteLine("Enter your model");
            model = Console.ReadLine();
            try
            {
                if (string.IsNullOrEmpty(model))
                {
                    throw new NullorException("Your model must not be empty");
                }
                break;

            }
            catch (NullorException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
           
        }

        while (true)
        {
            Console.WriteLine("Enter your brand");
            brand = Console.ReadLine();
            try
            {
                if (brand.Length < 3)
                {
                    throw new LengthException("Brand length less than 3");
                }
                break;
            }
            catch(LengthException ex)
            {
                Console.WriteLine($"{ex.Message})");
            }
        }
        while (true)
        {
            Console.WriteLine("Enter your car year");
            year = int.Parse(Console.ReadLine());
            try
            {
                if (year < 1900)
                {
                    throw new YearException("Your car must be greater than 1900");

                }
                break;
            }catch(YearException ex)
            {
                Console.WriteLine($"{ex.Message})");
            }
            
        }

        Transport transport = new Transport()
        {
            Model = model,
            Brand = brand,
            Year = year,
            Title = title

        };
        Array.Resize(ref tr ,tr.Length+1);
        tr[tr.Length-1] = transport;
        Console.WriteLine("Transport added succesfully");
        

       
    }

    public void GetAllTansports()
    {
        foreach (var t in tr)
        {
            if (t != null)
            {
                Console.WriteLine($"Brand:{t.Brand},Model:{t.Model},Year:{t.Year},Title{t.Title}");
            }
        }
    }
}
