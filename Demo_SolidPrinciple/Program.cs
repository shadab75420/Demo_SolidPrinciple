using System;

namespace SOLIDDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SRP DEMO ===");
            UserService userService = new UserService();
            userService.RegisterUser("test@gmail.com");

            EmailService emailService = new EmailService();
            emailService.SendWelcomeEmail("test@gmail.com");

            Console.WriteLine("\n=== OCP DEMO ===");
            Shape circle = new Circle(2);
            Shape rectangle = new Rectangle(4, 5);

            AreaCalculator calc = new AreaCalculator();
            Console.WriteLine("Circle Area: " + calc.Calculate(circle));
            Console.WriteLine("Rectangle Area: " + calc.Calculate(rectangle));

            Console.WriteLine("\n=== LSP DEMO ===");
            Shape rect = new Rectangle(3, 4);
            Shape square = new Square(5);

            Console.WriteLine("Rectangle Area: " + rect.Area());
            Console.WriteLine("Square Area: " + square.Area());

            Console.WriteLine("\n=== ISP DEMO ===");
            IWorkable human = new Human();
            human.Work();

            IWorkable robot = new Robot();
            robot.Work();

            Console.WriteLine("\n=== DIP DEMO ===");
            IDatabase db = new SqlDatabase();
            OrderService orderService = new OrderService(db);
            orderService.PlaceOrder();
        }
    }

    // ================= SRP =================
    public class UserService
    {
        public void RegisterUser(string email)
        {
            Console.WriteLine("User saved to database: " + email);
        }
    }

    public class EmailService
    {
        public void SendWelcomeEmail(string email)
        {
            Console.WriteLine("Welcome email sent to: " + email);
        }
    }

    // ================= OCP =================
    public abstract class Shape
    {
        public abstract double Area();
    }

    public class Circle : Shape
    {
        private double radius;
        public Circle(double r) { radius = r; }

        public override double Area()
        {
            return Math.PI * radius * radius;
        }
    }

    public class Rectangle : Shape
    {
        private double width, height;
        public Rectangle(double w, double h)
        {
            width = w;
            height = h;
        }

        public override double Area()
        {
            return width * height;
        }
    }

    public class AreaCalculator
    {
        public double Calculate(Shape shape)
        {
            return shape.Area();
        }
    }

    // ================= LSP =================
    public class Square : Shape
    {
        private double side;
        public Square(double s) { side = s; }

        public override double Area()
        {
            return side * side;
        }
    }

    // ================= ISP =================
    public interface IWorkable
    {
        void Work();
    }

    public interface IEatable
    {
        void Eat();
    }

    public class Human : IWorkable, IEatable
    {
        public void Work()
        {
            Console.WriteLine("Human working...");
        }

        public void Eat()
        {
            Console.WriteLine("Human eating...");
        }
    }

    public class Robot : IWorkable
    {
        public void Work()
        {
            Console.WriteLine("Robot working...");
        }
    }

    // ================= DIP =================
    public interface IDatabase
    {
        void Save();
    }

    public class SqlDatabase : IDatabase
    {
        public void Save()
        {
            Console.WriteLine("Saving order to SQL database...");
        }
    }

    public class OrderService
    {
        private IDatabase database;

        public OrderService(IDatabase db)
        {
            database = db;
        }

        public void PlaceOrder()
        {
            database.Save();
        }
    }
}