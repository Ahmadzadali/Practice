namespace Exceptio_Practice.Services.Interfaces;

public interface ITransport
{
    void CreateTransport(string model, string brand, int year, string title);
    void GetAllTansports();
}
