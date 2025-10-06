// See https://aka.ms/new-console-template for more information
using ConsoleApp3.Services;
using ConsoleApp3.Strategies;
//for Dependencuy Injection
var todoService = new TodoService();

bool condition = true;
var strategies = new Dictionary<string, ITodoStrategy>
{
    { "1", new AddTaskStrategy(todoService) },
    { "2", new ListTaskStrategy(todoService) },
    { "3", new UpdateTaskStrategy(todoService) },
    { "4", new DeleteTaskStrategy(todoService)}
    //learn how to reuse an object, and update by linq
    
};

while (condition)
{
    Console.WriteLine($@"
1.Add Task
2.View all tasks
3.Mark a task as completed
4. Delete task
5.Exit program
");

    string choice = Console.ReadLine();

    if (strategies.TryGetValue(choice, out var value))
    {
        Console.WriteLine(value.Execute());
    }
    else
    {
        Console.WriteLine("Bye");
        break;
    }
    
        
}