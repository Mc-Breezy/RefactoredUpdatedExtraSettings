using RefactoredUpdatedExtraSettings.Patches;

namespace RefactoredUpdatedExtraSettings.Managers
{
    public static class ActionsManager
    {
        public static void SetupActions() 
        {
            SetupReactorActions();
            SetupLevelGenActions();
            SetupEnemyActions();
            SetupGeneratorActions();
        }

        private static void SetupReactorActions() 
        {
            ReactorEventsPatch.OnReactorBuildDone += ReactorEventsPatch.ReactorEventSetup;
        }

        private static void SetupLevelGenActions() { }

        private static void SetupEnemyActions() { }

        private static void SetupGeneratorActions() { }
    }
}
