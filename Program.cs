using System.Text.Json;

class Program
{
    static void Main()
    {
        string json = File.ReadAllText("Config.json");
        var students = JsonSerializer.Deserialize<JsonElement[]>(json);

        var schools = students.GroupBy(student => student.GetProperty("School Number").GetInt32());

        Console.WriteLine("Лучшие ученики по школам (по сумме оценок):");

        foreach (var school in schools)
        {
            var bestStudentInSchool = school.First();
            int maxSumInSchool = 0;

            foreach (var student in school)
            {
                int math = student.GetProperty("Math").GetInt32();
                int physicalEducation = student.GetProperty("Physical Education").GetInt32();
                int sumOfGrades = math + physicalEducation;

                if (sumOfGrades > maxSumInSchool)
                {
                    maxSumInSchool = sumOfGrades;
                    bestStudentInSchool = student;
                }
            }

            string name = bestStudentInSchool.GetProperty("Name").GetString();
            string surname = bestStudentInSchool.GetProperty("Surname").GetString();
            int schoolNumber = bestStudentInSchool.GetProperty("School Number").GetInt32();

            Console.WriteLine($"\nШкола №{schoolNumber}");
            Console.WriteLine($"Лучший ученик: {name} {surname}");
            Console.WriteLine($"Сумма оценок: {maxSumInSchool}");
        }
    }
}