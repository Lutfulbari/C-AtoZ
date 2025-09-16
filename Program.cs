
using System;
using System.Reflection.Metadata.Ecma335;

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Full Stack .NET Developer Course – Class 0 Assignment");

// Console.WriteLine("0");
/*
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter your name:");

        string UserName = Console.ReadLine();

        Console.WriteLine($"Hello, {UserName}!");
        
    }
}


class Program
{
    static void Main(string[] args)
    {
        int i = 0;

        Console.WriteLine("Mim = {0}", int.MinValue);
        Console.WriteLine("Max = {0}", int.MaxValue);       

        
    }
}





class Program
{
    static void Main(string[] args)
    {
        double d = 123.2222445654;


        Console.WriteLine(d);
        
        
    }
}



class Program
{
    static void Main(string[] args)
    {
        float f = 123.2222445654f;

        Console.WriteLine(f);
    }
}



class Program
{
    static void Main(string[] args)
    {
        String Name = "LutfulBariMusa";

        Console.WriteLine(Name);
    }
}




class Program
{
    static void Main(string[] args)
    {
        string Name = "One \n Two \n Three";

        Console.WriteLine(Name);
    }
}


class Program
{
    static void Main(string[] args)
    {
        string Name = "One \t Two \t Three";

        Console.WriteLine(Name);
    }
}




class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        int Result = Numerator / Denumerator;

        Console.WriteLine("Result = {0}", Result); 


    }
}


class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        double Result = (double)Numerator % Denumerator;

        Console.WriteLine("Result = {0}", Result);

    }
}




class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        double Result = Numerator + Denumerator;

        Console.WriteLine("Result = {0}", Result);

    }
}


class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        double Result = Numerator - Denumerator;

        Console.WriteLine("Result = {0}", Result);

    }
}




class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        double Result = Numerator / Denumerator;

        Console.WriteLine("Result = {0}", Result);

    }
}




class Program
{
    static void Main(string[] args)
    {
        int Numerator = 10;
        int Denumerator = 2;

        double Result = Numerator * Denumerator;

        Console.WriteLine("Result = {0}", Result);

    }
}




//Common Operator In C#


class Program
{
    static void Main(string[] args)
    {
        int Number = 10;
        int AnotherNumber = 20;

        if (Number == 10 && AnotherNumber == 20)
        {
            Console.WriteLine("Condition is True");
        }
        else
        {
            Console.WriteLine("Condition is False");
        }

    }
}



class Program
{
    static void Main(string[] args)
    {
        int Number = 10;
        int AnotherNumber = 21;

        if (Number == 10 && AnotherNumber == 20)
        {
            Console.WriteLine("Condition is True");
        }
        else
        {
            Console.WriteLine("Condition is False");
        }

    }
}



class Program
{
    static void Main(string[] args)
    {
        int Number = 10;
        int AnotherNumber = 21;

        if (Number == 10 || AnotherNumber == 20)
        {
            Console.WriteLine("Condition is True");
        }
       

    }
}



class Program
{
    static void Main(string[] args)
    {
        int Number = 10;

        Boolean IsNumber10;

        if (Number == 10)

        {
            IsNumber10 = true;
        }
        else
        {
            IsNumber10 = false;
        }
        Console.WriteLine("IsNumber10 = {0}", IsNumber10);

    }
}





class Program
{
    static void Main(string[] args)
    {
        int Number = 15;

        Boolean IsNumber10;

        if (Number == 10)

        {
            IsNumber10 = true;
        }
        else
        {
            IsNumber10 = false;
        }
        Console.WriteLine("IsNumber10 = {0}", IsNumber10);

    }
}



class Program
{
    static void Main(string[] args)
    {
        int Number = 10;

        Boolean IsNumber10 = Number == 10 ? true : false; ;

        Console.WriteLine("Number == 10 is {0}", IsNumber10);

    }
}



class Program
{
    static void Main(string[] args)
    {
        //String Name = null;

        //int i = null;

        //int? i = null;

        // bool AreYouMajor = null;

        bool? AreYouMajor = null;

       if (AreYouMajor == true)
        {
            Console.WriteLine("User is Major");
        }
        else if (AreYouMajor == false)
        {
            Console.WriteLine("User is not Major");
        }
        else
        {
            Console.WriteLine("Did not answer the question");
        }

    }
}




int? TicketsOnSale = null;

int AvailableTickets;

if (TicketsOnSale == null)
{
    AvailableTickets = 0;
}
else
{
    AvailableTickets = (int)TicketsOnSale;
}

Console.WriteLine("Available Tickets = {0}", AvailableTickets);

*/

class Program
{
    static void Main(string[] args)
    {
        static void Main()
        {
            int? TicketsOnSale = null;

            int AvailableTickets = TicketsOnSale ?? 0;

            Console.WriteLine("Available Tickets = {0}", AvailableTickets);
        }
    }
}



