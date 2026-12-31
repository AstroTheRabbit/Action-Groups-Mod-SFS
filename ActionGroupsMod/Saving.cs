using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CustomSaveData;
using SFS.Builds;
using SFS.Input;
using SFS.Parts;
using SFS.World;
using UnityEngine;
using static CustomSaveData.Entrypoint;

namespace ActionGroupsMod
{
    [SuppressMessage("ReSharper", "FieldCanBeMadeReadOnly.Global")]
    public class ActionGroupSave
    {
        public string name;
        public KeybindingsPC.Key key;
        public bool holdToActivate;
        public List<int> partIndices;

        public ActionGroupSave() {}

        public ActionGroupSave(ActionGroup ag, List<Part> parts)
        {
            name = ag.name;
            key = ag.key;
            holdToActivate = ag.holdToActivate;
            partIndices = ag.parts.Select(p => parts.IndexOf(p)).Where(idx => idx != -1).ToList();
        }
    }

    public static class SavingHelpers
    {
        private const string DataId = "actionGroups";

        private static List<ActionGroupSave> CreateSaves(List<ActionGroup> actionGroups, List<Part> parts)
        {
            return actionGroups.Select(ag => new ActionGroupSave(ag, parts)).ToList();
        }

        private static List<ActionGroup> LoadSaves(List<ActionGroupSave> saves, List<Part> parts)
        {
            return saves.Select(save => new ActionGroup(save, parts)).ToList();
        }

        public static void Init()
        {
            BlueprintHelper.OnSave += Blueprint_OnSave;
            BlueprintHelper.OnLoad += Blueprint_OnLoad;
            BlueprintHelper.OnLaunch += Blueprint_OnLaunch;
            RocketSaveHelper.OnSave += RocketSave_OnSave;
            RocketSaveHelper.OnLoad += RocketSave_OnLoad;
        }

        private static void Blueprint_OnSave(CustomBlueprint blueprint)
        {
            List<ActionGroupSave> saves = CreateSaves(ActionGroupManager.buildActionGroups, BuildState.main.buildGrid.activeGrid.partsHolder.parts);
            blueprint.AddCustomData(DataId, saves);
        }

        private static void Blueprint_OnLoad(CustomBlueprint blueprint)
        {
            if (blueprint.GetCustomData(DataId, out List<ActionGroupSave> saves))
            {
                ActionGroupManager.buildActionGroups = LoadSaves(saves, BuildState.main.buildGrid.activeGrid.partsHolder.parts);
            }
            else
            {
                Debug.LogWarning("Missing action group data when loading blueprint.");
                ActionGroupManager.buildActionGroups = new List<ActionGroup>();
            }
            GUI.UpdateUI(null);
        }

        private static void Blueprint_OnLaunch(CustomBlueprint blueprint, Rocket[] rockets, Part[] parts)
        {
            if (!blueprint.GetCustomData(DataId, out List<ActionGroupSave> saves))
            {
                Debug.LogWarning("Missing action group data when launching rocket.");
            }

            foreach (ActionGroupSave save in saves)
            {
                Dictionary<Rocket, ActionGroup> groups = new Dictionary<Rocket, ActionGroup>();
                foreach (int idx in save.partIndices)
                {
                    if (!parts.IsValidIndex(idx))
                        continue;

                    Part part = parts[idx];

                    if (groups.TryGetValue(part.Rocket, out ActionGroup group))
                    {
                        group.AddPart(part, out _);
                    }
                    else
                    {
                        group = new ActionGroup
                        {
                            name = save.name,
                            key = save.key,
                            holdToActivate = save.holdToActivate,
                            parts = new List<Part> { part },
                        };
                        part.Rocket.GetOrAddComponent<ActionGroupModule>().actionGroups.Add(group);
                        groups.Add(part.Rocket, group);
                    }
                }
            }
            GUI.UpdateUI(null);
        }

        private static void RocketSave_OnSave(CustomRocketSave rocketSave, Rocket rocket)
        {
            ActionGroupModule module = rocket.GetOrAddComponent<ActionGroupModule>();
            List<ActionGroupSave> saves = CreateSaves(module.actionGroups, rocket.partHolder.parts);
            rocketSave.AddCustomData(DataId, saves);
        }

        private static void RocketSave_OnLoad(CustomRocketSave rocketSave, Rocket rocket)
        {
            if (rocketSave.GetCustomData(DataId, out List<ActionGroupSave> saves))
            {
                rocket.GetOrAddComponent<ActionGroupModule>().actionGroups = LoadSaves(saves, rocket.partHolder.parts);
            }
            else
            {
                Debug.LogWarning("Missing action group data when loading blueprint.");
            }
            GUI.UpdateUI(null);
        }
    }
}