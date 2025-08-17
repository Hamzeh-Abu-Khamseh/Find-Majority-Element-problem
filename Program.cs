using System;

public class Program
{
    public static int MajorityElement(int[] nums)
    {
        Dictionary<int, int> countMap = new Dictionary<int, int>();
        int majorityCount = nums.Length / 2;
        foreach(int num in nums)
        {
            if(!countMap.ContainsKey(num))
            {
                countMap[num] = 0;
            }
            countMap[num]++;
            if(countMap[num] > majorityCount)
            {
                return num;
            }
        }
        return -1;
    }
    public static void Main()
    {
        int[] nums = { 3, 2, 3,1,4,6,7,3,3,3 };
        int result = MajorityElement(nums);

        Console.WriteLine($"The majority element is: {result}");
        Console.ReadKey();
    }
}