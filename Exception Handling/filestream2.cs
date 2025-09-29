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
