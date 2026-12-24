using backend.Interfaces;

namespace backend.Dependencies;

public class MyDependency : IMyDependency
{
    public void ProfileMessage(string message)
    {
        Console.WriteLine(message);
    }
}
