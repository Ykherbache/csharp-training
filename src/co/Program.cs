Console.WriteLine("Hello, World!");
var employeeList = new List<int> { 1, 2, 2, 3, 4, 5 };
employeeList.Reverse();
// i want to log the list
var uniqueEmployees = new HashSet<int>(employeeList);
int duplicatesCount = employeeList.Count - uniqueEmployees.Count;
Console.WriteLine("Employees (unique): " + string.Join(", ", uniqueEmployees));
Console.WriteLine($"Number of duplicates removed: {duplicatesCount}");
class Person
{
    public required string Name { get; set; }
    private int age = 0;
    private void GetOlder()
    {
        this.age += 1;
    }
}
