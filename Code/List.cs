using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code
{
    public class List<T>
    {
        public int length { private set; get; }
        private T[] list;

        public List()
        {
            length = 0;
            list = new T[length];
        }

        public T[] Array() { return list; }

        public T Item(int pos) { return list[pos]; }

        public void Add(T item)
        {
            length++;
            T[] temporaryArray = new T[length];
            for (int i = 0; i < length - 1; i++)
            {
                temporaryArray[i] = list[i];
            }
            temporaryArray[length - 1] = item;
            list = temporaryArray;
        }

        public int[] Find(T element)
        {
            List<int> positions = new List<int>();
            for (int i = 0; i < length; i++)
            {
                if (list[i].Equals(element))
                {
                    positions.Add(i);
                }
            }
            return positions.Array();
        }

        public void Remove(int pos)
        {
            length--;
            for(int i = 0; i < length; i++)
            {
                if (i >= pos)
                    list[i] = list[i + 1];
            }
            T[] temporaryList = new T[length];
            for (int i = 0; i < length; i++)
            {
                temporaryList[i] = list[i];
            }
            list = temporaryList;
            return;
        }

        public void Remove(int[] positions)
        {
            foreach (int pos in positions)
                Remove(pos);
            return;
        }

        public void Remove(T element)
        {
            Remove(Find(element));
            return;
        }
    }
}