using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CockroachFantasia.Editor
{
    public static class ModelPreview
    {
        public static void Capture()
        {
            EditorSceneManager.OpenScene("Assets/CockroachFantasia/Scenes/Kitchen.unity");
            var camera = Camera.main;
            Directory.CreateDirectory("Builds/Previews");
            void Render(string name, Vector3 from, Vector3 at, float fov)
            {
                camera.transform.position = from;
                camera.transform.LookAt(at);
                camera.fieldOfView = fov;
                var target = RenderTexture.GetTemporary(1440, 900, 24);
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                var image = new Texture2D(1440, 900, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, 1440, 900), 0, 0);
                image.Apply();
                File.WriteAllBytes($"Builds/Previews/{name}.png", image.EncodeToPNG());
                Object.DestroyImmediate(image);
                RenderTexture.active = null;
                camera.targetTexture = null;
                RenderTexture.ReleaseTemporary(target);
            }

            GameObject Place(string path, Vector3 position, float angle, float scale = 1)
            {
                var model = Object.Instantiate(Resources.Load<GameObject>(path), position, Quaternion.Euler(0, angle, 0));
                model.transform.localScale *= scale;
                return model;
            }
            Render("Kitchen", new(1,3.85f,-6.66f), new(0,.72f,1), 60);
            Render("Counters", new(1,2.61f,-1.2f), new(1,1.6f,-4.6f), 64);
            // Use the gameplay offsets and native prefab scales before staging the close-up.
            var chef = Place("Networking/HumanPlayer", new(.52f,0,4.45f), 169);
            var bug = Place("Networking/CockroachPlayer", new(1.12f,0,.86f), 0);
            var cheese = Place("Food/MediumFood", new(.59f,.12f,1.55f), 23);
            var doughnut = Place("Food/LargeFood", new(1.74f,.12f,1.91f), 0);
            var pivot = bug.transform.Find("CameraPivot").position;
            var pitch = Quaternion.Euler(18,0,0);
            var from = pivot + pitch * new Vector3(0,.16f,-.78f);
            Render("RoachView", from, from + pitch * Vector3.forward, 68);
            chef.transform.Find("ArtRootV2").gameObject.SetActive(false);
            chef.transform.Find("ViewPivot").localRotation = Quaternion.Euler(23,0,0);
            var view = chef.transform.Find("ViewPivot/OwnerCamera");
            camera.nearClipPlane = .04f;
            Render("ChefView", view.position, view.position + view.forward, 72);
            foreach (var item in new[] { chef, bug, cheese, doughnut }) Object.DestroyImmediate(item);

            GameObject.Find("Counter_Right").SetActive(false);
            GameObject.Find("Huge_Mug").SetActive(false);
            Place("Networking/HumanPlayer", new(-.91f,0,-2.72f), 157);
            Place("Networking/CockroachPlayer", new(.81f,0,-2.64f), 211, 2.76f);
            Place("Food/SmallFood", new(-.28f,.066f,-3.59f), 27, 2.2f);
            Place("Food/MediumFood", new(.34f,.18f,-3.66f), 34, 1.8f);
            Place("Food/LargeFood", new(1.14f,.133f,-3.64f), 0, 2);
            Render("Cast", new(0,2.14f,-6.1f), new(0,.92f,-2.91f), 49);
        }
    }
}
