namespace ConsoleApp3.Strategies;
using ConsoleApp3.Services;
public class UpdateTaskStrategy : ITodoStrategy
{
    private readonly TodoService _todoService;
    public UpdateTaskStrategy(TodoService todoService)
    {
        this._todoService = todoService;
    }
    public string Execute()
    {
        Console.Write("Which task?: ");
        string task = Console.ReadLine();
        Console.Write("Done? ");
        string status = "done";
        var updateTask= _todoService.UpdateTask(task, status);
        return updateTask;
    }
}