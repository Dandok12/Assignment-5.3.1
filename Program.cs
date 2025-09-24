//assisgnment 5.3.1

//try brute force first, then optimize.

//if current spot isn't 0 then return false 
// check left and right 
//if index is 0 = left considered empty 
//if right index is flowerbed.length - 1 which is the end of array then right arr is empty 
//otherwise right must be 0

//return true only if both indx are safe to go 

public class Assingment5_3_1
{
    public bool Flowerbed(int[] flowerbed, int i)
    {
        if (i <= 0) return true;
        return Plant(flowerbed, 0, i); 
    }
    private bool Plant(int[] flowerbed, int j, int remaining)
    {
        if (remaining == 0) return true;
        if (j >= flowerbed.Length) return false;

        if (Plantpossible(flowerbed, j))
        {
            flowerbed[j] = 1;
            if (Plant(flowerbed, j + 2, remaining - 1)) return true;
            flowerbed[j] = 0;

            
        }
        return Plant(flowerbed, j + 1, remaining);


    }
    private bool Plantpossible(int[] flowerbed, int j)
    {
        if (flowerbed[j] != 0) return false;

        bool left = (j == 0) || (flowerbed[j - 1] == 0);

        bool right = (j == flowerbed.Length - 1) || (flowerbed[j + 1] == 0);

        return left && right;
    }

}


class Assignment5_3_1DTST
{
    static void Main()
    {
        Console.WriteLine("Enter the flowerbed (0 & 1 with the spaces in between): ");
        string[] input = Console.ReadLine().Split(' ');
        int[] flowerbed = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            flowerbed[i] = int.Parse(input[i]);
        }
        Console.WriteLine("Enter the number of flowers to plant: ");
        int n = int.Parse(Console.ReadLine());

        Assingment5_3_1 solver = new Assingment5_3_1();
        bool result = solver.Flowerbed(flowerbed, n);

        Console.WriteLine("is this possible? " + result);


    }
}