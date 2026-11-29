using Logistics_Management_System.Domain.Entities;

namespace Logistics_Management_System.Domain.Interfaces;

public interface IPackageIndex
{
    int Count { get; }
    void Insert(Package package);
    Package? Search(string trackingNumber);
    bool Delete(string trackingNumber);
    Package[] GetAllInOrder();
}
