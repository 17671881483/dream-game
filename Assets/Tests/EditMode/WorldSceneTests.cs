using System.Linq;
using CultivationGame.Domain;
using CultivationGame.Presentation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CultivationGame.Tests
{
    public sealed class WorldSceneTests
    {
        private const string WorldScenePath = "Assets/Scenes/World.unity";

        [Test]
        public void WorldSceneHasVisibleSmallMapSprites()
        {
            var controller = LoadInitializedController();

            controller.EnterSmallMap("qingniu_village");

            Assert.IsTrue(controller.IsSmallMapActiveForTests);
            Assert.IsFalse(controller.IsYueMapActiveForTests);
            AssertSceneSpriteAssigned("QingniuBackground");
            AssertSceneSpriteAssigned("Player");
        }

        [Test]
        public void MapToggleReturnsToCurrentSmallMap()
        {
            var controller = LoadInitializedController("cave_home");

            Assert.IsTrue(controller.IsSmallMapActiveForTests);
            Assert.AreEqual("cave_home", controller.CurrentSmallMapIdForTests);

            controller.ToggleMapLayer();
            Assert.IsTrue(controller.IsYueMapActiveForTests);
            Assert.IsFalse(controller.IsSmallMapActiveForTests);

            controller.ToggleMapLayer();
            Assert.IsTrue(controller.IsSmallMapActiveForTests);
            Assert.IsFalse(controller.IsYueMapActiveForTests);
            Assert.AreEqual("cave_home", controller.CurrentSmallMapIdForTests);
        }

        [Test]
        public void WorldSceneHasMapButtonsForOpenAndClose()
        {
            LoadInitializedController();

            AssertSceneObjectExists("OpenMapButton");
            AssertSceneObjectExists("CloseYueMapButton");
            AssertSceneObjectExists("CloseTianNanMapButton");
            AssertSceneObjectExists("QingniuButton");
            AssertSceneObjectExists("CaveButton");
            AssertSceneObjectExists("TainanguButton");
        }

        [Test]
        public void WorldSceneHasV02InteractionPoints()
        {
            LoadInitializedController();

            AssertSceneObjectExists("TalkVillageElder");
            AssertSceneObjectExists("TalkHerbalist");
            AssertSceneObjectExists("TalkTrader");
            AssertSceneObjectExists("VillageQuestLog");
            AssertSceneObjectExists("SleepPoint");
            AssertSceneObjectExists("HerbFieldPoint");
            AssertSceneObjectExists("StoragePoint");
            AssertSceneObjectExists("ExploreHerbEast");
            AssertSceneObjectExists("ExploreHerbNorth");
        }

        [Test]
        public void CaveDailyActionsChangeTimeAndInventory()
        {
            var controller = LoadInitializedController("cave_home");
            var saveData = controller.SaveDataForTests;

            controller.TendHerbFieldForTests();

            Assert.Greater(saveData.Player.Cave.StoredHerbs, 0);
            Assert.Less(saveData.Time.Energy, saveData.Time.MaxEnergy);
            Assert.AreEqual(DayPhase.Afternoon, saveData.Time.Phase);

            controller.SleepUntilMorningForTests();

            Assert.AreEqual(2, saveData.Time.Day);
            Assert.AreEqual(DayPhase.Morning, saveData.Time.Phase);
            Assert.AreEqual(saveData.Time.MaxEnergy, saveData.Time.Energy);
        }

        [Test]
        public void PlayerMovementMovesAndClampsInsideBounds()
        {
            var playerObject = new GameObject("TestPlayer");
            try
            {
                var controller = playerObject.AddComponent<WorldPlayerController>();
                controller.SetBounds(new Rect(-1f, -1f, 2f, 2f));
                controller.WarpTo(Vector2.zero);

                controller.ApplyMoveInput(Vector2.right, 1f);
                Assert.Greater(playerObject.transform.position.x, 0f);
                Assert.AreEqual(Vector2.right, controller.Facing);

                controller.ApplyMoveInput(new Vector2(10f, 10f), 10f);
                Assert.LessOrEqual(playerObject.transform.position.x, 1f);
                Assert.LessOrEqual(playerObject.transform.position.y, 1f);

                controller.SetMovementEnabled(false);
                var before = playerObject.transform.position;
                controller.ApplyMoveInput(Vector2.left, 1f);
                Assert.AreEqual(before, playerObject.transform.position);
            }
            finally
            {
                Object.DestroyImmediate(playerObject);
            }
        }

        private static WorldGameController LoadInitializedController(string areaId = "qingniu_village")
        {
            EditorSceneManager.OpenScene(WorldScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<WorldGameController>();
            Assert.IsNotNull(controller, "WorldGameController should exist in World scene.");

            var saveData = new GameSaveData();
            saveData.Player.World.CurrentLayer = "small_map";
            saveData.Player.World.CurrentAreaId = areaId;
            controller.InitializeForTests(saveData);
            return controller;
        }

        private static void AssertSceneSpriteAssigned(string objectName)
        {
            var target = FindSceneObject(objectName);
            Assert.IsNotNull(target, objectName + " should exist in World scene.");

            var renderer = target.GetComponent<SpriteRenderer>();
            Assert.IsNotNull(renderer, objectName + " should have a SpriteRenderer.");
            Assert.IsNotNull(renderer.sprite, objectName + " should have a non-null sprite.");
        }

        private static void AssertSceneObjectExists(string objectName)
        {
            Assert.IsNotNull(FindSceneObject(objectName), objectName + " should exist in World scene.");
        }

        private static GameObject FindSceneObject(string objectName)
        {
            return Resources.FindObjectsOfTypeAll<GameObject>()
                .FirstOrDefault(gameObject => gameObject.name == objectName && gameObject.scene.path == WorldScenePath);
        }
    }
}
