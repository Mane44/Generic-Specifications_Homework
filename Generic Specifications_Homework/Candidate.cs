using System;

namespace GenericSpecifications_Homework
{
    public class Candidate
    {
        public string Id { get; }
        public int YearsExperience { get; }
        public string[] Skills { get; }
        public decimal SalaryExpectation { get; }
        public string Location { get; }

        public Candidate(string id, int yearsExperience, string[] skills, decimal salaryExpectation, string location)
        {
            Id = id;
            YearsExperience = yearsExperience;
            Skills = skills;
            SalaryExpectation = salaryExpectation;
            Location = location;
        }
    }
}