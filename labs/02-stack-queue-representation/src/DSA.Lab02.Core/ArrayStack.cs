using System;

namespace DSA.Lab02
{
    public sealed class ArrayStack<T>
    {
        private readonly T[] _items;
        private int _count;

        public ArrayStack(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            _items = new T[capacity];
        }

        public int Count => _count;
        public int Capacity => _items.Length;

        public void Push(T item)
        {
            // TODO: place the item at the logical top and update the state.
            if (Count < Capacity)
            {
                _items[Count] = item;
                _count++;
            }
            else
            {
                throw new InvalidOperationException();
            }
            
            // throw new NotImplementedException();
        }

        public T Peek()
        {
            // TODO: return the logical top without removing it.
            if (Count > 0)
            {
                return _items[Count - 1];
            }
            else
            {
                throw new InvalidOperationException();
            }
            // throw new NotImplementedException();
        }

        public T Pop()
        {
            // TODO: remove and return the logical top.
            if (Count > 0)
            {
                _count--;
                T item = _items[Count];
                _items[Count] = default(T);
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
