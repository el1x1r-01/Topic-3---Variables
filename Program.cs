using static System.Net.Mime.MediaTypeNames;

namespace Topic_3___Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variables

            string firstName, lastName, eyeColor, hairColor, teeth;
            int age, height, weight;

            firstName = "John";
            lastName = "Smith";
            age = 35;       // not a lie
            height = 74;    // inches
            weight = 180;   // lbs
            eyeColor = "Blue";
            hairColor = "Brown";
            teeth = "White";
            
            Console.WriteLine("Let's talk about " + firstName + " " + lastName + ".");
            Console.WriteLine("He's " + height + " inches (or " + (height * 2.54) + "cm) tall.");
            Console.WriteLine("He's " + weight + " pounds (or " + (weight * 0.45359237) + "kg) heavy.");
            Console.WriteLine("Actually, that's not too heavy.");
            Console.WriteLine("His eyes are " + eyeColor + " and his hair is " + hairColor + ".");
            Console.WriteLine("His teeth are usually " + teeth + " depending on the coffee.");

            //This line is tricky; try to get it exactly right.
            Console.WriteLine("If I add " + age + ", " + height + ", and " + weight 
                + ", I get " + (age + height + weight) + ".");

            Console.WriteLine("");

            //Assigning values

            string name = "Jonathan";
            Console.WriteLine(name);
            name = "Jon";
            Console.WriteLine(name);

            Console.WriteLine("");

            int myNumber = 15;
            Console.WriteLine(myNumber);
            myNumber = 20;
            Console.WriteLine(myNumber);

            Console.WriteLine("");

            double height2 = 1.62;
            Console.WriteLine(height2);

            Console.WriteLine("");

            int age2 = 15;
            Console.WriteLine(age2 / 2);

            double age3 = 15.0;
            Console.WriteLine(age3 / 2);

            Console.WriteLine("");

            //Constants

            const double Tax = 0.13;
            double item1Tax, item1Price = 5.99;

            item1Tax = item1Price * Tax;
            Console.WriteLine("The tax on your item is " + item1Tax.ToString("C"));
        }
    }
}
