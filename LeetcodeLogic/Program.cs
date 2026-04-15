using System;
using System.Collections.Generic;


namespace LeetcodeLogic
{

    public class TwoSum(int[] nums)
    {  

        
        
        public int[] Solve(int target)
        {
            Dictionary<int, int> Seen  = new Dictionary<int,int>();
            // Console.WriteLine(nums);
            int[] Answer;


            for (int i = 0; i < nums.Length; i++){
                Console.WriteLine($"Index: {i}. Value: {nums[i]}");

                Console.WriteLine($"Objective: {target - nums[i]}");
                int Complement = target - nums[i];

                

                if(Seen.ContainsKey(Complement)){
                    int ComplementIndex = Seen[Complement];
                    Answer =  new int[] {ComplementIndex, i};

                    Console.WriteLine($"The Calculated Answer Is : {nums[Answer[0]] } {nums[Answer[1]]}" );

                    return Answer;

                

                }
                Seen.Add(nums[i],i);


            };
            return Array.Empty<int>();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int[] myNumbers =  {2,3,4,5,6,10};
            int Objective  = 16;

            TwoSum reto = new TwoSum(myNumbers);
            int[] Result = reto.Solve(Objective);

            Console.WriteLine("Proceso Finalizado.");
        }
    }
}