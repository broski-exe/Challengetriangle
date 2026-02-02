using System.Text;

namespace Challengetriangle
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Enter two numbers, the number to be displayed and the width, respectively: ");
            int displaynumber = int.Parse(Console.ReadLine());
            int width = int.Parse(Console.ReadLine());

            string displayed = displaynumber.ToString();
            
            StringBuilder newstring = new StringBuilder();

            Console.WriteLine("Your reversed pyramid:\n ");


            for (int i = width; i <= width && i > 0; i--)
            {
                newstring.Append($"{displayed}");  
            }

            for(
                
                int i = width; i <= width && i > 0; i--)
            { 
                Console.WriteLine(newstring);
                newstring.Length--;
            }
           
        }
    }
}
