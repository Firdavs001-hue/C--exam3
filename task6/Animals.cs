namespace task6;

public abstract class Animals
{
    private string Name;
    public Animals(string name)
    {
        Name = name;
    }

    public abstract void Greets();
}
