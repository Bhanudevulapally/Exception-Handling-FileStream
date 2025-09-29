/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Exception_Handling
{
 internal class Program
 {
     static void Main(string[] args)

      * without using try/catch keywords
     {
         int a = 10;
         int b = 0;
         int x = a / b;
         Console.WriteLine(x);//System.DivideByZeroException: 'Attempted to divide by zero.'
     }

     {
     // using keywords try/catch
         try
         {
             int a = 10;
             int b = 0;
             int x = a / b;
         }
         catch (Exception abc){ Console.WriteLine(abc); }//System.DivideByZeroException: Attempted to divide by zero.
     }

     // using keywords try/catch & Final

     {
         try
         {
             int a = 10;
             int b = 0;
             int x = a / b;
         }
         catch (Exception abc) { Console.WriteLine(abc); }
         finally { Console.WriteLine("Final Keyword used"); }
     }
     //OUTPUT:
     //System.DivideByZeroException: Attempted to divide by zero.
     //   at Exception_Handling.Program.Main(String[] args) in C:\Users\bhanu\source\repos\Exception Handling\Exception Handling\Program.cs:line 36
     //Final Keyword used

{
    try
            {
                int a = 10;
                int b = 0;
                int x = a / b;
            }
            catch (NullReferenceException abc) { Console.WriteLine(abc); }//System.DivideByZeroException: 'Attempted to divide by zero.'
            finally { Console.WriteLine("final block excuted"); }
            Console.WriteLine("rest of the code");
        }

    }
}


//USER DEFIND EXPECTIONHANDLING
using System;
public class InvalidAgeException:Exception
{
    public InvalidAgeException(string message):base(message)
    {

    }
}
public class TestUserDefinedException
{
    static void validate(int age)
    {
        if (age < 18)
        {
            throw new InvalidAgeException("sorry,age must be greater then 18");

        }
    }
    public static void Main()
    {
        try
        {
            validate(15);

        }
        catch (InvalidAgeException abc) { Console.WriteLine(abc); }
        Console.WriteLine("rest of the code");
    }
}
//InvalidAgeException: sorry,age must be greater then 18
//   at TestUserDefinedException.validate(Int32 age) in C:\Users\bhanu\source\repos\Exception Handling\Exception Handling\Program.cs:line 79
//   at TestUserDefinedException.Main() in C:\Users\bhanu\source\repos\Exception Handling\Exception Handling\Program.cs:line 87
//rest of the code
//if validate is more than 18 it doesnot show any exception
     



//WITHOUT USING CHECKED KEYWORD
using System;
public class program
{
    static void Main(string[] args)
    {
        int val=int.MaxValue;
        Console.WriteLine(val);//2147483647
        Console.WriteLine(val + 2);//-2147483647
    }
}

using System;
public class program
{
    static void Main(string[] args)
    {
        checked

        {
            int val = int.MaxValue;
            Console.WriteLine(val);//2147483647
            Console.WriteLine(val - 2);//2147483645
            Console.WriteLine(val +2);//System.OverflowException: 'Arithmetic operation resulted in an overflow.'
        }
    }
}

UNCHECKED KEYWORDS
using System;
public class program
{
    static void Main(string[] args)
    {
        unchecked

        {
            int val = int.MaxValue;
            Console.WriteLine(val);//2147483647
            Console.WriteLine(val - 2);//2147483645
            Console.WriteLine(val +2);//System.OverflowException: 'Arithmetic operation resulted in an overflow.'
        }
    }
}

using System;
public class Program
{
    static void Main(string[] args)
    {
        try
        {
            int[] arr = new int[5];
            arr[10] = 25;

        }
        catch (SystemException abc)
        {
            Console.WriteLine(abc);
        }
    }
}
//OUTPUT:System.IndexOutOfRangeException: Index was outside the bounds of the array.
//at Program.Main(String[] args) in C: \Users\bhanu\source\repos\Exception Handling\Exception Handling\Program.cs:line 158

using System;


    class Program:Exception
    {
        static void Main(string[] args)
        {
            int Number1, Number2, Result;
            try
            {
                Console.WriteLine("Enter First Number");
                Number1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Second Number");
                Number2 = int.Parse(Console.ReadLine());
                Result = Number1 / Number2;
                Console.WriteLine($"Result: {Result}");
            }
            catch (DivideByZeroException DBZE)
            {
                Console.WriteLine("Second Number Should Not Be Zero");
            }
            catch (FormatException FE)
            {
                Console.WriteLine("Enter Only Integer Numbers");
            }
            Console.ReadKey();
        }
    }
//OUTPUT:
//Enter First Number
//15
//Enter Second Number
//0
//Second Number Should Not Be Zero


//WHILE  ENTERING THE STRING VALUES WE GET
//Enter First Number
//15
//Enter Second Number
//LK
//Enter Only Integer Numbers



using System;

class Program
{
    static void Main()
    {
        try
        {
            Method1();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Caught in Main:");
            Console.WriteLine(ex.StackTrace);
        }
    }

