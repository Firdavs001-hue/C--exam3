namespace task5;

public class Person
{
    private string Name;
    private string Address;

    public Person(string name, string address)
    {
        Name = name;
        Address = address;
    }

    public string GetName(string _name)
    {
        Name = _name;
        return Name;
    }
    public string GetAddress(string _address)
    {
        Address = _address;
        return Address;
    }

    

    
}
