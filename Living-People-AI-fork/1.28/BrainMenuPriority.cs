using System;
using UnityEngine;
using UnityEngine.UI;

namespace NaturalMotion
{
    public sealed class BrainMenuPriority : MonoBehaviour
    {
        private static BrainMenuPriority instance;
        private ContextMenuBehaviour[] menus = new ContextMenuBehaviour[0];
        private float nextDiscovery;
        private bool promoting;
        public static string Label() { return "AI Brain Viewer"; }

        public static void EnsureInstalled()
        {
            if (instance) return;
            var go = new GameObject("Living People - Brain menu priority");
            instance = go.AddComponent<BrainMenuPriority>();
        }
        private void OnEnable()
        {
            Canvas.willRenderCanvases += BeforeCanvasRender;
            RefreshMenus();
        }
        private void OnDisable() { Canvas.willRenderCanvases -= BeforeCanvasRender; }
        private void OnDestroy()
        {
            Canvas.willRenderCanvases -= BeforeCanvasRender;
            if (instance == this) instance = null;
        }
        private void RefreshMenus()
        {
            nextDiscovery = Time.unscaledTime + 1f;
            menus = Resources.FindObjectsOfTypeAll<ContextMenuBehaviour>();
        }
        private void LateUpdate()
        {
            if (Time.unscaledTime >= nextDiscovery) RefreshMenus();
            Promote();
        }
        private void BeforeCanvasRender() { Promote(); }
        private void Promote()
        {
            if (promoting) return;
            promoting = true;
            try
            {
                foreach (var menu in menus)
                {
                    if (!menu || !menu.gameObject.scene.IsValid() || !menu.gameObject.activeInHierarchy || !menu.isOpen || !menu.ButtonParent) continue;
                    foreach (var updater in menu.GetComponentsInChildren<TextUpdaterBehaviour>(true))
                    {
                        if (!updater || updater.StringFunction == null || !updater.gameObject.activeInHierarchy) continue;
                        string label;
                        try { label = updater.StringFunction(); } catch { continue; }
                        int rank = label.StartsWith("AI Team:") ? 0 : label == Label() ? 1
                            : label.StartsWith("AI: Aggression ") ? 2 : -1;
                        if (rank < 0) continue;
                        var button = updater.GetComponent<Button>();
                        if (!button) button = updater.GetComponentInParent<Button>();
                        if (!button || !button.transform.IsChildOf(menu.transform)) continue;
                        Transform row = button.transform;
                        Transform target = FindActionList(menu);
                        bool changed = row.parent != target || row.GetSiblingIndex() != rank;
                        if (!changed) continue;
                        if (row.parent != target) row.SetParent(target, false);
                        row.SetSiblingIndex(rank);
                        var rect = target as RectTransform;
                        if (rect) LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                    }
                }
            }
            finally { promoting = false; }
        }
        private static Transform FindActionList(ContextMenuBehaviour menu)
        {
            Transform fallback = menu.ButtonParent;
            for (Transform p = fallback; p && p.IsChildOf(menu.transform); p = p.parent)
            {
                if (p.GetComponent<VerticalLayoutGroup>())
                {
                    foreach (var native in p.GetComponentsInChildren<ContextMenuInteractableConditionalBehaviour>(true))
                        if (native && native.Component == menu) return p;
                }
                if (p == menu.transform) break;
            }
            return fallback;
        }
    }
}
