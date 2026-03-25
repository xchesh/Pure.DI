using Pure.DI;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class RootComposition : MonoBehaviour
{
    void Setup() => DI.Setup()
        .DependsOn(nameof(ClocksComposition), SetupContextKind.Members)
        .Root<Root>("root");

    void Start()
    {
        root.Initialize();

        // Игровые сцены можно загружать Additive и там будут находиться всяческие настройки
        // Часто игровая сцена это "режим" игры, в котором есть свои настройки и свои сервисы\модули
        //  которые живут только пока сцена(режим) активны.
        // Все сервисы в рамках жизни игры обычно являются "singleton" и должны "шариться" между
        //  всеми "режимами". В более привычных DI это называется либо Scope, либо Context.
 
        // var child = Object.FindAnyObjectByType<ChildComposition>();
        // child.child.BuildUp(this); ???

        var child = new ChildComposition(this);

        child.child.Initialize();
    }
}

public class Root
{
    private IClockService _clockService;

    public Root(IClockService clockService)
    {
        _clockService = clockService;
    }

    public async void Initialize()
    {
        await SceneManager.LoadSceneAsync("2. Child Scene", LoadSceneMode.Additive);

        Debug.Log("Root: " + _clockService.GetHashCode());
    }
}