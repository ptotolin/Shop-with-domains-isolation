namespace Core
{
    public interface IReward
    {
        public string Name { get; }
        bool CanApply(PlayerData playerData);
        void Apply(PlayerData playerData);
    }
}