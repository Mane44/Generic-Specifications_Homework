using GenericSpecifications_Homework;
using System;

namespace GenericSpecifications_Homework
{
    public static class JobDemo
    {
        public static void Run()
        {
            var candidates = new Candidate[]
            {
                new Candidate("C-01", 6, new string[] { "C#", ".NET", "SQL" }, 4500m, "OnSite"),
                new Candidate("C-02", 1, new string[] { "Java" }, 6000m, "Remote"),
                new Candidate("C-03", 4, new string[] { "C#", "Azure" }, 5500m, "Remote"),
                new Candidate("C-04", 8, new string[] { "C#", ".NET", "Docker" }, 3800m, "OnSite"),
            };

            ISpecification<string> csharpOrDotnet = ISpecification.Create<string>(
                s => string.Equals(s, "C#", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(s, ".NET", StringComparison.OrdinalIgnoreCase));

            ISpecification<Candidate> experienceRange = new PropertyInRangeSpecification<Candidate, int>(c => c.YearsExperience, 3, 20);
            ISpecification<Candidate> salaryCap = new PropertyInRangeSpecification<Candidate, decimal>(c => c.SalaryExpectation, 0m, 5000m);
            ISpecification<Candidate> hasDotnetStack = new HasAnySpecification<Candidate, string>(csharpOrDotnet, c => c.Skills);
            ISpecification<Candidate> remoteFriendly = new PropertyContainsSpecification<Candidate>(c => c.Location, "Remote");

            ISpecification<Candidate> shortlist = ISpecification.AllOf(experienceRange, salaryCap, hasDotnetStack);
            ISpecification<Candidate> backupPool = hasDotnetStack.And(remoteFriendly).And(shortlist.Not());

            Console.WriteLine("-- Job candidate screening");

            Console.WriteLine("Shortlist:");
            foreach (var c in candidates.Where(shortlist))
            {
                Console.WriteLine($"- {c.Id}: {c.YearsExperience}y, skills=[{string.Join(", ", c.Skills)}], ask={c.SalaryExpectation}");
            }

            Console.WriteLine("Backup pool:");
            foreach (var c in candidates.Where(backupPool))
            {
                Console.WriteLine($"- {c.Id}: {c.Location}, skills=[{string.Join(", ", c.Skills)}]");
            }
        }
    }
}