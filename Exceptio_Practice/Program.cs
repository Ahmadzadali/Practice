
using Exceptio_Practice.Services;
using Exceptio_Practice.Services.Exceptions;
using Exceptio_Practice.Services.Interfaces;
using System.Collections.Specialized;

ITransport transportservice = new TransportService();

    try
    {
        transportservice.CreateTransport("", "", 0, "");

    }
    catch (NullorException ex)
    {
        Console.WriteLine(ex.Message);

    }
    catch (LengthException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (DuplicateException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (YearException ex)
    {
        Console.WriteLine(ex.Message);
    }



transportservice.GetAllTansports();
