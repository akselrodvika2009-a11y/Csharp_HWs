using System;

namespace HW11
{
    public class MyList<T>
    {
        private T[] _buffer;
        private int _size;
        private int _capacity;

        public MyList()
        {
            _capacity = 4;
            _buffer = new T[_capacity];
            _size = 0;
        }

        public MyList(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentException("Capacity must be at least 1");
            }

            _capacity = capacity;
            _buffer = new T[_capacity];
            _size = 0;
        }

        public MyList(int count, T defaultValue)
        {
            if (count < 0)
            {
                throw new ArgumentException("Count cannot be negative");
            }

            _capacity = count;
            _size = count;
            _buffer = new T[_capacity];

            for (int i = 0; i < count; i++)
            {
                _buffer[i] = defaultValue;
            }
        }

        public int Size
        {
            get { return _size; }
        }

        public int Capacity
        {
            get { return _capacity; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Capacity must be at least 1");
                }

                T[] newBuffer = new T[value];
                int elementsToCopy = _size < value ? _size : value;

                for (int i = 0; i < elementsToCopy; i++)
                {
                    newBuffer[i] = _buffer[i];
                }

                _buffer = newBuffer;
                _capacity = value;

                if (_size > value)
                {
                    _size = value;
                }
            }
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _size)
                {
                    throw new IndexOutOfRangeException();
                }

                return _buffer[index];
            }
            set
            {
                if (index < 0 || index >= _size)
                {
                    throw new IndexOutOfRangeException();
                }

                _buffer[index] = value;
            }
        }

        private void Reallocate()
        {
            int newCapacity = _capacity == 0 ? 4 : _capacity * 2;
            T[] newBuffer = new T[newCapacity];

            for (int i = 0; i < _size; i++)
            {
                newBuffer[i] = _buffer[i];
            }

            _buffer = newBuffer;
            _capacity = newCapacity;
        }

        public void Add(T element)
        {
            if (_size == _capacity)
            {
                Reallocate();
            }

            _buffer[_size] = element;
            _size++;
        }

        public void Clear()
        {
            _size = 0;
            _capacity = 4;
            _buffer = new T[_capacity];
        }
    }
}
