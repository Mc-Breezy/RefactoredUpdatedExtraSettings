using GTFO.API;
using HarmonyLib;
using Recovery;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Managers
{
    public static class CustomUIManager
    {
        public static PUI_Oxygen? UI_Oxygen { get; private set; }

        public static void SetupAllCustomComponents()
        {
            UI_Oxygen = AddRectComp("Assets/RecoveryPrefabs/UI/PUI_Oxygen.prefab", GuiAnchor.MidLeft, GuiManager.PlayerLayer, new Vector2(), GuiManager.PlayerLayer.CustomComponentRoot ?? PlayerLayerSetup_Postfix.UIRoot) as PUI_Oxygen;
            UI_Oxygen.SetupComponent();
            Logger.Debug("Setting up custom UI components");
        }

        private static RectTransformComp? AddRectComp(string prefabPath, GuiAnchor anchor, PlayerGuiLayer layer, Vector2 pos = default, Transform? parent = null)
        {
            GuiLayer.s_tempObj = SpawnPrefabToCanvas(prefabPath, layer, parent);
            if (!GuiLayer.s_tempObj)
            {
                Logger.Error("The temp object was null");
                return null;
            }
            RectTransformComp component = GuiLayer.s_tempObj.GetComponent<RectTransformComp>();
            if (!component)
            {
                Logger.Error("The RecTransformComp was null!");
                return null;
            }
            component.SetAnchor(anchor);
            component.SetPosition(pos);
            return component;
        }

        private static GameObject SpawnPrefabToCanvas(string prefabPath, PlayerGuiLayer layer, Transform? parent = null)
        {
            return SpawnPrefabToCanvas(AssetAPI.GetLoadedAsset<GameObject>(prefabPath), layer, parent);
        }

        private static GameObject SpawnPrefabToCanvas(GameObject prefab, PlayerGuiLayer layer, Transform? parent = null)
        {
            GameObject canvas = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
            if (!canvas)
            {
                Logger.Error("Canvas was null");
                return new GameObject("CanvasIsNull");
            }
            canvas.SetActive(true);
            if (!parent)
                parent = !layer.CustomComponentRoot ? layer.GuiLayerBase.transform : layer.CustomComponentRoot;
            canvas.transform.SetParent(parent, false);
            canvas.GetComponent<IGuiLayerChild>().Setup();
            return canvas;
        }
    }

    [HarmonyPatch(typeof(PlayerGuiLayer), nameof(PlayerGuiLayer.Setup))]
    [HarmonyAfter]
    internal class PlayerLayerSetup_Postfix
    {
        public static Transform? UIRoot { get; private set; }

        public static void Postfix(Transform root, PlayerGuiLayer __instance)
        {
            UIRoot = __instance.CustomComponentRoot;
            Logger.Debug("Setting up PlayerLayer");
        }
    }
}
