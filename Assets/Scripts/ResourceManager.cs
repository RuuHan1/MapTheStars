using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [Header("Starting Values")]
    [SerializeField] private int _startingWealth = 100;
    [SerializeField] private int _startingCredibility = 100;
    [SerializeField] private int _maxCredibility = 100;

    public int Wealth { get; private set; }
    public int Credibility { get; private set; }

    private void Start()
    {
        Wealth = _startingWealth;
        Credibility = _startingCredibility;
        GameEvents.RaiseResourcesChanged(Wealth, Credibility);
    }

    public bool CanAfford(int cost) => Wealth >= cost;

    public void ModifyWealth(int delta)
    {
        Wealth = Mathf.Max(0, Wealth + delta);
        GameEvents.RaiseResourcesChanged(Wealth, Credibility);

        if (Wealth <= 0)
        {
            GameEvents.RaiseGameOver("Out of Wealth");
        }
    }

    public void ModifyCredibility(int delta)
    {
        Credibility = Mathf.Clamp(Credibility + delta, 0, _maxCredibility);
        GameEvents.RaiseResourcesChanged(Wealth, Credibility);

        if (Credibility <= 0)
        {
            GameEvents.RaiseGameOver("Out of Credibility");
        }
    }
}