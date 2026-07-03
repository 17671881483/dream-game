using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CultivationGame.EditorTools
{
    public static class PlaceholderArtGenerator
    {
        private const int SmallMapWidth = 512;
        private const int SmallMapHeight = 288;

        [MenuItem("Cultivation Game/Generate Placeholder Art")]
        public static void GeneratePlaceholderArt()
        {
            EnsureDirectories();
            CreateWorldMaps();
            CreateSmallMapBackgrounds();
            CreateTilesets();
            CreateCharacters();
            CreateProps();
            CreateUi();
            AssetDatabase.Refresh();
            Debug.Log("Placeholder pixel art generated under Assets/Art.");
        }

        private static void EnsureDirectories()
        {
            var directories = new[]
            {
                "Assets/Art/World/Maps",
                "Assets/Art/World/Markers",
                "Assets/Art/Tilesets/Village",
                "Assets/Art/Tilesets/Cave",
                "Assets/Art/Tilesets/SecretRealm",
                "Assets/Art/Characters/Player",
                "Assets/Art/Characters/NPC",
                "Assets/Art/Characters/Enemy",
                "Assets/Art/Props/CaveHome",
                "Assets/Art/Props/Village",
                "Assets/Art/Props/SecretRealm",
                "Assets/Art/UI/Icons",
                "Assets/Art/UI/Panels",
                "Assets/Art/UI/Buttons"
            };

            for (var i = 0; i < directories.Length; i++)
            {
                if (!Directory.Exists(directories[i]))
                {
                    Directory.CreateDirectory(directories[i]);
                }
            }
        }

        private static void CreateWorldMaps()
        {
            WriteTexture("Assets/Art/World/Maps/tian_nan_world_map.png", 1024, 640, texture =>
            {
                Fill(texture, Ink(34, 48, 58));
                DrawRect(texture, 50, 54, 924, 532, Ink(62, 88, 86));
                DrawRect(texture, 88, 96, 260, 200, Ink(82, 126, 98));
                DrawRect(texture, 390, 150, 250, 170, Ink(96, 108, 74));
                DrawRect(texture, 662, 268, 220, 190, Ink(92, 82, 110));
                DrawRiver(texture, Ink(84, 142, 158));
                DrawMountainChain(texture, 90, 410, 840, Ink(36, 54, 66));
                DrawPoint(texture, 215, 200, Ink(226, 196, 102));
                DrawPoint(texture, 518, 236, Ink(112, 112, 112));
                DrawPoint(texture, 774, 356, Ink(112, 112, 112));
                DrawFrame(texture, Ink(218, 190, 132));
            });

            WriteTexture("Assets/Art/World/Maps/yue_state_map.png", 1024, 640, texture =>
            {
                Fill(texture, Ink(50, 78, 68));
                DrawRect(texture, 48, 58, 928, 524, Ink(78, 122, 82));
                DrawRiver(texture, Ink(80, 142, 166));
                DrawMountainChain(texture, 650, 86, 260, Ink(44, 62, 66));
                DrawRect(texture, 136, 328, 160, 90, Ink(138, 118, 74));
                DrawRect(texture, 405, 292, 150, 105, Ink(104, 86, 66));
                DrawRect(texture, 660, 360, 180, 110, Ink(72, 104, 78));
                DrawPoint(texture, 210, 372, Ink(230, 202, 112));
                DrawPoint(texture, 480, 338, Ink(230, 202, 112));
                DrawPoint(texture, 745, 415, Ink(230, 202, 112));
                DrawPoint(texture, 790, 182, Ink(112, 112, 112));
                DrawFrame(texture, Ink(218, 190, 132));
            });
        }

        private static void CreateSmallMapBackgrounds()
        {
            WriteTexture("Assets/Art/World/Maps/qingniu_village_small_map.png", SmallMapWidth, SmallMapHeight, texture =>
            {
                Fill(texture, Ink(96, 146, 90));
                DrawRect(texture, 0, 208, SmallMapWidth, 80, Ink(76, 118, 76));
                DrawRect(texture, 62, 130, 392, 28, Ink(168, 138, 88));
                DrawRect(texture, 92, 72, 90, 58, Ink(146, 105, 70));
                DrawRect(texture, 204, 78, 94, 52, Ink(136, 98, 66));
                DrawRect(texture, 340, 102, 92, 48, Ink(130, 92, 62));
                DrawRect(texture, 70, 176, 90, 38, Ink(82, 126, 74));
                DrawRect(texture, 358, 166, 84, 36, Ink(88, 132, 80));
                DrawRiver(texture, Ink(68, 132, 156));
            });

            WriteTexture("Assets/Art/World/Maps/cave_home_small_map.png", SmallMapWidth, SmallMapHeight, texture =>
            {
                Fill(texture, Ink(54, 46, 42));
                DrawRect(texture, 34, 34, 444, 220, Ink(82, 70, 58));
                DrawRect(texture, 72, 76, 94, 62, Ink(118, 92, 66));
                DrawRect(texture, 198, 70, 112, 70, Ink(92, 84, 104));
                DrawRect(texture, 344, 80, 80, 70, Ink(128, 74, 58));
                DrawRect(texture, 84, 176, 130, 34, Ink(92, 128, 90));
                DrawRect(texture, 300, 178, 112, 32, Ink(122, 104, 68));
                DrawFrame(texture, Ink(154, 130, 86));
            });

            WriteTexture("Assets/Art/World/Maps/tainangu_outskirts_small_map.png", SmallMapWidth, SmallMapHeight, texture =>
            {
                Fill(texture, Ink(58, 84, 78));
                DrawRect(texture, 0, 0, SmallMapWidth, 74, Ink(42, 66, 70));
                DrawRect(texture, 0, 212, SmallMapWidth, 76, Ink(42, 66, 70));
                DrawRect(texture, 80, 114, 350, 34, Ink(122, 112, 82));
                DrawRect(texture, 98, 82, 58, 42, Ink(62, 128, 82));
                DrawRect(texture, 238, 154, 58, 40, Ink(64, 132, 86));
                DrawPoint(texture, 404, 180, Ink(86, 214, 172));
                DrawPoint(texture, 340, 112, Ink(218, 94, 68));
                DrawFrame(texture, Ink(92, 150, 132));
            });
        }

        private static void CreateTilesets()
        {
            CreateTileset("Assets/Art/Tilesets/Village/village_tileset.png", Ink(96, 146, 90), Ink(168, 138, 88), Ink(76, 118, 76), Ink(146, 105, 70));
            CreateTileset("Assets/Art/Tilesets/Cave/cave_tileset.png", Ink(82, 70, 58), Ink(54, 46, 42), Ink(118, 92, 66), Ink(92, 84, 104));
            CreateTileset("Assets/Art/Tilesets/SecretRealm/secret_realm_tileset.png", Ink(58, 84, 78), Ink(42, 66, 70), Ink(122, 112, 82), Ink(86, 214, 172));
        }

        private static void CreateCharacters()
        {
            CreateCharacter("Assets/Art/Characters/Player/player_down.png", Ink(58, 82, 108), Ink(222, 190, 140));
            CreateCharacter("Assets/Art/Characters/Player/player_up.png", Ink(58, 82, 108), Ink(166, 132, 96));
            CreateCharacter("Assets/Art/Characters/Player/player_left.png", Ink(58, 82, 108), Ink(210, 172, 122));
            CreateCharacter("Assets/Art/Characters/Player/player_right.png", Ink(58, 82, 108), Ink(210, 172, 122));
            CreateCharacter("Assets/Art/Characters/NPC/npc_villager_placeholder.png", Ink(118, 82, 58), Ink(228, 184, 132));
            CreateCharacter("Assets/Art/Characters/Enemy/rogue_cultivator_placeholder.png", Ink(98, 42, 42), Ink(202, 118, 88));
            CreateCharacter("Assets/Art/Characters/Enemy/beast_placeholder.png", Ink(88, 78, 52), Ink(166, 150, 88));
        }

        private static void CreateProps()
        {
            CreateProp("Assets/Art/Props/CaveHome/prop_meditation_mat.png", Ink(92, 128, 90), Ink(192, 174, 112));
            CreateProp("Assets/Art/Props/CaveHome/prop_alchemy_furnace.png", Ink(128, 74, 58), Ink(224, 116, 70));
            CreateProp("Assets/Art/Props/CaveHome/prop_bookshelf.png", Ink(122, 104, 68), Ink(218, 190, 132));
            CreateProp("Assets/Art/Props/CaveHome/prop_storage_chest.png", Ink(136, 98, 66), Ink(236, 186, 84));
            CreateProp("Assets/Art/Props/Village/prop_herb_field.png", Ink(82, 126, 74), Ink(132, 202, 96));
            CreateProp("Assets/Art/Props/SecretRealm/prop_spirit_herb.png", Ink(64, 132, 86), Ink(132, 226, 142));
            CreateProp("Assets/Art/Props/SecretRealm/prop_extraction_array.png", Ink(86, 214, 172), Ink(220, 252, 214));
            CreateProp("Assets/Art/World/Markers/marker_interaction.png", Ink(226, 196, 102), Ink(255, 238, 152));
            CreateProp("Assets/Art/World/Markers/marker_locked.png", Ink(92, 92, 92), Ink(144, 144, 144));
        }

        private static void CreateUi()
        {
            CreateIcon("Assets/Art/UI/Icons/icon_cultivation.png", Ink(112, 202, 150));
            CreateIcon("Assets/Art/UI/Icons/icon_spirit_qi.png", Ink(96, 196, 226));
            CreateIcon("Assets/Art/UI/Icons/icon_spirit_stone.png", Ink(148, 124, 216));
            CreateIcon("Assets/Art/UI/Icons/icon_health.png", Ink(220, 78, 74));
            CreateIcon("Assets/Art/UI/Icons/icon_heart_demon.png", Ink(92, 50, 94));
            CreateIcon("Assets/Art/UI/Icons/icon_method.png", Ink(224, 190, 108));
            CreateIcon("Assets/Art/UI/Icons/icon_bag.png", Ink(168, 116, 74));

            WriteTexture("Assets/Art/UI/Panels/panel_battle_scroll.png", 384, 192, texture =>
            {
                Fill(texture, Ink(210, 190, 146, 230));
                DrawRect(texture, 16, 16, 352, 160, Ink(236, 222, 184, 255));
                DrawFrame(texture, Ink(112, 84, 54));
            });

            WriteTexture("Assets/Art/UI/Buttons/button_wood_plaque.png", 192, 48, texture =>
            {
                Fill(texture, Ink(130, 88, 54, 240));
                DrawRect(texture, 8, 8, 176, 32, Ink(218, 178, 108, 255));
                DrawFrame(texture, Ink(74, 48, 30));
            });
        }

        private static void CreateTileset(string path, Color32 a, Color32 b, Color32 c, Color32 d)
        {
            WriteTexture(path, 128, 64, texture =>
            {
                Fill(texture, new Color32(0, 0, 0, 0));
                DrawRect(texture, 0, 0, 32, 32, a);
                DrawRect(texture, 32, 0, 32, 32, b);
                DrawRect(texture, 64, 0, 32, 32, c);
                DrawRect(texture, 96, 0, 32, 32, d);
                DrawRect(texture, 0, 32, 32, 32, Darken(a));
                DrawRect(texture, 32, 32, 32, 32, Darken(b));
                DrawRect(texture, 64, 32, 32, 32, Darken(c));
                DrawRect(texture, 96, 32, 32, 32, Darken(d));
            });
        }

        private static void CreateCharacter(string path, Color32 robe, Color32 face)
        {
            WriteTexture(path, 32, 32, texture =>
            {
                Fill(texture, new Color32(0, 0, 0, 0));
                DrawRect(texture, 12, 5, 8, 7, face);
                DrawRect(texture, 10, 12, 12, 12, robe);
                DrawRect(texture, 8, 14, 4, 8, Darken(robe));
                DrawRect(texture, 22, 14, 4, 8, Darken(robe));
                DrawRect(texture, 11, 24, 4, 5, Darken(robe));
                DrawRect(texture, 18, 24, 4, 5, Darken(robe));
                DrawRect(texture, 11, 4, 10, 3, Ink(42, 34, 28));
            });
        }

        private static void CreateProp(string path, Color32 baseColor, Color32 accent)
        {
            WriteTexture(path, 32, 32, texture =>
            {
                Fill(texture, new Color32(0, 0, 0, 0));
                DrawRect(texture, 6, 9, 20, 16, baseColor);
                DrawRect(texture, 10, 5, 12, 6, accent);
                DrawRect(texture, 9, 24, 14, 3, Darken(baseColor));
                DrawRect(texture, 14, 12, 4, 8, accent);
            });
        }

        private static void CreateIcon(string path, Color32 color)
        {
            WriteTexture(path, 32, 32, texture =>
            {
                Fill(texture, new Color32(0, 0, 0, 0));
                DrawRect(texture, 8, 8, 16, 16, color);
                DrawRect(texture, 11, 5, 10, 5, Lighten(color));
                DrawRect(texture, 11, 22, 10, 5, Darken(color));
            });
        }

        private static void WriteTexture(string path, int width, int height, Action<Texture2D> paint)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            paint(texture);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            ConfigureImporter(path);
        }

        private static void ConfigureImporter(string path)
        {
            AssetDatabase.ImportAsset(path);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        private static void Fill(Texture2D texture, Color32 color)
        {
            var pixels = new Color32[texture.width * texture.height];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels32(pixels);
        }

        private static void DrawRect(Texture2D texture, int x, int y, int width, int height, Color32 color)
        {
            for (var py = Mathf.Max(0, y); py < Mathf.Min(texture.height, y + height); py++)
            {
                for (var px = Mathf.Max(0, x); px < Mathf.Min(texture.width, x + width); px++)
                {
                    texture.SetPixel(px, py, color);
                }
            }
        }

        private static void DrawFrame(Texture2D texture, Color32 color)
        {
            DrawRect(texture, 0, 0, texture.width, 4, color);
            DrawRect(texture, 0, texture.height - 4, texture.width, 4, color);
            DrawRect(texture, 0, 0, 4, texture.height, color);
            DrawRect(texture, texture.width - 4, 0, 4, texture.height, color);
        }

        private static void DrawPoint(Texture2D texture, int cx, int cy, Color32 color)
        {
            DrawRect(texture, cx - 10, cy - 10, 20, 20, color);
            DrawRect(texture, cx - 16, cy - 4, 32, 8, Lighten(color));
            DrawRect(texture, cx - 4, cy - 16, 8, 32, Lighten(color));
        }

        private static void DrawRiver(Texture2D texture, Color32 color)
        {
            for (var x = 0; x < texture.width; x++)
            {
                var y = Mathf.RoundToInt(texture.height * 0.42f + Mathf.Sin(x * 0.025f) * 24f);
                DrawRect(texture, x, y - 8, 2, 16, color);
            }
        }

        private static void DrawMountainChain(Texture2D texture, int startX, int startY, int width, Color32 color)
        {
            for (var x = startX; x < startX + width; x += 46)
            {
                DrawRect(texture, x, startY, 34, 42, color);
                DrawRect(texture, x + 8, startY + 28, 18, 18, Lighten(color));
            }
        }

        private static Color32 Ink(byte r, byte g, byte b, byte a = 255)
        {
            return new Color32(r, g, b, a);
        }

        private static Color32 Darken(Color32 color)
        {
            return new Color32((byte)(color.r * 0.72f), (byte)(color.g * 0.72f), (byte)(color.b * 0.72f), color.a);
        }

        private static Color32 Lighten(Color32 color)
        {
            return new Color32((byte)Mathf.Min(255, color.r + 36), (byte)Mathf.Min(255, color.g + 36), (byte)Mathf.Min(255, color.b + 36), color.a);
        }
    }
}
