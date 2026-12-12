using System;
using System.Collections.Generic;
using System.Linq;

namespace File_System_Organization
{
    class Program
    {
        #region Composite Approach

        public abstract class FileSystemNode
        {
            public string Name { get; }

            protected FileSystemNode(string name)
            {
                Name = name;
            }

            public abstract void Display(int depth = 0);

            protected void PrintIndentation(int depth)
            {
                Console.Write(new string(' ', Math.Max(0, depth - 1) * 4));
            }
        }

        public class File : FileSystemNode
        {
            public File(string name) : base(name) { }

            public override void Display(int depth = 0)
            {
                PrintIndentation(depth);
                Console.WriteLine($"- File: {Name}");
            }
        }

        public class Directory : FileSystemNode
        {
            private readonly List<FileSystemNode> _children = new List<FileSystemNode>();

            public Directory(string name) : base(name) { }

            public override void Display(int depth = 0)
            {
                PrintIndentation(depth);

                if (depth == 0)
                    Console.WriteLine($"Directory: {Name}");
                else
                    Console.WriteLine($"+ Directory: {Name}");

                foreach (var child in _children.OrderBy(child => child is Directory ? 0 : 1))
                {
                    child.Display(depth + 1);
                }
            }

            public void Add(FileSystemNode item)
            {
                if (item == null)
                    throw new ArgumentNullException(nameof(item));

                _children.Add(item);
            }
        }

        #endregion

        #region Simple Approach

        class SimpleFileSystemNode
        {
            public string Name { get; }
            public bool IsDirectory { get; }

            private readonly List<SimpleFileSystemNode> _children = new List<SimpleFileSystemNode>();

            public SimpleFileSystemNode(string name, bool isDirectory)
            {
                Name = name;
                IsDirectory = isDirectory;
            }

            public void Add(SimpleFileSystemNode item)
            {
                if (item == null)
                    throw new ArgumentNullException(nameof(item));

                if (!IsDirectory)
                    throw new InvalidOperationException("A file cannot contain children.");

                _children.Add(item);
            }

            public void Print(int indent = 0)
            {
                PrintIndentation(indent);

                if (IsDirectory)
                {
                    if (indent == 0)
                        Console.WriteLine($"Directory: {Name}");
                    else
                        Console.WriteLine($"+ Directory: {Name}");
                }
                else
                {
                    Console.WriteLine($"- File: {Name}");
                }

                foreach (var child in _children.OrderBy(child => child.IsDirectory ? 0 : 1))
                {
                    child.Print(indent + 1); // Recursively print child nodes
                }
            }

            private void PrintIndentation(int depth)
            {
                Console.Write(new string(' ', Math.Max(0, depth - 1) * 4));
            }
        }

        #endregion

        static void RunCompositeApproach()
        {
            var root = new Directory("root");

            var documents = new Directory("Documents");
            var photos = new Directory("Photos");
            var vacation = new Directory("Vacation");

            var resume = new File("Resume.docx");
            var project = new File("Project.pdf");
            var diving = new File("Diving.jpg");
            var family = new File("Family.jpg");
            var img1 = new File("img1.jpg");
            var img2 = new File("img2.jpg");

            root.Add(documents);
            root.Add(photos);

            documents.Add(resume);
            documents.Add(project);

            photos.Add(diving);
            photos.Add(family);
            photos.Add(vacation);

            vacation.Add(img1);
            vacation.Add(img2);

            root.Display();
        }

        static void RunSimpleApproach()
        {
            var root = new SimpleFileSystemNode("root", true);

            var documents = new SimpleFileSystemNode("Documents", true);
            var photos = new SimpleFileSystemNode("Photos", true);
            var vacation = new SimpleFileSystemNode("Vacation", true);

            var resume = new SimpleFileSystemNode("Resume.docx", false);
            var project = new SimpleFileSystemNode("Project.pdf", false);
            var diving = new SimpleFileSystemNode("Diving.jpg", false);
            var family = new SimpleFileSystemNode("Family.jpg", false);
            var img1 = new SimpleFileSystemNode("img1.jpg", false);
            var img2 = new SimpleFileSystemNode("img2.jpg", false);

            root.Add(documents);
            root.Add(photos);

            documents.Add(resume);
            documents.Add(project);

            photos.Add(diving);
            photos.Add(family);
            photos.Add(vacation);

            vacation.Add(img1);
            vacation.Add(img2);

            root.Print();
        }

        static void Main()
        {
            Console.WriteLine("========== Composite Approach ==========\n");
            RunCompositeApproach();

            Console.WriteLine("\n========== Simple Approach ==========\n");
            RunSimpleApproach();


            Console.ReadKey();
        }
    }
}
