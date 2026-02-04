namespace SoLanXuatHienKyTu
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string str = "Ngo Xuan Truong";
            Console.WriteLine("Chuoi ban dau: " + str);

            Console.Write("\nNhap ky tu can dem: ");
            char character = Console.ReadKey().KeyChar;
            Console.WriteLine();

            int result = Count(str, character);

            Console.WriteLine($"\nKy tu '{character}' xuat hien {result} lan trong chuoi.");

            Console.ReadKey();
        }

        static int Count(string str, char character)
        {
            
            int count = 0;

            for (int i = 0; i < str.Length; i++)
            {
                if (char.ToLower(str[i]) == char.ToLower(character))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
