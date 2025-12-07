namespace Core
{
    public interface ICost
    {
        string Name { get; }
        int GetRequiredAmount();
        bool CanAfford(PlayerData playerData);
        void Spend(PlayerData playerData);
    }
}
