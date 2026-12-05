using System;

namespace Homework
{
    internal class Array : IOutput, IMath, ISort
    {
        private int[] _items;

        public Array(int size)
        {
            _items = new int[size];
        }

        public Array(int[] items)
        {
            _items = items;
        }

        public int this[int index]
        {
            get { return _items[index]; }
            set { _items[index] = value; }
        }

        public void Show()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                Console.Write(_items[i] + " ");
            }
            Console.WriteLine();
        }

        public void Show(string info)
        {
            Console.WriteLine(info);
            Show();
        }

        public int Max()
        {
            int max = _items[0];
            for (int i = 1; i < _items.Length; i++)
            {
                if (_items[i] > max)
                {
                    max = _items[i];
                }
            }
            return max;
        }

        public int Min()
        {
            int min = _items[0];
            for (int i = 1; i < _items.Length; i++)
            {
                if (_items[i] < min)
                {
                    min = _items[i];
                }
            }
            return min;
        }

        public float Avg()
        {
            int sum = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                sum += _items[i];
            }
            return (float)sum / _items.Length;
        }

        public bool Search(int valueToSearch)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] == valueToSearch)
                {
                    return true;
                }
            }
            return false;
        }

        public void SortAsc()
        {
            for (int i = 0; i < _items.Length - 1; i++)
            {
                for (int j = i + 1; j < _items.Length; j++)
                {
                    if (_items[i] > _items[j])
                    {
                        int temp = _items[i];
                        _items[i] = _items[j];
                        _items[j] = temp;
                    }
                }
            }
        }

        public void SortDesc()
        {
            for (int i = 0; i < _items.Length - 1; i++)
            {
                for (int j = i + 1; j < _items.Length; j++)
                {
                    if (_items[i] < _items[j])
                    {
                        int temp = _items[i];
                        _items[i] = _items[j];
                        _items[j] = temp;
                    }
                }
            }
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
            {
                SortAsc();
            }
            else
            {
                SortDesc();
            }
        }
    }
}