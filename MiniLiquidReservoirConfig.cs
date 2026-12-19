using System.Collections.Generic;
using STRINGS;
using TUNING;
using UnityEngine;

namespace MiniLiquidReservoir
{
    /// <summary>
    /// 小型储液库（1×2 占地，容量为原版 5,000 kg 的 1/4 = 1,250 kg）。
    /// 复用原版储液库动画并按 1/2 宽度、2/3 高度精准缩放到 1×2 格子内。
    /// </summary>
    public sealed class MiniLiquidReservoirConfig : IBuildingConfig
    {
        public const string ID = "MiniLiquidReservoir";
        public const int WIDTH = 1;
        public const int HEIGHT = 2;
        public const float BASE_CAPACITY_KG = 1250f; // 原版 5000 kg 的 1/4

        private const float AnimScaleX = 0.5f;       // 1 / 2
        private const float AnimScaleY = 2f / 3f;    // 2 / 3

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                id: ID,
                width: WIDTH,
                height: HEIGHT,
                anim: "liquidreservoir_kanim",
                hitpoints: 60,
                construction_time: 30f,
                construction_mass: TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER2, // 100 kg（原版 400 kg 的 1/4）
                construction_materials: MATERIALS.ALL_METALS,
                melting_point: 800f,
                build_location_rule: BuildLocationRule.OnFloor,
                decor: TUNING.BUILDINGS.DECOR.PENALTY.TIER0,
                noise: NOISE_POLLUTION.NOISY.TIER0);

            def.InputConduitType = ConduitType.Liquid;
            def.OutputConduitType = ConduitType.Liquid;
            def.Floodable = false;
            def.ViewMode = OverlayModes.LiquidConduits.ID;
            def.AudioCategory = "HollowMetal";
            def.UtilityInputOffset = new CellOffset(0, 0);   // 底格：白色进液口
            def.UtilityOutputOffset = new CellOffset(0, 1);  // 顶格：绿色出液口

            def.LogicOutputPorts = new List<LogicPorts.Port>
            {
                LogicPorts.Port.OutputPort(
                    SmartReservoir.PORT_ID,
                    new CellOffset(0, 0),
                    global::STRINGS.BUILDINGS.PREFABS.SMARTRESERVOIR.LOGIC_PORT,
                    global::STRINGS.BUILDINGS.PREFABS.SMARTRESERVOIR.LOGIC_PORT_ACTIVE,
                    global::STRINGS.BUILDINGS.PREFABS.SMARTRESERVOIR.LOGIC_PORT_INACTIVE)
            };

            GeneratedBuildings.RegisterWithOverlay(OverlayScreen.LiquidVentIDs, ID);
            def.AddSearchTerms(SEARCH_TERMS.STORAGE);
            return def;
        }

        public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
        {
            base.DoPostConfigurePreview(def, go);
            ApplyAnimScale(go);
        }

        public override void DoPostConfigureUnderConstruction(GameObject go)
        {
            base.DoPostConfigureUnderConstruction(go);
            ApplyAnimScale(go);
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            go.AddOrGet<Reservoir>();

            Storage storage = BuildingTemplates.CreateDefaultStorage(go);
            storage.showDescriptor = true;
            storage.allowItemRemoval = true;
            storage.storageFilters = STORAGEFILTERS.LIQUIDS;
            storage.capacityKg = BASE_CAPACITY_KG;
            storage.SetDefaultStoredItemModifiers(GasReservoirConfig.ReservoirStoredItemModifiers);
            storage.showCapacityStatusItem = true;
            storage.showCapacityAsMainStatus = true;

            go.AddOrGet<SmartReservoir>();

            ConduitConsumer consumer = go.AddOrGet<ConduitConsumer>();
            consumer.conduitType = ConduitType.Liquid;
            consumer.ignoreMinMassCheck = true;
            consumer.forceAlwaysSatisfied = true;
            consumer.alwaysConsume = true;
            consumer.capacityKG = storage.capacityKg;

            ConduitDispenser dispenser = go.AddOrGet<ConduitDispenser>();
            dispenser.conduitType = ConduitType.Liquid;
            dispenser.elementFilter = null;

            go.AddOrGet<MiniReservoirAnimScaler>();
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.AddOrGetDef<StorageController.Def>();
            go.GetComponent<KPrefabID>().AddTag(GameTags.OverlayBehindConduits);
            ApplyAnimScale(go);
        }

        internal static void ApplyAnimScale(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            KBatchedAnimController[] controllers = go.GetComponentsInChildren<KBatchedAnimController>(true);
            if (controllers == null)
            {
                return;
            }

            for (int i = 0; i < controllers.Length; i++)
            {
                KBatchedAnimController kbac = controllers[i];
                if (kbac != null)
                {
                    kbac.animWidth = AnimScaleX;
                    kbac.animHeight = AnimScaleY;
                }
            }
        }
    }

    /// <summary>
    /// 在建筑生成后（Reservoir / SmartReservoir 创建完子级液位计与逻辑指示灯 MeterController 之后）
    /// 统一将主体及所有子级动画缩放到 1×2 尺寸。
    /// </summary>
    public sealed class MiniReservoirAnimScaler : KMonoBehaviour
    {
        protected override void OnSpawn()
        {
            base.OnSpawn();
            MiniLiquidReservoirConfig.ApplyAnimScale(gameObject);
        }
    }
}
