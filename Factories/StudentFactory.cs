using SIMS_Project.Models;

namespace SIMS_Project.Patterns
{
    public static class StudentFactory
    {
        public static Student? CreateFromCsv(string csvLine)
        {
            if (string.IsNullOrWhiteSpace(csvLine)) return null;

            var data = csvLine.Split(',');

           
            if (data.Length < 3) return null;

            return new Student
            {
                FullName = data[0].Trim(),
                Email = data[1].Trim(),
                StudentCode = data[2].Trim()   
            };
        }
    }
}
