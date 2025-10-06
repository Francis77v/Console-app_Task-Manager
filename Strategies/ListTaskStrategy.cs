namespace ConsoleApp3.Strategies;
using ConsoleApp3.Services;
public class ListTaskStrategy : ITodoStrategy
{
    private readonly TodoService _todoService;
    public ListTaskStrategy(TodoService todoService)
    {
        this._todoService = todoService;
    }
    public string Execute()
    {
       var taskList = _todoService.GetallTask();

       var output = "";
       foreach (var task in taskList)
       {
           output += $"Task: {task.Description}, status: {task.Status}\n";
       }
       return output;
    }
}