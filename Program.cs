class Program
{
    static void Main()
    {
        int[] nums = [1, 2, 3, 4, 5];

        foreach (ref int n in nums.AsSpan())
        {
            n *= 8;
        }
    }
}