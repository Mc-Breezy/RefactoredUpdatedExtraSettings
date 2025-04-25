using Player;
using RefactoredUpdatedExtraSettings.Managers;

namespace RefactoredUpdatedExtraSettings.Extensions
{
    public static class PlayerExtensions
    {
        public static void UpdateOxygen(this PlayerAgent player)
        {
            if (!OxygenManager.Instance.IsActive)
                return;

            OxygenManager.Instance.Update();
        }

        public static void DecreaseOxygen(this PlayerAgent player, float amount) 
        {
            if (!OxygenManager.Instance.IsActive)
                return;

            OxygenManager.Instance.DrainOxygen(amount);
        }

        public static void OnLocalRevive(this PlayerAgent player)
        {
            if (!OxygenManager.Instance.IsActive)
                return;

            OxygenManager.Instance.OnLocalRevive();
        }

        public static bool CanRevivePlayer(this PlayerAgent player) 
        {
            if (!player.IsLocallyOwned)
                return false;

            return OxygenManager.Instance.CurrentRelOxygen > OxygenManager.Instance.OxygenNeededForRevive;
        }
    }
}