    static void Method1()
    {
        try
        {
            Method2();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Logging in Method1...");
            throw;   // preserves original stack trace
        }
    }

    static void Method2()
    {
        int x = 0;
        int y = 10 / x;  // Exception occurs here
    }
}


using System;

class Program
{
    static void Main()
    {
        try
        {
            Method1();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Caught in Main:");
            Console.WriteLine(ex.StackTrace);
        }
    }

    static void Method1()
    {
        try
        {
            Method2();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Logging in Method1...");
            throw ex;   // resets stack trace
        }
    }

    static void Method2()
    {
        int x = 0;
        int y = 10 / x;  // Exception occurs here
    }
}


using System;
namespace ExceptionHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            int Number1, Number2, Result;
            try
            {
                Console.WriteLine("Enter First Number");
                Number1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Second Number");
                Number2 = int.Parse(Console.ReadLine());
                Result = Number1 / Number2;
                Console.WriteLine($"Result: {Result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Generic Catch Block...");
            }
            Console.ReadKey();
        }
    }
}
//OUTPUT:
//Enter First Number
//15
//Enter Second Number
//0
//Generic Catch Block...


FILE STREAM 

using System;
using System.IO;
public class FileStreamEx
{
    public static void Main(string[] args)
    {
        FileStream single=new FileStream("C:\\Users\\bhanu\\OneDrive\\Desktop\\empty.txt", FileMode.OpenOrCreate);
        single.WriteByte(65);
        single.Close();
    }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Xml.Linq;
public class FileStreamEx
{
    public static void Main(string[] args)
    {
        FileStream multi = new FileStream("C:\\Users\\bhanu\\OneDrive\\Desktop\\empty2.txt", FileMode.OpenOrCreate);
        for (int i = 65; i < 100; i++)
        {
            multi.WriteByte((byte)i);
        }
        multi.Close();
    }
}
//    output:
//C:\Users\bhanu\source\repos\Exception Handling\Exception Handling\bin\Debug\Exception Handling.exe(process 27880) exited with code 0 (0x0).
//  
ABCDEFGHIJKLMNOPQRSTUVWXYZ[\]^_`abc


using System;
using System.IO;
using System.Runtime.InteropServices;
public class FileStreamEx1
{
    public static void Main(string[] args)
    {
        FileStream file=new FileStream("C:\\Users\\bhanu\\OneDrive\\Desktop\\empty2.txt", FileMode.OpenOrCreate);
        int i = 0;
        while((i=file.ReadByte()) != -1)
        {
            Console.Write((char)i);
        }
        
        file.Close();

    }
}

//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Exception_Handling
//{
//    internal class filestream2
//    {
//        public static void Main(string[] args)
//        {
//            FileStream file = new FileStream("C:\\Users\\bhanu\\OneDrive\\Desktop\\New Text Document.txt", FileMode.OpenOrCreate);
//            int i = 0;
//            while ((i = file.ReadByte()) != -1)
//            {
//                Console.Write((char)i);
//            }

//            file.Close();

//        }
//    }
//}
using System;
using System.IO;
class Write
{
    public static void Main(string[] args)
    {
        FileStream file = new FileStream("D:\\desktopfiles\\write.txt", FileMode.OpenOrCreate);
        StreamWriter writer = new StreamWriter(file);
        writer.WriteLine("hello bhanu");
        writer.Close();
        file.Close();
        Console.WriteLine("file created successfully");
    }
}

using System;
using System.IO;
public class Read
{
    public static void Main(string[] args)
    {
        FileStream file = new FileStream("D:\\desktopfiles\\write.txt", FileMode.OpenOrCreate);
        StreamReader sr = new StreamReader(file);
        string line = "";
        while ((line = sr.ReadLine()) != null)
        {
            Console.WriteLine(line);
        }
    }
}

using System;
using System.IO;
public class Textlines
{
    public static void Main()
    {
       using(TextReader tr=File.OpenText("D:\\desktopfiles\\write.txt"))
        {
            Console.WriteLine(tr.ReadToEnd());
        }
    }
}

using System;
using System.IO;
public class Program
{
    public static void Main()
    {
        using (TextReader abc = File.OpenText("D:\\desktopfiles\\write.txt"))
        {
            Console.WriteLine(abc.ReadToEnd());
        }

    }
}



using System;
using System.IO;
public class ReadonlyLine
{
    public static void Main(string[] args)
    {
        using (TextReader bcd = File.OpenText("D:\\desktopfiles\\write.txt"))
        {
            Console.WriteLine(bcd.ReadLine());
        }
    }
}
*/
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class BinaryWriterEx
{
    public static void Main(string[] args)
    {
        string fileName = "D:\\desktopfiles\\write.txt";
        using (BinaryWriter writer = new BinaryWriter(File.Open(fileName, FileMode.Create)))
        {
            writer.Write(2.5);
            writer.Write(100);
            writer.Write("hello! welcome World");
            writer.Write("bhanu Prasad");
        }
        Console.WriteLine("data written successfully");
        
    }
}
