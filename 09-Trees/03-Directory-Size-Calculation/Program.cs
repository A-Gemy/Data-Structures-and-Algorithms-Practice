using System;
using System.Collections.Generic;
using System.Linq;

namespace Directory_Size_Calculation
{
    class Program
    {
        abstract class FileSystemNode
        {
            public string Name { get; }

            protected FileSystemNode(string name)
            {
                Name = name;
            }

            public abstract int GetSize();

            public abstract void Print(int depth = 0);

        }

        class File : FileSystemNode
        {
            private int Size { get; }

            public File(string name, int size) : base(name) 
            {
                Size = size;
            }

            public override int GetSize()
            {
                return Size;
            }

            public override void Print(int depth = 0)
            {
                Console.WriteLine($"{new string(' ', depth * 3)}- File: {Name} ({Size} bytes)");
            }
        }

        class Directory : FileSystemNode
        {
            private readonly List<FileSystemNode> _children = 
                new List<FileSystemNode>();

            public Directory(string name) : base(name) { }

            public void Add(FileSystemNode node)
            {
                if (node == null)
                    throw new ArgumentNullException(nameof(node));

                _children.Add(node);
            }

            public override int GetSize()
            {
                int totalSize = 0;

                foreach (var child in _children)
                {
                    totalSize += child.GetSize();
                }

                return totalSize;
            }

            public override void Print(int depth = 0)
            {
                Console.WriteLine($"{new string(' ', depth * 3)}+ Directory: {Name}");

                foreach (var child in _children.OrderBy(child => child is Directory ? 0 : 1))
                {
                    child.Print(depth + 1);
                }
            }
        }

        static void Main()
        {
            // Create directories
            var root = new Directory("root");
            var documents = new Directory("Documents");
            var photos = new Directory("Photos");

            // Add files to directories
            root.Add(new File("Readme.txt", 100));

            documents.Add(new File("Report.pdf", 400));
            documents.Add(new File("Notes.txt", 200));

            photos.Add(new File("Image1.jpg", 300));
            photos.Add(new File("Image2.jpg", 500));

            // Build directory structure
            root.Add(documents);
            root.Add(photos);

            // Display directory structure
            Console.WriteLine("Directory Structure:");
            root.Print();

            // Calculate and display total size
            Console.WriteLine($"\nTotal size of the directory: {root.GetSize()} bytes");


            Console.ReadKey();
        }
    }
}
