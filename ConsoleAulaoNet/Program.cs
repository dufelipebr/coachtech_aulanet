// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//void Hello(string s) => Console.WriteLine($"Hello, World {s}!");


//string name = Console.ReadLine();
//Hello(name);

//string[] names = { "Alice", "Bob", "Charlie", "Clesio", "Mineirim" };
////for (int i = 0; i < names.Length; i++)
////    Console.Write($"Helo World! FOR! {names[i]}");

//while (names.Length > 0)
//{
//    Console.WriteLine($"Helo World! WHILE! {names[0]}");
//    names = names[1..]; // Remove the first element
//}


// tuplas 
// switch 
int[] OrdenaArray(int[] numbers)
{
    if (numbers.Length <= 1) return numbers; // Array is already sorted or empty
    int swaps = 0;
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        for (int j = 0; j < numbers.Length - i - 1; j++)
        {
            if (numbers[j] > numbers[j + 1])
            {
                // Swap
                int temp = numbers[j];
                numbers[j] = numbers[j + 1];
                numbers[j + 1] = temp;
                swaps++;
            }
        }
    }
    return numbers;
}


int[] numbers = { 49, 1, 2, 99, 3, 77, 43, 23, 5, 10 };
Console.WriteLine("Array before sorting: " + string.Join(", ", numbers));
Console.WriteLine("Array after sorting: " + string.Join(", ", OrdenaArray(numbers)));























