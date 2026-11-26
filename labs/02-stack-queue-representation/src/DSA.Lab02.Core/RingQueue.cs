using System;

namespace DSA.Lab02
{
    public sealed class RingQueue<T>
    {
        private readonly T[] _items;
        private int _head;
        private int _tail;
        private int _count;

        public RingQueue(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            _items = new T[capacity];
        }

        public int Count => _count;
        public int Capacity => _items.Length;

        public void Enqueue(T item)
        {
            // TODO: write at tail, advance tail with wrap-around, update count.
            if (Count < Capacity)
            {
                _items[_tail] = item;
                _tail = (_tail + 1) % Capacity;
                _count = Count + 1 > Capacity ? Capacity : Count + 1;
            }
            else
            {
                throw new InvalidOperationException();
            }
            // throw new NotImplementedException();
        }

        public T Peek()
        {
            // TODO: return the item at head without removing it.
            if (Count > 0)
            {
                return _items[_head];
            }
            else 
            {
                throw new InvalidOperationException();
            }
            // throw new NotImplementedException();
        }

        public T Dequeue()
        {
            // TODO: read/clear at head, advance head with wrap-around, update count.
            if (Count > 0)
            {
                T item = _items[_head];
                _items[_head] = default(T);
                _count = Count - 1 < 0 ? 0 : Count - 1;
                _head = (_head + 1) % Capacity;
                return item;
            }
            else
            {
                throw new InvalidOperationException();
            }
            // throw new NotImplementedException();
        }
    }
}
