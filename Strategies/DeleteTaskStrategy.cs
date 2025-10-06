namespace ConsoleApp3.Strategies;
using ConsoleApp3.Services;

public class DeleteTaskStrategy : ITodoStrategy
{
    private readonly TodoService _todoService;
    public DeleteTaskStrategy(TodoService todoService)
    {
        this._todoService = todoService;
    }
    public string Execute()
    {
        Console.Write("Type in which task to delete: ");
        string deleteTask = Console.ReadLine();
        var deletedTask = _todoService.DeleteTask(deleteTask);
        return deletedTask;
    }
}