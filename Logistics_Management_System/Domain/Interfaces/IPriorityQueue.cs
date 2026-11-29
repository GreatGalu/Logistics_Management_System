namespace Logistics_Management_System.Domain.Interfaces;

public interface IPriorityQueue<T>
{
    int Count { get; }
    bool IsEmpty { get; }
    void Enqueue(T item, double priority);
    T Dequeue();
    T Peek();
}
