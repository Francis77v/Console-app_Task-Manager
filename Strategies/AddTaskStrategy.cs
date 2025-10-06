namespace ConsoleApp3.Strategies;
using ConsoleApp3.Services;
public class AddTaskStrategy : ITodoStrategy
{
    private readonly TodoService _todoService;
    public AddTaskStrategy(TodoService todoService)
    {
        this._todoService = todoService;
    }

    public string Execute()
    {
        Console.Write("Input task: ");
        string description = Console.ReadLine();
        string status = "in progress";
        
        return _todoService.AddTask(description, status);
    }
}