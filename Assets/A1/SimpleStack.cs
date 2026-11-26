using System;

namespace ADS.A1
{
    public class SimpleStack<T>
    {
        // using array to impletment the stack
        private const int StartingCapacity = 4;

        private T[] items;
        private int count;

        // constructor
        public SimpleStack()
        {
            items = new T[StartingCapacity];
            count = 0;
        }

        // getter for count
        public int Count => count;

        public void Push(T item)
        {
            // if full, grow()
            if (count >= items.Length) Grow();
            // insert and increate count
            items[count++] = item;
        }

        public T Pop()
        {
            // check if empty
            throwEmpty();
            // record the return item and decrease the count
            T res = items[--count];
            // remove the item from the stack
            items[count] = default;
            return res;
        }

        public T Peek()
        {
            // check if empty
            throwEmpty();
            // return the first item of the stack
            T res = items[count-1];
            return res;
        }
        private void Grow()
        {
            // new array is double sized of the old one
            T[] newItems = new T[items.Length * 2];
            for (int i = 0; i < count; i++)
            {
                // copy each item
                newItems[i] = items[i];
            }
            // assign new items array to the old one
            items = newItems;
        }

        // if the stack is empty.
        private void throwEmpty()
        {
            if (count == 0)
            {
                throw new InvalidOperationException("The stack is empty.");
            }
        }
    }
}
