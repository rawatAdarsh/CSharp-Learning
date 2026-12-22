int[] numbers = new int[5];

Console.WriteLine("Enter the marks of student for 5 subjects:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write("Enter marks for subject" + (i + 1) + ": ");
    numbers[i] = int.Parse(Console.ReadLine());
}

int TotalMarks (int[] marks)
{
    int total = 0;
    for (int i = 0; i < marks.Length; i++)
    {
        total = total + marks[i];
    }
    return total;
}

int AverageMarks(int[] marks)
{
    int total = TotalMarks(marks);
    int average = total / marks.Length;
    return average;
}

int HighestMarks(int[] marks)
{
    int highest = marks[0];
    for (int i = 1; i < marks.Length; i++)
    {
        if (marks[i] > highest)
        {
            highest = marks[i];
        }
    }
    return highest;
}

int LowestMarks(int[] marks)
{
    int lowest = marks[0];
    for (int i = 1; i < marks.Length; i++)
    {
        if (marks[i] < lowest)
        {
            lowest = marks[i];
        }
    }
    return lowest;
}

int PassedSubjects(int[] marks)
{
    int passed = 0;
    for (int i =0; i < marks.Length; i++)
    {
        if (marks[i] >= 50)
        {
            passed++;
        }
    }
    return passed;
}

int FailedSubjects(int[] marks)
{
    int failed = 0;
    for (int i = 0;  i < marks.Length; i++)
    {
        if (marks[i] < 50)
        {
            failed++;
        }
    }
    return failed;
}

Console.WriteLine("Student Marks Summary:");
Console.WriteLine("Total Marks: " + TotalMarks(numbers));
Console.WriteLine("Average Marks: " + AverageMarks(numbers));
Console.WriteLine("Highest Mark: " + HighestMarks(numbers));
Console.WriteLine("Lowest Mark: " + LowestMarks(numbers));
Console.WriteLine("Passed Subjects: " + PassedSubjects(numbers));
Console.WriteLine("Failed Subjects: " + FailedSubjects(numbers));