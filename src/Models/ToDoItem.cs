namespace mywebapi.Models;

public class ToDoItem
{
    public string Title { get; set; }

    public bool Complete { get; set; } = false;

    public uint Priority { get; set; } = 0;

    public DateTime Due { get; set; } = DateTime.Now;

    public DateOnly DueDate => new(Due.Year, Due.Month, Due.Day);

    public ToDoItem(string title)
    {
        Title = title;
    }
}