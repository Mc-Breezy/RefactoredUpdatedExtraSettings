using GameEvent;
using Il2CppInterop.Runtime.Injection;
using Recovery;
using RefactoredUpdatedExtraSettings.Managers;
using RefactoredUpdatedExtraSettings.Modules.EnvironmentHazards.TentacleTrap;
using RefactoredUpdatedExtraSettings.Modules.ReactorEvents;

namespace RefactoredUpdatedExtraSettings.PluginInfo
{
    internal class IL2CppClassRegister
    {
        private static List<Type> s_gameScripts = new List<Type>()
        {
            typeof(ReactorEventScript),
            typeof(PUI_Oxygen),
            typeof(TentacleTrapEnemy),
            typeof(CustomGPUCurvy)
        };

        private static List<(Type type, RegisterTypeOptions options)> s_customGameScripts = new()
        {
            new (typeof(TentacleTrapDamage), new RegisterTypeOptions(){ Interfaces = new Type[] { typeof(IDamageable) } })
        };

        public static void Inject() 
        {
            s_gameScripts.ForEach(s => ClassInjector.RegisterTypeInIl2Cpp(s));
            s_customGameScripts.ForEach(c => ClassInjector.RegisterTypeInIl2Cpp(c.type, c.options));
        }
    }
}
