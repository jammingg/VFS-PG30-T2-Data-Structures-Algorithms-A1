using System;
using System.Collections;
using System.Collections.Generic;

namespace ADS.A1
{
    public class DoublyNode<T>
    {
        public T Value;
        public DoublyNode<T> Next;
        public DoublyNode<T> Prev;

        public DoublyNode(T value)
        {
            Value = value;
        }
    }

    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        private DoublyNode<T> head;
        private DoublyNode<T> tail;
        private int count;

        public int Count => count;

        public T this[int index]
        {
            // GetNodeAt(index) will return the DoublyNode<T> at the index, see GetNodeAt() for detail.
            get => GetNodeAt(index).Value;
            set => GetNodeAt(index).Value = value;
        }
 
        public void AddFirst(T item)
        {
            // create a new DoublyNode<T> with the item
            DoublyNode<T> newNode = new DoublyNode<T>(item);
            
            //list is not empty
            if(head!= null)
            {
                // add to Prev of head
                head.Prev = newNode;
            }
            // empty list, head = tail = new Node
            else
            {
                tail = newNode;
            }
            // assign head to newNode's next
            newNode.Next = head;
            // assign newNode to head
            head = newNode;
            count++;
        }

        public void AddLast(T item)
        {
            // create a new DoublyNode<T> with the item
            DoublyNode<T> newNode = new DoublyNode<T>(item);

            // list is not empty
            if (tail != null)
            {
                // add new Node to the tail next
                tail.Next = newNode;
                
            }
            // list is empty, head = tail = new Node
            else
            {
                head = newNode;
            }
            newNode.Prev = tail;
            tail = newNode;
            count++;
        }

        public void Insert(int index, T item)
        {
            // Index out of range
            if (index < 0 || index > count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is outside 0...{count}.");
            }
            // index == 0 means add to the front of head
            if (index == 0)
            {
                AddFirst(item);
                return;
            }
            // index == count means add to the end of tail
            if (index == count)
            {
                AddLast(item);
                return;
            }
            // create a new DoublyNode<T> with the item
            DoublyNode<T> newNode = new DoublyNode<T>(item);
            // a. find the current node at index
            DoublyNode<T> cur = GetNodeAt(index);
            // b. get the node that is Prev of the index
            DoublyNode<T> curPrev = cur.Prev;
            
            // before: b <-> a
            // goal: b <-> x <-> a
            // x.Prev = b   b <- x
            // x.Next = a   x -> a
            // b.Next = x   b <-> x
            // a.Prev = x   x <-> a
            newNode.Prev = curPrev;
            newNode.Next = cur;
            curPrev.Next = newNode;
            cur.Prev = newNode;
            count++;
        }

        public T RemoveFirst()
        {
            // empty list, throw exception
            if (count == 0)
            {
                throw new InvalidOperationException("The list is empty.");
            }
            // head <-> list
            // rmNode = head <-> list
            DoublyNode<T> rmNode = head;
            // rmNode <-> head <-> list
            head = head.Next;
            // there are more Nodes left in the list
            if(head != null)
            {
                // rmNode -> head <-> list, rmNode cannot be found in the list, since Prev = null <- head
                head.Prev = null;
            }
            // only one Node left
            else
            {
                // rmNode -> head = tail = null
                tail = null;
            }
            count--;

            return rmNode.Value;
        }

        public T RemoveLast()
        {
            // empty list, throw exception
            if (count == 0)
            {
                throw new InvalidOperationException("The list is empty.");
            }
            // list <-> tail = rmNode
            DoublyNode<T> rmNode = tail;
            // list <-> tail <-> rmNode
            tail = tail.Prev;

            if (tail != null)
            {
                // list <-> tail <- rmNode, rmNode is not able to find in the list, since tail -> next is null
                tail.Next = null;
            }
            else
            {
                // head = tail = null
                head = null;
            }
            count--;
            return rmNode.Value;
        }

        public void RemoveAt(int index)
        {
            // check if index is out of bound
            CheckIndex(index);
            // index == 0 means RemoveFirst
            if (index == 0)
            {
                RemoveFirst();
                return;
            }
            // index == count - 1 means RemoveLast
            if (index == count - 1)
            {
                RemoveLast();
                return;
            }
            // find the rmNode at index
            DoublyNode<T> rmNode = GetNodeAt(index);
            // x <-> rmNode <-> y
            // x -> y
            rmNode.Prev.Next = rmNode.Next;
            // x <- y
            rmNode.Next.Prev = rmNode.Prev;
            // now x <-> y, and rmNode is not in the list anymore
            count--;
        }

        public bool Contains(T item)
        {
            DoublyNode<T> node = head;
            // loop through the list until node is null
            while (node != null)
            {
                // find it
                if (EqualityComparer<T>.Default.Equals(node.Value, item)) return true;
                // Iterate throught the list
                node = node.Next;
            }
            return false;
        }

        public void Clear()
        {
            // let the garbage collector do the work :)
            head = null;
            tail = null;
            count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            // create a node that help iterate throught the list
            DoublyNode<T> temp = head;
            // when the node is not null
            while (temp != null)
            {
                yield return temp.Value;
                // iterate
                temp= temp.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // check if index is out of bound
        private void CheckIndex(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is outside 0...{count - 1}.");
            }
        }
        private DoublyNode<T> GetNodeAt(int index)
        {
            CheckIndex(index);
            DoublyNode<T> temp;
            // if index is less than half of the list, iterate from head
            if (index < count / 2)
            {
                temp = head;
                for (int i = 0; i < index; i++)
                {
                    temp = temp.Next;
                }
            }
            // if index is large than half of the list, iterate from tail to head
            else
            {
                temp = tail;
                for (int i = count - 1; i > index; i--)
                {
                    temp = temp.Prev;
                }
            }
            return temp;
        }
    }
}
