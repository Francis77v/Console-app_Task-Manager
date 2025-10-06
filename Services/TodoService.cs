namespace ConsoleApp3.Services;
using ConsoleApp3.Entities;
public class TodoService
{
    public List<Task> taskList = new List<Task>();
    public string AddTask(string description, string status)
    {
        var task = new Task(description, status);
        this.taskList.Add(task);
        return "Add seccess";
    }

    public List<Task> GetallTask()
    {
        return taskList;
    }

    public string UpdateTask(string task, string status)
    {
        // will linq
        var searchTask = taskList.FirstOrDefault(t => t.Description == task);
        searchTask.Status = status;
        return $"Successfully updated task.";
    }

    public string DeleteTask(string task)
    {
        var searchTask = taskList.FirstOrDefault(t => t.Description == task);
        taskList.Remove(searchTask);
        return "Succesfully deleted";
    }
}