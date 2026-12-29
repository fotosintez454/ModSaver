using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace Mod
{
    public class Mod
    {
        private const string inputKey = "flipSelectedObjects-zooi";

        public static void OnLoad()
        {
            BindKey();
        }

        public static void Main()
        {
            ModAPI.OnItemSpawned += (sender, args) =>
            {
                var phys = args.Instance.GetComponentsInChildren<PhysicalBehaviour>();
                foreach (var p in phys)
                    p.ContextMenuOptions.Buttons.Add
                    (
                        new ContextMenuButton(() => p.Deletable, "flippingHeck", "Flip", "Flip the object", () =>
                        {
                            if (SelectionController.Main.SelectedObjects.Count > 0 && p != SelectionController.Main.SelectedObjects.First())
                                return;

                            Flip();
                        })
                    );
            };

            ModAPI.Register<FlipMonitor>();

            BindKey();
        }

        private static void BindKey()
        {
            if (!InputSystem.Has(inputKey))
                ModAPI.RegisterInput("Flip selected objects", inputKey, KeyCode.R);
        }

        public class FlipMonitor : MonoBehaviour
        {
            private void Update()
            {
                if (DialogBox.IsAnyDialogboxOpen || Global.ActiveUiBlock || TriggerEditorBehaviour.IsBeingEdited) return;
                
                if (InputSystem.Down(inputKey))
                    Flip();
            }
        }

        private static void Flip()
        {
            if (SelectionController.Main.SelectedObjects.Count == 0)
                return;

            var pos = GetAveragePosition(SelectionController.Main.SelectedObjects);
            var gms = SelectionController.Main.SelectedObjects.Where(c => c && c.Deletable).Select(c => c.gameObject).ToArray();

            var buffer = ObjectStateConverter.Convert(gms, pos);

            foreach (var item in gms)
                UnityEngine.Object.Destroy(item.transform.root.gameObject);

            var gameObjects = ObjectStateConverter.Convert(buffer, pos, true);

            int i = 0;

            foreach (var a in gms)
            {
                if (gameObjects.Length <= i)
                    return;

                if (!ReplaceUndoEntryWith(a.transform.root.gameObject, gameObjects[i].transform.root.gameObject))
                    ReplaceUndoEntryWith(a, gameObjects[i]);

                i++;
            }

            SelectionController.Main.ClearSelection();
        }

        private static bool ReplaceUndoEntryWith(GameObject a, GameObject b)
        {
            if (UndoControllerBehaviour.FindRelevantAction(a, out var undoable))
            {
                switch (undoable)
                {
                    case ObjectCreationAction createAction:
                        createAction.RelevantObjects.Remove(a);
                        createAction.RelevantObjects.Add(b);
                        break;
                    case PasteLoadAction pasteAction:
                        int index = pasteAction.RelevantObjects.IndexOf(a);
                        if (index == -1)
                        {
                            Debug.LogWarning("Could not find entry in pasted object collection");
                            break;
                        }
                        pasteAction.RelevantObjects.RemoveAt(index);
                        pasteAction.RelevantObjects.Insert(index, b);
                        break;
                }

                return true;
            }

            return false;
        }

        public static Vector3 GetAveragePosition(IList<PhysicalBehaviour> source)
        {
            Vector3 average = Vector3.zero;
            for (int i = 0; i < source.Count; i++)
            {
                average += (Vector3)source[i].transform.position;
            }
            average /= source.Count;
            return average;
        }
    }
}
