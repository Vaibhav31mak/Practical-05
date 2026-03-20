int[] numbers = { 10, 20, 30, 40, 50 };

// Iterating to index 5 would create Index out od bound exception as the max index here in array is 4 because size of array is only 5.
for (int i = 0; i <= 5; i++)
{
    try
    {
        Console.WriteLine($"Index {i}: {numbers[i]}");
    }
    catch (IndexOutOfRangeException ex)
    {
        Console.WriteLine($"Exception: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("This is finally block");
    }
}