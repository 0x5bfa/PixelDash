using System.IO;
using System.Linq;
using SmartAddresser.Editor.Core.Models.LayoutRules;
using SmartAddresser.Editor.Core.Models.LayoutRules.AddressRules;
using SmartAddresser.Editor.Core.Models.Services;
using SmartAddresser.Editor.Core.Models.Shared;
using SmartAddresser.Editor.Core.Models.Shared.AssetGroups;
using SmartAddresser.Editor.Core.Models.Shared.AssetGroups.AssetFilterImpl;
using SmartAddresser.Editor.Core.Tools.Shared;
using SmartAddresser.Editor.Foundation.AddressableAdapter;
using SmartAddresser.Editor.Foundation.AssetDatabaseAdapter;
using TypedAddressables.Editor;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace PixelDash.Editor
{
    /// <summary>
    /// The SmartAddresser layout rules that register the content in Addressables. SmartAddresser applies
    /// them whenever assets are imported; TypedAddressables checks that the addresses match the keys
    /// (<see cref="StageKey"/>, <see cref="ArtSetKey"/>).
    /// </summary>
    public static class AddressableLayout
    {
        public const string LayoutRulePath = ProjectSetup.Root + "/Addressables/LayoutRuleData.asset";

        /// <summary>Creates the rules, applies them, and validates the asset keys against the result.</summary>
        [MenuItem("Tools/PixelDash/Set Up Addressable Layout")]
        public static void SetUp()
        {
            CreateRules();
            ApplyRules();
            AssetPathValidationMenu.ValidateAndLog();
        }

        /// <summary>Creates (or overwrites) the layout rules and makes them SmartAddresser's primary data.</summary>
        public static void CreateRules()
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            var art = FindOrCreateGroup(settings, "Art");
            var stages = FindOrCreateGroup(settings, "Stages");

            var data = AssetDatabase.LoadAssetAtPath<LayoutRuleData>(LayoutRulePath);
            if (data == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LayoutRulePath));
                data = ScriptableObject.CreateInstance<LayoutRuleData>();
                AssetDatabase.CreateAsset(data, LayoutRulePath);
            }

            var layoutRule = new LayoutRule();
            layoutRule.SyncAddressRulesWithAddressableAssetGroups(settings.groups.Where(group => group != null).ToList());

            // artset_main.asset -> art/main, as ArtSetKey's Address = "art/{Name}".
            Configure(layoutRule, art, @"^Assets/PixelDash/Data/artset_[^/]+\.asset$", "^artset_(.+)$", "art/$1");

            // stage_01.txt -> stages/01, as StageKey's Address = "stages/{Number}" with {Number:00}.
            Configure(layoutRule, stages, @"^Assets/PixelDash/Stages/stage_\d+\.txt$", "^stage_(.+)$", "stages/$1");

            data.LayoutRule = layoutRule;
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();

            SmartAddresserProjectSettings.instance.PrimaryData = data;
        }

        /// <summary>Applies the primary layout rules to every asset, as SmartAddresser's CLI does.</summary>
        public static void ApplyRules()
        {
            var data = SmartAddresserProjectSettings.instance.PrimaryData;
            if (data == null)
            {
                Debug.LogError("[PixelDash] SmartAddresser has no primary layout rule data. Run Tools > PixelDash > Run Project Setup.");
                return;
            }

            var layoutRules = data.LayoutRules.ToArray();
            var service = new ApplyLayoutRuleService(
                layoutRules,
                new VersionExpressionParserRepository().Load(),
                new AddressableAssetSettingsAdapter(AddressableAssetSettingsDefaultObject.Settings),
                new AssetDatabaseAdapter());
            service.ApplyAll(true);
            AssetDatabase.SaveAssets();
        }

        private static AddressableAssetGroup FindOrCreateGroup(AddressableAssetSettings settings, string name)
        {
            return settings.FindGroup(name)
                   ?? settings.CreateGroup(name, false, false, true, settings.DefaultGroup.Schemas);
        }

        private static void Configure(LayoutRule layoutRule, AddressableAssetGroup group, string assetPathRegex,
            string fileNamePattern, string addressReplacement)
        {
            var rule = layoutRule.AddressRules.Single(addressRule => addressRule.AddressableGroup == group);
            rule.Control.Value = true;

            var filter = new RegexBasedAssetFilter();
            filter.AssetPathRegex.Value = assetPathRegex;

            var assetGroup = new AssetGroup();
            assetGroup.Name.Value = group.Name;
            assetGroup.Filters.Add(filter);
            rule.AssetGroups.Clear();
            rule.AssetGroups.Add(assetGroup);

            rule.AddressProvider.Value = new AssetPathBasedAddressProvider
            {
                Source = PartialAssetPathType.FileNameWithoutExtensions,
                ReplaceWithRegex = true,
                Pattern = fileNamePattern,
                Replacement = addressReplacement,
            };
        }
    }
}
