using System;

namespace HW11
{
    public class ObjectPool<T> where T : class, IPoolable, new()
    {
        private T[] _objects;
        private int _poolSize;

        public ObjectPool(int size)
        {
            if (size < 1)
            {
                throw new ArgumentException("Pool size must be at least 1");
            }

            _poolSize = size;
            _objects = new T[_poolSize];

            for (int i = 0; i < _poolSize; i++)
            {
                _objects[i] = new T();
                _objects[i].Deactivate();
            }
        }

        public int ActiveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _poolSize; i++)
                {
                    if (_objects[i].IsActive)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public int AvailableCount
        {
            get
            {
                return _poolSize - ActiveCount;
            }
        }

        public T? Get()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                if (!_objects[i].IsActive)
                {
                    _objects[i].Reset();
                    _objects[i].Activate();
                    return _objects[i];
                }
            }

            return null;
        }

        public void Return(T obj)
        {
            bool found = false;

            for (int i = 0; i < _poolSize; i++)
            {
                if (_objects[i] == obj)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                throw new ArgumentException("Object does not belong to this pool");
            }

            obj.Deactivate();
        }

        public void ReturnAll()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                _objects[i].Deactivate();
            }
        }
    }
}
