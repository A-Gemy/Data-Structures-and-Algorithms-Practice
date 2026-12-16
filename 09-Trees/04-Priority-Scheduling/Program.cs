using System;
using System.Collections.Generic;

namespace Priority_Scheduling
{
    // Represents a task with a name and priority.
    // Lower priority numbers mean higher execution priority.
    class Task
    {
        public string Name { get; }
        public int Priority { get; }

        public Task(string name, int priority)
        {
            Name = name;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"Task: {Name}, Priority: {Priority}";
        }
    }

    class MinHeap
    {
        // Stores tasks in a Min-Heap structure.
        // The task with the smallest priority is always at index 0.
        private readonly List<Task> _heap = new List<Task>();

        public int Count => _heap.Count;

        public bool IsEmpty => _heap.Count == 0;


        // Creates a new Task and inserts it into the heap.
        public void Insert(string name, int priority)
        {
            var task = new Task(name, priority);

            Insert(task);
        }

        public void Insert(Task task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            // Add the new task at the end of the heap.
            _heap.Add(task);

            // Restore the Min-Heap property by moving the task upward.
            HeapifyUp(_heap.Count - 1);
        }

        // Returns the smallest task without removing it.
        public Task Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Heap is empty.");

            return _heap[0];
        }

        // Removes and returns the task with the smallest priority.
        public Task ExtractMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Heap is empty.");

            // The root always contains the minimum element.
            Task minTask = _heap[0];

            // Handle the case where the heap contains only one element.
            if (_heap.Count == 1)
            {
                _heap.RemoveAt(0);
                return minTask;
            }

            // Move the last element to the root.
            int lastIndex = _heap.Count - 1;

            _heap[0] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            // Restore the Min-Heap property by moving the root downward.
            HeapifyDown(0);

            return minTask;
        }

        // Moves a newly inserted element upward until the Min-Heap property is restored.
        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                // Calculate the parent index.
                int parentIndex = (index - 1) / 2;

                // Stop if the parent has a smaller or equal priority.
                if (_heap[parentIndex].Priority <= _heap[index].Priority)
                    break;

                // Swap the current element with its parent.
                Swap(parentIndex, index);

                // Continue from the parent's previous position.
                index = parentIndex;
            }
        }

        // Moves an element downward to restore the Min-Heap property.
        private void HeapifyDown(int index)
        {
            int heapSize = _heap.Count;

            while (true)
            {
                // Calculate the left and right child indices.
                int left = 2 * index + 1;
                int right = 2 * index + 2;

                // Stop if there is no left child.
                if (left >= heapSize)
                    break;

                // Assume the left child has the smallest priority.
                int smallest = left;

                // Check if the right child has a smaller priority.
                if (right < heapSize &&
                    _heap[right].Priority < _heap[left].Priority)
                {
                    smallest = right;
                }

                // Stop if the current element is already smaller than its children.
                if (_heap[index].Priority <= _heap[smallest].Priority)
                    break;

                // Swap with the child that has the smaller priority.
                Swap(index, smallest);

                // Continue from the child's position.
                index = smallest;
            }
        }

        // Swaps two tasks inside the heap.
        private void Swap(int i, int j)
        {
            Task temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }
    }

    class Program
    {
        static void Main()
        {
            MinHeap minHeap = new MinHeap();

            minHeap.Insert(new Task("Task A", 3));
            minHeap.Insert(new Task("Task B", 1));
            minHeap.Insert(new Task("Task C", 2));

            Console.WriteLine("Tasks entered in this order: Task A, Task B, Task C.");

            // Peek returns the minimum task without removing it.
            Console.WriteLine($"\nRead Peek: {minHeap.Peek()}");

            Console.WriteLine("\nExecuting tasks in priority order:\n");

            // Extract tasks one by one in ascending priority order.
            while (!minHeap.IsEmpty)
            {
                Console.WriteLine(minHeap.ExtractMin());
            }


            Console.ReadKey();
        }
    }
}
