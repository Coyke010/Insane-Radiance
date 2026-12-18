using System.Diagnostics;
using System.Reflection;
using JetBrains.Annotations;
using Modding;
using UnityEngine;

namespace AnyRadiance {
    [UsedImplicitly]
    public class AnyRadiance : Mod, ITogglableMod {
        public static AnyRadiance instance;

        public AnyRadiance() : base("Insane Radiance") { }

        public override void Initialize() {
            instance = this;

            Log("Initalizing.");
            ModHooks.AfterSavegameLoadHook += AfterSaveGameLoad;
            ModHooks.NewGameHook += AddComponent;
            ModHooks.LanguageGetHook += LangGet;
        }


        public override string GetVersion(){
            return FileVersionInfo.GetVersionInfo(Assembly.GetAssembly(typeof(AnyRadiance)).Location).FileVersion;
        }

        private static string LangGet(string key, string sheettitle, string orig) {
            if (key != null) {
                switch (key) {
                    case "ABSOLUTE_RADIANCE_SUPER": return "Insane";
                    case "GG_S_RADIANCE": return "Insane";
                    case "GODSEEKER_RADIANCE_STATUE": return "Insane.";
                    default: return Language.Language.GetInternal(key, sheettitle);
                }
            }
            return orig;
        }

        private static void AfterSaveGameLoad(SaveGameData data) {
            AddComponent();
        }

        private static void AddComponent() {
            GameManager.instance.gameObject.AddComponent<AbsFinder>();
        }

        public void Unload() {
            ModHooks.AfterSavegameLoadHook -= AfterSaveGameLoad;
            ModHooks.NewGameHook -= AddComponent;
            ModHooks.LanguageGetHook -= LangGet;
            GameManager instance = GameManager.instance;
            AbsFinder absFinder = ((instance != null) ? instance.gameObject.GetComponent<AbsFinder>() : null);
            if (!(absFinder == null))
            {
                Object.Destroy(absFinder);
            }
        }
    }
}