using System;

namespace ADS.A1
{
    public class RingBufferQueue<T>
    {
        private T[] items;
        private int head;
        private int count;
        private readonly bool canGrow;

        public RingBufferQueue(int capacity, bool canGrow = false)
        {
            head = 0;
            count = 0;
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException("The capacity is below 1...");
            }
            items = new T[capacity];
            this.canGrow = canGrow;
        }

        public int Count => count;

        public int Capacity => items.Length;

        public bool IsFull => count == items.Length;

        public void Enqueue(T item)
        {
            if (IsFull)
            {
                // The queue is full and can be grow
                if (canGrow) Grow();
                // full but cannot grow
                else
                {
                    throw new InvalidOperationException("Enqueue a Queue that is full and cannot grow.");
                }
            }
            // The next insert index will equal to (head + count) % items.Length,
            // since head can be changed if dequeue happened.
            items[(head + count) % items.Length] = item;
            count++;
        }

        public T Dequeue()
        {
            // throw exception when Queue is empty
            if (count == 0)
            {
                throw new InvalidOperationException("Dequeue a empty Queue.");
            }
            // record the T needs to retrun
            T res = items[head];
            // actually remove T from the list, head move to the next index
            items[head++] = default;
            // wraps the head if the head >= items.Length
            head = head % items.Length;
            count--;
            return res;
        }

        public T Peek()
        {
            // Queue is empty
            if (count == 0)
            {
                throw new InvalidOperationException("Dequeue a empty Queue.");
            }

            // Queue is not empty
            return items[head];
        }

        private void Grow()
        {
            // create a double sized temp array to copy the items
            T[] newItems = new T[items.Length * 2];
            // loop for number of itmes
            for (int i = 0; i < count; i++)
            {
                // the new array start at index 0, copying the items starts from the head.
                // if head + i reaches the end of the index of items, % items.Length can wrap it to the start of items[].
                newItems[i] = items[(head + i) % items.Length];
            }

            // assign the newItems array to items.
            items = newItems;

            // set head index back to 0, since the new items arrays starts from index 0.
            head = 0;
        }
    }
}
