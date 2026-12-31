using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using ModLoader;
using SFS.IO;
using UITools;

namespace ActionGroupsMod
{
    [UsedImplicitly]
    public class Entrypoint : Mod, IUpdatable
    {
        public static Entrypoint Main { get; private set; }
        public override string ModNameID => "actiongroups";
        public override string DisplayName => "Action Groups";
        public override string Author => "Astro The Rabbit";
        public override string MinimumGameVersionNecessary => "1.6.00.24";
        public override string ModVersion => "1.6";
        public override string Description => "Adds KSP-like part action groups to SFS.";

        public override Dictionary<string, string> Dependencies => new Dictionary<string, string>
        {
            { "UITools", "1.1.5" },
            { "customsavedata", "1.5" },
        };
        
        public Dictionary<string, FilePath> UpdatableFiles => new Dictionary<string, FilePath>
        {
            {
                "https://github.com/AstroTheRabbit/Action-Groups-Mod-SFS/releases/latest/download/ActionGroupsMod.dll",
                new FolderPath(ModFolder).ExtendToFile("ActionGroupsMod.dll")
            }
        };

        public override void Early_Load()
        {
            new Harmony(ModNameID).PatchAll();
            Main = this;
        }

        public override void Load()
        {
            SavingHelpers.Init();
            Settings.Init();
            GUI.Init();
        }
    }
}
