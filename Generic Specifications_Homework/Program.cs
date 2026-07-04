using System;
using GenericSpecifications_Homework;

namespace GenericSpecifications_Homework
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SpecificationDemo.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unhandled error: {ex.Message}");
            }
        }
    }
}