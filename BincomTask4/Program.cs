using System.Linq;
namespace BincomTask4
{
    public class Program
    {
        static void Main(string[] args)
        {
           int[] number= {  2,  4, 6,8 };
            int total=number.Sum();
            Console.WriteLine(total);

            foreach (var num in number)
            {
                Console.WriteLine(num);
            }
        }
    }
}
