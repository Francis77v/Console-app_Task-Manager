namespace ConsoleApp3.Entities;

public class Task
{
    private string _description;
    private string _status;

    public Task(string description, string status)
    {
        Description = description;
        Status = status;
    }

    public string Description
    {
        get => _description;
        set => _description = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Status
    {
        get => _status;
        set => _status = value ?? throw new ArgumentNullException(nameof(value));
    }
}