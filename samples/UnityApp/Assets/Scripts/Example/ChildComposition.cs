using Pure.DI;
using UnityEngine;

public partial class ChildComposition
{
    void Setup() => DI.Setup()
        .DependsOn(nameof(RootComposition), SetupContextKind.Argument, "parent")
        .Root<Child>("child");
}

public class Child
{
    private IClockService _clockService;

    public Child(IClockService clockService)
    {
        _clockService = clockService;
    }

    public void Initialize()
    {
         Debug.Log("Child: " + _clockService.GetHashCode());
    }
}