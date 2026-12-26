using System.Linq;
using CockroachFantasia.Characters;
using CockroachFantasia.Food;
using CockroachFantasia.UI;
using NUnit.Framework;
using UnityEngine;

namespace CockroachFantasia.Tests.PlayMode
{
    public sealed class StylizedArtTests
    {
        [Test]
        public void RoleAndFoodPrefabsHaveDistinctColliderFreeArtSilhouettes()
        {
            var cockroach = Resources.Load<GameObject>("Networking/CockroachPlayer");
            var human = Resources.Load<GameObject>("Networking/HumanPlayer");
            Assert.That(cockroach.GetComponent<StylizedCharacterAnimator>(), Is.Not.Null);
            Assert.That(cockroach.transform.Find("ArtRootV2/Head"), Is.Not.Null);
            Assert.That(cockroach.transform.Find("ArtRootV2/AntennaLeft"), Is.Not.Null);
            Assert.That(cockroach.transform.Find("ArtRootV2/LegRight3"), Is.Not.Null);
            Assert.That(human.GetComponent<StylizedCharacterAnimator>(), Is.Not.Null);
            Assert.That(human.transform.Find("ArtRootV2/Apron"), Is.Not.Null);
            Assert.That(human.transform.Find("ViewPivot/SwatterSocket/SwatterVisual/FoamPad"), Is.Not.Null);

            foreach (var model in new[] { cockroach, human, Resources.Load<GameObject>("Networking/DiagnosticAvatar") })
            {
                var parts = model.GetComponentsInChildren<MeshFilter>(true);
                Assert.That(parts, Is.Not.Empty);
                foreach (var part in parts) AssertModel(part);
            }

            foreach (var size in new[] { FoodSize.Small, FoodSize.Medium, FoodSize.Large })
            {
                var food = Resources.Load<GameObject>($"Food/{size}Food");
                // The carrier copies just the root mesh and its material.
                AssertModel(food.GetComponent<MeshFilter>());
                Assert.That(food.GetComponentsInChildren<MeshRenderer>(), Has.Length.EqualTo(1));
                Assert.That(food.transform.Find("FoodArtDetailsV2"), Is.Not.Null, size.ToString());
                Assert.That(food.transform.Find("FoodArtDetailsV2").GetComponentsInChildren<Collider>(), Is.Empty);
            }
        }

        private static void AssertModel(MeshFilter part)
        {
            Assert.That(part.sharedMesh, Is.Not.Null, part.name);
            Assert.That(part.sharedMesh.uv.Length, Is.EqualTo(part.sharedMesh.vertexCount), part.name);
            var material = part.GetComponent<MeshRenderer>().sharedMaterial;
            Assert.That(material, Is.Not.Null, part.name);
            Assert.That(material.GetTexture("_BaseMap"), Is.Not.Null, part.name);
        }

        [Test]
        public void ComicBurstIsBloodlessAndHasReadableCaption()
        {
            var burst = ComicVfx.SpawnBurst(Vector3.zero, Color.yellow, "WHOMP!");
            try
            {
                Assert.That(burst.GetComponentsInChildren<Collider>().Where(collider => collider.enabled), Is.Empty);
                Assert.That(burst.GetComponentsInChildren<TextMesh>().Single().text, Is.EqualTo("WHOMP!"));
                Assert.That(burst.GetComponentsInChildren<Renderer>(), Has.Length.GreaterThanOrEqualTo(8));
            }
            finally
            {
                Object.DestroyImmediate(burst);
            }
        }
    }
}
