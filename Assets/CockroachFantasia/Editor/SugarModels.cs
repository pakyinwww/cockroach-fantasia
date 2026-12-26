using System.Linq;
using CockroachFantasia.Characters;
using UnityEditor;
using UnityEngine;

namespace CockroachFantasia.Editor
{
    internal static class SugarModels
    {
        private const string Path = "Assets/CockroachFantasia/Art/Sugar.kitchenart";

        private static Transform Part(Transform parent, string name, string mesh, Vector3 position = default)
        {
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)).transform;
            part.SetParent(parent, false);
            part.localPosition = position;
            Assign(part, mesh);
            return part;
        }

        private static void Assign(Transform part, string mesh)
        {
            part.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAllAssetsAtPath(Path)
                .OfType<Mesh>().Single(item => item.name == mesh);
            part.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Path);
        }

        private static Transform ReplaceGroup(Transform parent, string name)
        {
            var old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        internal static GameObject Character(string path, bool bug)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset.transform.Find(bug ? "ArtRootV2/Shell" : "ArtRootV2/Jacket") != null) return asset;
            using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
            {
                var root = scope.prefabContentsRoot;
                var art = ReplaceGroup(root.transform, "ArtRootV2");
                var animator = root.GetComponent<StylizedCharacterAnimator>() ?? root.AddComponent<StylizedCharacterAnimator>();
                if (bug)
                {
                    Part(art, "Shell", "Shell");
                    Part(art, "Head", "BugFace");
                    var left = Part(art, "AntennaLeft", "FeelerLeft", new(-.066f,.251f,.173f));
                    var right = Part(art, "AntennaRight", "FeelerRight", new(.066f,.251f,.173f));
                    for (int s = -1; s <= 1; s += 2)
                    for (int i = 1; i <= 3; i++)
                    {
                        string name = "Leg" + (s < 0 ? "Left" : "Right") + i;
                        Part(art, name, name, new(s*.103f,.1f,(i-2)*.117f));
                    }
                    root.GetComponent<CockroachMotor>().CarrySocket.localPosition = new(0,.326f,-.065f);
                    animator.Configure(art, left, right);
                }
                else
                {
                    Part(art, "Jacket", "Jacket");
                    Part(art, "Head", "ChefFace");
                    Part(art, "Apron", "Bib");
                    Part(art, "LegLeft", "Boot", new(-.164f,.58f,0));
                    Part(art, "LegRight", "Boot", new(.164f,.58f,0));
                    var socket = root.GetComponent<HumanMotor>().SwatterSocket;
                    Part(ReplaceGroup(socket, "SwatterVisual"), "FoamPad", "Swatter");
                    animator.Configure(art);
                }
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        internal static void Diagnostic(string path)
        {
            using var scope = new PrefabUtility.EditPrefabContentsScope(path);
            Assign(scope.prefabContentsRoot.transform, "Shaker");
        }

        internal static void Food(GameObject root)
        {
            var details = root.transform.Find("FoodArtDetailsV2");
            if (details == null || details.childCount > 0) ReplaceGroup(root.transform, "FoodArtDetailsV2");
            Assign(root.transform, root.name);
        }

        internal static void Kitchen()
        {
            var layout = GameObject.Find("KitchenLayout");
            foreach (var part in layout.GetComponentsInChildren<MeshFilter>())
            {
                var key = part.name switch
                {
                    "Bound_Front" or "Bound_Back" => "EndWall",
                    "Bound_Left" or "Bound_Right" => "SideWall",
                    "Entrance_Left_Jamb" or "Entrance_Right_Jamb" => "Jamb",
                    "Tunnel_Pier_Left" or "Tunnel_Pier_Right" => "TunnelPier",
                    "Roach_Ramp_Left" or "Roach_Ramp_Right" => "Ramp",
                    _ => part.name
                };
                Assign(part.transform, key);
            }
            var dressing = GameObject.Find("StylizedKitchenDressingV2") ?? new GameObject("StylizedKitchenDressingV2");
            if (dressing.transform.Find("Pantry") != null) return;
            for (int i = dressing.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(dressing.transform.GetChild(i).gameObject);
            Part(dressing.transform, "Pantry", "Pantry");
        }
    }
}
