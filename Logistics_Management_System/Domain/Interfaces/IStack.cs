namespace Logistics_Management_System.Domain.Interfaces;
public interface IStack<T>
{
    int Count { get; }
    void Push(T item);
    T Pop();
    T Peek();
    bool IsEmpty { get; }
}
