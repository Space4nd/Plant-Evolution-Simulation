using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code
{
    public class List<T>
    {
        public int Count { private set; get; }
        private T[] list;

        public List()
        {
            Count = 0;
            list = new T[100];
        }

        public T[] Array(int? index = null)
        {
            return list[0..(index ?? Count)]; 
        }

        public T Item(int pos) { return list[pos]; }

        public void Add(T item)
        {
            if (Count >= list.Length)
            {
                T[] temporaryArray = new T[Count + 100];
                for (int i = 0; i < Count; i++)
                {
                    temporaryArray[i] = list[i];
                }
                list = temporaryArray;
            }
            list[Count] = item;
            Count++;
        }

        public int[] Find(T element)
        {
            List<int> positions = new List<int>();
            for (int i = 0; i < Count; i++)
            {
                if (list[i].Equals(element))
                {
                    positions.Add(i);
                }
            }
            return positions.Array();
        }

        public T Remove(int pos)
        {
            T item = list[pos];
            for(int i = 0; i < Count - 1; i++)
            {
                if (i >= pos)
                    list[i] = list[i + 1];
            }
            Count--;
            if (Count < list.Length - 150 && list.Length > 150)
            {
                T[] temporaryList = new T[list.Length - 150];
                for (int i = 0; i < Count; i++)
                {
                    temporaryList[i] = list[i];
                }
                list = temporaryList;
            }
            return item;
        }

        public T[] Remove(int[] positions)
        {
            List<T> list = new List<T>();
            foreach (int pos in positions)
                list.Add(Remove(pos));
            return list.Array();
        }

        public object Remove(T element)
        {
            T[] list = Remove(Find(element));
            return list.Length > 0 ? list : list[0];
        }

        public void Clear()
        {
            Count = 0;
            list = new T[100];
        }
    }
}