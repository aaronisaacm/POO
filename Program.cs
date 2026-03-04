using Poo;

public class Program()
{
    public static void Main(string[] args) 
    {
        var circle = new Circle(20);
        var triangle = new Triangle(10, 20);
        var square = new Square(30);

        Shape[] figrues = { circle, triangle, square };

        foreach (Shape shape in figrues) 
        {
            switch (shape) 
            {
                case Circle:
                    Console.WriteLine($"It is a Circle: Area: {shape.CalculateArea()}");
                    break;
                case Triangle:
                    Console.WriteLine($"It is a Triangle: Area: {shape.CalculateArea()}");
                    break;
                case Square:
                    Console.WriteLine($"It is a Square: Area: {shape.CalculateArea()}");
                    break;
            }
        }

    }
};