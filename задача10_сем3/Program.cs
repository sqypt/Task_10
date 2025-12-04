using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задача10_сем3
{
    public class MyVector<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;
        private IComparer<T> comparer;

        public MyVector(int initialCapacity, int capacity)
        {
            if (initialCapacity < 0)
                throw new ArgumentException("Ёмкость не может быть отрицательной");
            elementData = new T[initialCapacity];
            elementCount = 0;
            capacityIncrement = capacity;
            comparer = Comparer<T>.Default;
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0)
        { }
        public MyVector() : this(10, 0)
        { }
        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            elementCount = a.Length;
            elementData = new T[elementCount];
            capacityIncrement = 0;
            Array.Copy(a, elementData, elementCount);
            comparer = Comparer<T>.Default;
        }

        public void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount] = e;
            elementCount++;
        }
        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            Array.Copy(a, 0, elementData, elementCount, a.Length);
            elementCount += a.Length;
        }
        public void Clear()
        {
            for (int i = 0; i < elementCount; i++)
                elementData[i] = default(T);
            elementCount = 0;
        }

        public bool Contains(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                    if (elementData[i] == null)
                        return true;
            }
            else if (o is T typedObj)
            {
                for (int i = 0; i < elementCount; i++)
                    if (comparer.Compare(typedObj, elementData[i]) == 0)
                        return true;
            }
            return false;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentException(nameof(a));
            foreach (T item in a)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }

        public bool IsEmpty()
        {
            return elementCount == 0;
        }

        public bool Remove(object o)
        {
            int index = IndexOf(o);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        public bool RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            bool modified = false;
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (Array.IndexOf(a, elementData[i]) >= 0)
                {
                    RemoveAt(i);
                    modified = true;
                }
            }
            return modified;
        }

        public bool RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            bool modified = false;
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (Array.IndexOf(a, elementData[i]) < 0)
                {
                    RemoveAt(i);
                    modified = true;
                }
            }
            return modified;
        }

        public int Size()
        {
            return elementCount;
        }

        public object[] ToArray()
        {
            object[] result = new object[elementCount];
            for (int i = 0; i < elementCount; i++)
            {
                result[i] = elementData[i];
            }
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
            {
                T[] result = new T[elementCount];
                Array.Copy(elementData, result, elementCount);
                return result;
            }
            else if (a.Length >= elementCount)
            {
                Array.Copy(elementData, a, elementCount);
                if (a.Length > elementCount)
                    a[elementCount] = default(T);
                return a;
            }
            else
            {
                return ToArray(null);
            }
        }

        public void Add(int index, T e)
        {
            CheckIndexForAdd(index);
            EnsureCapacity(elementCount + 1);

            if (index < elementCount)
            {
                Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            }

            elementData[index] = e;
            elementCount++;
        }


        public void AddAll(int index, T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            CheckIndexForAdd(index);
            EnsureCapacity(elementCount + a.Length);

            if (index < elementCount)
            {
                Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
            }

            Array.Copy(a, 0, elementData, index, a.Length);
            elementCount += a.Length;
        }

        public T Get(int index)
        {
            CheckIndex(index);
            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else if (o is T typedObj)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (comparer.Compare(typedObj, elementData[i]) == 0)
                        return i;
                }
            }
            return -1;
        }

        public int LastIndexOf(object o)
        {
            if (o == null)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else if (o is T typedObj)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (comparer.Compare(typedObj, elementData[i]) == 0)
                        return i;
                }
            }
            return -1;
        }

        public T Remove(int index)
        {
            CheckIndex(index);
            T oldValue = elementData[index];

            int numMoved = elementCount - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }

            elementData[elementCount - 1] = default(T);
            elementCount--;
            return oldValue;
        }

        public T Set(int index, T e)
        {
            CheckIndex(index);
            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }

        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentException("Некорректные индексы");

            int length = toIndex - fromIndex;
            T[] subArray = new T[length];
            Array.Copy(elementData, fromIndex, subArray, 0, length);
            return new MyVector<T>(subArray);
        }

        public T FirstElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[0];
        }

        public T LastElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[elementCount - 1];
        }

        public void RemoveElementAt(int pos)
        {
            Remove(pos);
        }

        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentException("Некорректные индексы");

            int numMoved = elementCount - end;
            if (numMoved > 0)
                Array.Copy(elementData, end, elementData, begin, numMoved);

            int newCount = elementCount - (end - begin);
            for (int i = newCount; i < elementCount; i++)
                elementData[i] = default(T);

            elementCount = newCount;
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                    if (newCapacity < minCapacity)
                        newCapacity = minCapacity;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                    if (newCapacity < minCapacity)
                        newCapacity = minCapacity;
                }

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, elementCount);
                elementData = newArray;
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора [0, {elementCount - 1}]");
        }

        private void CheckIndexForAdd(int index)
        {
            if (index < 0 || index > elementCount)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора [0, {elementCount}]");
        }

        private void RemoveAt(int index)
        {
            CheckIndex(index);

            int numMoved = elementCount - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }

            elementData[elementCount - 1] = default(T);
            elementCount--;
        }

        public T this[int index]
        {
            get => Get(index);
            set => Set(index, value);
        }
    }


    internal class Program
    {

        static void Main(string[] args)
        {

        }
    }
}
