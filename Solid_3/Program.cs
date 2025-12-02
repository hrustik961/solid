using System;

//LSP

namespace Solid3
{
    interface Ifigure
    {
        int GetArea();
    }

    class Rectangle : Ifigure
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int GetArea()
        {
            return Width * Height;
        }
    }

    class Square : Ifigare
    {
        private int _side;

        public int Side
        {
            get { return _side; }
            set { _side = value; }
        }
        public int GetArea()
        {
            return _side * _side;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle();
            rect.Width = 5;
            rect.Height = 10;
            Console.WriteLine(rect.GetArea());

            Square rect = new Square();
            rect.Width = 5;
            rect.Height = 10;
            Console.WriteLine(rect.GetArea());

            Console.ReadKey();
        }
    }
}


//квадрат наслідується від прямокутника!!!
/*class Square : Rectangle
{
    public override int Width
    {
        get { return base.Width; }
        set
        {
            base.Height = value;
            base.Width = value;
        }
    }
    public override int Height
    {
        get { return base.Height; }
        set
        {
            base.Height = value;
            base.Width = value;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Square();
            rect.Width = 5;
            rect.Height = 10;

            Console.WriteLine(rect.GetRectangleArea());
            //Відповідь 100? Що не так??? бо ми підставили квадрат замість прямокутника
            Console.ReadKey();
        }
    }
} */