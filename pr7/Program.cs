using System;

namespace AbstractClassesTask
{
    abstract class Figure
    {
        protected double Parameter1;
        protected double Parameter2;
        protected double Parameter3;

        public Figure(double p1, double p2, double p3)
        {
            this.Parameter1 = p1;
            this.Parameter2 = p2;
            this.Parameter3 = p3;
        }

        public abstract double GetSidesOrDimensions();
        public abstract double GetPerimeter();
        public abstract double GetArea();
        public abstract string ui();
    }

    class Circle : Figure
    {
        public Circle(double radius) : base(radius, 0, 0) { }

        public override double GetSidesOrDimensions()
        {
            return this.Parameter1;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * this.Parameter1;
        }

        public override double GetArea()
        {
            return Math.PI * Math.Pow(this.Parameter1, 2);
        }

        public override string ui()
        {
            return "Круг -> Радіус: " + GetSidesOrDimensions() +
                   "; Периметр: " + Math.Round(GetPerimeter(), 2) +
                   "; Площа: " + Math.Round(GetArea(), 2);
        }
    }

    class Rectangle : Figure
    {
        public Rectangle(double sideA, double sideB) : base(sideA, sideB, 0) { }

        public override double GetSidesOrDimensions()
        {
            return this.Parameter1 + this.Parameter2;
        }

        public override double GetPerimeter()
        {
            return 2 * (this.Parameter1 + this.Parameter2);
        }

        public override double GetArea()
        {
            return this.Parameter1 * this.Parameter2;
        }

        public override string ui()
        {
            return "Прямокутник -> Сторона A: " + this.Parameter1 + ", Сторона B: " + this.Parameter2 +
                   "; Периметр: " + GetPerimeter() +
                   "; Площа: " + GetArea();
        }
    }

    class Triangle : Figure
    {
        public Triangle(double sideA, double sideB, double sideC) : base(sideA, sideB, sideC) { }

        public override double GetSidesOrDimensions()
        {
            return this.Parameter1;
        }

        public override double GetPerimeter()
        {
            return this.Parameter1 + this.Parameter2 + this.Parameter3;
        }

        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - this.Parameter1) * (p - this.Parameter2) * (p - this.Parameter3));
        }

        public override string ui()
        {
            return "Трикутник -> Сторони: " + this.Parameter1 + ", " + this.Parameter2 + ", " + this.Parameter3 +
                   "; Периметр: " + GetPerimeter() +
                   "; Площа: " + Math.Round(GetArea(), 2);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Circle circle = new Circle(5);
            Rectangle rect = new Rectangle(4, 6);
            Triangle triangle = new Triangle(3, 4, 5);

            Console.WriteLine(circle.ui());
            Console.WriteLine(rect.ui());
            Console.WriteLine(triangle.ui());

            Console.ReadLine();
        }
    }
}