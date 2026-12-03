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

        public void Insert(int index, T element)
        {
            if (index < 0 || index > _size)
            {
                throw new IndexOutOfRangeException();
            }

            if (_size == _capacity)
            {
                Reallocate();
            }

            for (int i = _size; i > index; i--)
            {
                _buffer[i] = _buffer[i - 1];
            }

            _buffer[index] = element;
            _size++;
        }

        public void Erase(int index)
        {
            if (index < 0 || index >= _size)
            {
                throw new IndexOutOfRangeException();
            }

            for (int i = index; i < _size - 1; i++)
            {
                _buffer[i] = _buffer[i + 1];
            }

            _size--;
            _buffer[_size] = default!;
        }

        public int IndexOf(T element)
        {
            for (int i = 0; i < _size; i++)
            {
                if (_buffer[i] == null && element == null)
                {
                    return i;
                }

                if (_buffer[i] != null && _buffer[i]!.Equals(element))
                {
                    return i;
                }
            }

            return -1;
        }

        public bool Contains(T element)
        {
            return IndexOf(element) != -1;
        }

        public void Clear()
        {
            _size = 0;
            _capacity = 4;
            _buffer = new T[_capacity];
        }

        public void Reverse()
        {
            for (int i = 0; i < _size / 2; i++)
            {
                T temp = _buffer[i];
                _buffer[i] = _buffer[_size - 1 - i];
                _buffer[_size - 1 - i] = temp;
            }
        }

        public MyList<T> Filter(Predicate<T> condition)
        {
            MyList<T> result = new MyList<T>();

            for (int i = 0; i < _size; i++)
            {
                if (condition(_buffer[i]))
                {
                    result.Add(_buffer[i]);
                }
            }

            return result;
        }
    }
}
