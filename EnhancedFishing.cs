using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

namespace EnhancedFishingPlugin
{
    [ApiVersion(2, 1)]
    public class EnhancedFishing : TerrariaPlugin
    {
        public override string Name => "EnhancedFishing";
        public override string Author => "CustomSkyblock";
        public override Version Version => new Version(2, 1, 0);
        public override string Description => "Ultimate Skyblock Fishing Progression + Auto Town NPCs";

        private static readonly Random Rand = new Random();
        private int npcCheckTimer = 0;
        private bool poolsBuilt = false;

        private readonly HashSet<int> GlobalBannedItems = new HashSet<int>();
        private readonly HashSet<int> HardmodeItems = new HashSet<int>();
        private readonly HashSet<int> processedItemIndices = new HashSet<int>();

        private readonly List<int> MushroomLoot = new List<int>
        {
            ItemID.GlowingMushroom, ItemID.MushroomGrassSeeds, ItemID.MudBlock,
            ItemID.Shroomerang, ItemID.Hammush, ItemID.MushroomCap, ItemID.MushroomSpear,
            ItemID.MushroomChest, ItemID.MushroomWall, ItemID.TruffleWorm
        };

        private readonly List<int> TempleLoot = new List<int>
        {
            ItemID.Picksaw, ItemID.LihzahrdPowerCell, ItemID.LihzahrdBrick,
            ItemID.LihzahrdBrickWall, ItemID.LihzahrdChest, ItemID.LihzahrdFurnace, ItemID.SolarTablet,
            ItemID.LunarTabletFragment, ItemID.SuperDartTrap, ItemID.FlameTrap, ItemID.SpikyBallTrap,
            ItemID.SpearTrap, ItemID.WoodenSpike, ItemID.LihzahrdDoor, ItemID.LihzahrdChair,
            ItemID.LihzahrdTable, ItemID.LihzahrdWorkBench, ItemID.LihzahrdBed, ItemID.LihzahrdBookcase,
            ItemID.LihzahrdCandelabra, ItemID.LihzahrdCandle, ItemID.LihzahrdChandelier, ItemID.LihzahrdClock,
            ItemID.LihzahrdDresser, ItemID.LihzahrdLamp, ItemID.LihzahrdLantern, ItemID.LihzahrdPiano,
            ItemID.LihzahrdSink, ItemID.LihzahrdSofa, ItemID.LihzahrdBathtub, ItemID.LihzahrdPlatform,
            ItemID.LihzahrdBanner, ItemID.FlyingSnakeBanner, ItemID.LizardEgg
        };

        private readonly List<int> OceanLoot = new List<int>
        {
            ItemID.Coral, ItemID.Seashell, ItemID.Starfish, ItemID.SharkFin, ItemID.DivingHelmet,
            ItemID.Flipper, ItemID.WaterWalkingBoots, ItemID.BreathingReed, ItemID.Trident,
            ItemID.BeachBall, ItemID.SandcastleBucket, ItemID.JellyfishNecklace, ItemID.PinkJellyfishJar,
            ItemID.OceanCrate, ItemID.OceanCrateHard, ItemID.PalmWood
        };

        private readonly List<int> SkyAndAzureLoot = new List<int>
        {
            ItemID.Starfury, ItemID.ShinyRedBalloon, ItemID.LuckyHorseshoe, ItemID.CelestialMagnet,
            ItemID.SkyMill, ItemID.SunplateBlock, ItemID.Cloud, ItemID.RainCloud, ItemID.Feather,
            ItemID.HarpyWings, ItemID.CreativeWings, ItemID.FloatingIslandFishingCrate, ItemID.FloatingIslandFishingCrateHard
        };

        private readonly List<int> UnderworldLoot = new List<int>
        {
            ItemID.Hellstone, ItemID.Obsidian, ItemID.AshBlock, ItemID.ObsidianBrick, ItemID.ObsidianBrickWall,
            ItemID.HellstoneBrick, ItemID.HellstoneBrickWall, ItemID.Fireblossom, ItemID.FireblossomSeeds,
            ItemID.MagmaStone, ItemID.ObsidianRose, ItemID.DemonScythe, ItemID.Cascade, ItemID.HelFire,
            ItemID.LavaCharm, ItemID.LavaCrate, ItemID.LavaCrateHard, ItemID.ObsidianLockbox
        };

        private readonly List<int> ShadowChestLoot = new List<int>
        {
            ItemID.DarkLance, ItemID.Flamelash, ItemID.FlowerofFire, ItemID.Sunfury,
            ItemID.HellwingBow, ItemID.TreasureMagnet, ItemID.ShadowKey, ItemID.OrnateShadowKey
        };

        private readonly List<int> JungleLoot = new List<int>
        {
            ItemID.MudBlock, ItemID.JungleGrassSeeds, ItemID.JungleSpores, ItemID.Stinger, ItemID.Vine,
            ItemID.FeralClaws, ItemID.AnkletoftheWind, ItemID.StaffofRegrowth, ItemID.Boomstick,
            ItemID.FiberglassFishingPole, ItemID.Bezoar, ItemID.Moonglow, ItemID.MoonglowSeeds,
            ItemID.RichMahogany, ItemID.JungleFishingCrate, ItemID.JungleFishingCrateHard
        };

        private readonly List<int> DesertLoot = new List<int>
        {
            ItemID.SandBlock, ItemID.HardenedSand, ItemID.Sandstone, ItemID.DesertFossil, ItemID.Amber,
            ItemID.AntlionMandible, ItemID.SandstorminaBottle, ItemID.FlyingCarpet, ItemID.PharaohsMask,
            ItemID.PharaohsRobe, ItemID.MagicConch, ItemID.MysticCoilSnake, ItemID.AncientChisel,
            ItemID.ThunderSpear, ItemID.ThunderStaff, ItemID.Waterleaf, ItemID.WaterleafSeeds,
            ItemID.OasisCrate, ItemID.OasisCrateHard, ItemID.CatBast
        };

        private readonly List<int> SnowLoot = new List<int>
        {
            ItemID.SnowBlock, ItemID.IceBlock, ItemID.SlushBlock, ItemID.BorealWood, ItemID.Shiverthorn,
            ItemID.ShiverthornSeeds, ItemID.IceBoomerang, ItemID.IceBlade, ItemID.IceSkates,
            ItemID.BlizzardinaBottle, ItemID.FlurryBoots, ItemID.Extractinator, ItemID.Fish,
            ItemID.FrozenCrate, ItemID.FrozenCrateHard
        };

        private readonly List<int> CorruptLoot = new List<int>
        {
            ItemID.EbonstoneBlock, ItemID.EbonsandBlock, ItemID.Ebonwood, ItemID.RottenChunk,
            ItemID.VileMushroom, ItemID.WormTooth, ItemID.Deathweed, ItemID.DeathweedSeeds,
            ItemID.DemoniteOre, ItemID.BallOHurt, ItemID.BandofStarpower, ItemID.Musket,
            ItemID.ShadowOrb, ItemID.Vilethorn, ItemID.CorruptFishingCrate, ItemID.CorruptFishingCrateHard
        };

        private readonly List<int> CrimsonLoot = new List<int>
        {
            ItemID.CrimstoneBlock, ItemID.CrimsandBlock, ItemID.Shadewood, ItemID.Vertebrae,
            ItemID.ViciousMushroom, ItemID.Deathweed, ItemID.DeathweedSeeds, ItemID.CrimtaneOre,
            ItemID.TheRottedFork, ItemID.PanicNecklace, ItemID.TheUndertaker, ItemID.CrimsonHeart,
            ItemID.CrimsonRod, ItemID.CrimsonFishingCrate, ItemID.CrimsonFishingCrateHard
        };

        private readonly List<int> HallowLoot = new List<int>
        {
            ItemID.PearlstoneBlock, ItemID.PearlsandBlock, ItemID.Pearlwood, ItemID.PixieDust,
            ItemID.UnicornHorn, ItemID.CrystalShard, ItemID.SoulofLight, ItemID.BlessedApple,
            ItemID.RodofDiscord, ItemID.HallowedFishingCrate, ItemID.HallowedFishingCrateHard,
            ItemID.QueenSlimeCrystal
        };

        private readonly List<int> DungeonPrePlanteraLoot = new List<int>
        {
            ItemID.Bone, ItemID.GoldenKey, ItemID.GoldChest, ItemID.Muramasa, ItemID.CobaltShield,
            ItemID.AquaScepter, ItemID.BlueMoon, ItemID.MagicMissile, ItemID.Valor, ItemID.Handgun,
            ItemID.ShadowKey, ItemID.Nazar, ItemID.TallyCounter, ItemID.BoneWand, ItemID.WaterBolt,
            ItemID.AlchemyTable, ItemID.BewitchingTable, ItemID.DungeonFishingCrate, ItemID.DungeonFishingCrateHard,
            ItemID.BlueDungeonLamp, ItemID.GreenDungeonLamp, ItemID.PinkDungeonLamp,
            ItemID.BlueDungeonCandle, ItemID.GreenDungeonCandle, ItemID.PinkDungeonCandle
        };

        private readonly List<int> DungeonPostPlanteraLoot = new List<int>
        {
            ItemID.Ectoplasm, ItemID.PaladinsHammer, ItemID.PaladinsShield, ItemID.ShadowbeamStaff,
            ItemID.SpectreStaff, ItemID.InfernoFork, ItemID.RifleScope, ItemID.SniperRifle,
            ItemID.TacticalShotgun, ItemID.RocketLauncher, ItemID.MagnetSphere, ItemID.Keybrand,
            ItemID.Tabi, ItemID.BlackBelt, ItemID.WispinaBottle, ItemID.Kraken
        };

        private readonly List<int> SurfaceGeneralPool = new List<int>();

        public EnhancedFishing(Main game) : base(game) { }

        public override void Initialize()
        {
            ServerApi.Hooks.GamePostInitialize.Register(this, OnPostInitialize);
            ServerApi.Hooks.GameUpdate.Register(this, OnGameUpdate);
        }

        private void OnPostInitialize(EventArgs args)
        {
            try
            {
                BuildItemPools();
                poolsBuilt = true;
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError("[EnhancedFishing] Gagal build item pool: " + ex);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.GamePostInitialize.Deregister(this, OnPostInitialize);
                ServerApi.Hooks.GameUpdate.Deregister(this, OnGameUpdate);
            }
            base.Dispose(disposing);
        }
        private void BuildItemPools()
        {
            int[] manualBanned = {
                ItemID.DemonAltar, ItemID.CrimsonAltar, ItemID.LihzahrdAltar, ItemID.Hellforge,
                ItemID.SuspiciousLookingEye, ItemID.WormFood, ItemID.BloodySpine, ItemID.Abeemination,
                ItemID.SlimeCrown, ItemID.GuideVoodooDoll, ItemID.MechanicalEye, ItemID.MechanicalWorm,
                ItemID.MechanicalSkull, ItemID.CelestialSigil,
                ItemID.ShadowScale, ItemID.TissueSample, ItemID.BeeWax, ItemID.HallowedBar,
                ItemID.SoulofMight, ItemID.SoulofSight, ItemID.SoulofFright, ItemID.TempleKey,
                ItemID.GravityGlobe, ItemID.SuspiciousLookingTentacle,
                ItemID.ShrimpyTruffle, ItemID.CosmicCarKey, ItemID.WitchBroom, ItemID.MinecartMech
            };
            foreach (int id in manualBanned) GlobalBannedItems.Add(id);

            for (int i = 1; i < ItemID.Count; i++)
            {
                Item sample = new Item();
                try { sample.SetDefaults(i); }
                catch { continue; }

                if (string.IsNullOrEmpty(sample.Name) || sample.type <= 0) continue;

                // Ban Boss Bags, Trophies, Relics, & Master/Expert exclusive drops
                if (ItemID.Sets.BossBag[i] || sample.rare == -13 || sample.Name.Contains("Trophy") ||
                    sample.Name.Contains("Relic") || sample.Name.Contains("Treasure Bag"))
                {
                    GlobalBannedItems.Add(i);
                    continue;
                }

                if (GlobalBannedItems.Contains(i)) continue;

                if (sample.rare >= 4 || IsHardmodeMaterial(i))
                {
                    HardmodeItems.Add(i);
                }

                // Filter ketat SurfaceGeneralPool:
                // 1. Bukan item Hardmode (rare < 4 & bukan HardmodeMaterial seperti Vial of Venom)
                // 2. Bukan item eksklusif bioma, Dungeon, Temple, atau Underworld
                // 3. Bukan furnitur/dekorasi/lampu/pintu (tileFrameImportant)
                if (sample.rare < 4 && !HardmodeItems.Contains(i) && !IsBiomeExclusive(i) &&
                    !DungeonPostPlanteraLoot.Contains(i) && !TempleLoot.Contains(i) &&
                    !IsDungeonOrLateProgressionItem(sample.Name))
                {
                    if (sample.createTile >= 0 && Main.tileFrameImportant[sample.createTile])
                        continue;

                    SurfaceGeneralPool.Add(i);
                }
            }

            SurfaceGeneralPool.Add(ItemID.DemoniteOre);
            SurfaceGeneralPool.Add(ItemID.CrimtaneOre);
            SurfaceGeneralPool.Add(ItemID.Granite);
            SurfaceGeneralPool.Add(ItemID.Marble);
        }

        private bool IsDungeonOrLateProgressionItem(string name)
        {
            return name.Contains("Dungeon") || name.Contains("Lihzahrd") ||
                   name.Contains("Obsidian") || name.Contains("Hellstone") ||
                   name.Contains("Venom") || name.Contains("Chlorophyte") ||
                   name.Contains("Spectre") || name.Contains("Shroomite");
        }

        private bool IsHardmodeMaterial(int id)
        {
            return id == ItemID.CobaltOre || id == ItemID.PalladiumOre || id == ItemID.MythrilOre ||
                   id == ItemID.OrichalcumOre || id == ItemID.AdamantiteOre || id == ItemID.TitaniumOre ||
                   id == ItemID.SoulofLight || id == ItemID.SoulofNight || id == ItemID.SoulofFlight ||
                   id == ItemID.PixieDust || id == ItemID.UnicornHorn || id == ItemID.CrystalShard ||
                   id == ItemID.CursedFlame || id == ItemID.Ichor || id == ItemID.TruffleWorm ||
                   id == ItemID.MushroomSpear || id == ItemID.Hammush || id == ItemID.QueenSlimeCrystal ||
                   id == ItemID.EmpressButterfly || id == ItemID.VialofVenom ||
                   id == ItemID.HerculesBeetle || id == ItemID.PygmyNecklace ||
                   HallowLoot.Contains(id) || DungeonPostPlanteraLoot.Contains(id) || TempleLoot.Contains(id);
        }

        private bool IsBiomeExclusive(int id)
        {
            return MushroomLoot.Contains(id) || OceanLoot.Contains(id) || JungleLoot.Contains(id) ||
                   DesertLoot.Contains(id) || SnowLoot.Contains(id) || CorruptLoot.Contains(id) ||
                   CrimsonLoot.Contains(id) || HallowLoot.Contains(id) || SkyAndAzureLoot.Contains(id) ||
                   DungeonPrePlanteraLoot.Contains(id) || ShadowChestLoot.Contains(id) ||
                   TempleLoot.Contains(id) || UnderworldLoot.Contains(id);
        }

        private TSPlayer FindFisherFromBobber(Vector2 itemPos)
        {
            for (int p = 0; p < Main.maxProjectiles; p++)
            {
                Projectile proj = Main.projectile[p];
                if (proj != null && proj.active && proj.bobber)
                {
                    if (Vector2.Distance(proj.Center, itemPos) < 90f)
                    {
                        int owner = proj.owner;
                        if (owner >= 0 && owner < TShock.Players.Length)
                        {
                            TSPlayer tsPlayer = TShock.Players[owner];
                            if (tsPlayer != null && tsPlayer.Active && tsPlayer.TPlayer.HeldItem.fishingPole > 0)
                            {
                                return tsPlayer;
                            }
                        }
                    }
                }
            }
            return null;
        }

        private bool IsPureSolidBlock(Item sample)
        {
            int tileId = sample.createTile;
            if (tileId < 0 || tileId >= Main.tileSolid.Length) return false;

            return Main.tileSolid[tileId] &&
                   !Main.tileSolidTop[tileId] &&
                   !Main.tileFrameImportant[tileId];
        }

        private void CheckNewFishingItems()
        {
            for (int i = 0; i < Main.maxItems; i++)
            {
                WorldItem wItem = Main.item[i];
                if (wItem == null || !wItem.active || wItem.type <= 0)
                {
                    processedItemIndices.Remove(i);
                    continue;
                }

                if (processedItemIndices.Contains(i) || wItem.beingGrabbed) continue;

                if (wItem.timeSinceItemSpawned <= 3)
                {
                    processedItemIndices.Add(i);

                    TSPlayer fisher = FindFisherFromBobber(wItem.Center);
                    if (fisher == null) continue;

                    int originalType = wItem.type;

                    if (IsCrate(originalType))
                    {
                        ProcessCrateRewards(fisher, originalType);
                        continue;
                    }

                    int newItemID = RollEnhancedLoot(fisher);
                    if (newItemID > 0)
                    {
                        if (GlobalBannedItems.Contains(newItemID) && newItemID != ItemID.Hellforge)
                        {
                            newItemID = ItemID.Bass;
                        }
                        if (!Main.hardMode && HardmodeItems.Contains(newItemID))
                        {
                            newItemID = ItemID.WoodenCrate;
                        }

                        Item sample = new Item();
                        sample.SetDefaults(newItemID);

                        int dropAmount = IsPureSolidBlock(sample) ? 10 : 1;

                        Vector2 dropPos = wItem.position;
                        Vector2 dropVel = wItem.velocity;

                        if (!RemoveWorldItem(wItem)) continue;
                        TSPlayer.All.SendData(PacketTypes.ItemDrop, "", i);

                        int newIndex = Item.NewItem(NPC.GetBossSpawnSource(0),
                            (int)dropPos.X, (int)dropPos.Y, 16, 16, newItemID, dropAmount, true);

                        if (newIndex >= 0 && newIndex < Main.maxItems)
                        {
                            Main.item[newIndex].velocity = dropVel;
                            processedItemIndices.Add(newIndex);
                            TSPlayer.All.SendData(PacketTypes.ItemDrop, "", newIndex);
                        }
                    }
                }
                else
                {
                    processedItemIndices.Add(i);
                }
            }
        }

        private bool RemoveWorldItem(WorldItem w)
        {
            try
            {
                Type t = w.GetType();
                BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

                MethodInfo m = t.GetMethod("TurnToAir", flags, null, Type.EmptyTypes, null);
                if (m != null) { m.Invoke(w, null); return true; }

                m = t.GetMethod("TurnToAir", flags, null, new[] { typeof(bool) }, null);
                if (m != null) { m.Invoke(w, new object[] { false }); return true; }

                PropertyInfo prop = t.GetProperty("active", flags);
                if (prop != null && prop.GetSetMethod(true) != null) { prop.SetValue(w, false); return true; }

                FieldInfo field = t.GetField("active", flags);
                if (field != null) { field.SetValue(w, false); return true; }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError("[EnhancedFishing] Gagal hapus item: " + ex.Message);
            }
            return false;
        }

        private bool IsCrate(int itemID)
        {
            return itemID == ItemID.WoodenCrate || itemID == ItemID.WoodenCrateHard ||
                   itemID == ItemID.IronCrate || itemID == ItemID.IronCrateHard ||
                   itemID == ItemID.GoldenCrate || itemID == ItemID.GoldenCrateHard;
        }

        private void ProcessCrateRewards(TSPlayer player, int crateID)
        {
            int amount = 0;
            bool isGolden = false;

            if (crateID == ItemID.WoodenCrate || crateID == ItemID.WoodenCrateHard) amount = 50;
            else if (crateID == ItemID.IronCrate || crateID == ItemID.IronCrateHard) amount = 250;
            else if (crateID == ItemID.GoldenCrate || crateID == ItemID.GoldenCrateHard)
            {
                amount = 400;
                isGolden = true;
            }

            if (!Main.hardMode && NPC.downedBoss2 && amount > 0)
            {
                int[] brickTypes = { ItemID.BlueBrick, ItemID.GreenBrick, ItemID.PinkBrick };
                int chosenBrick = brickTypes[Rand.Next(brickTypes.Length)];
                player.GiveItem(chosenBrick, amount);
                player.SendInfoMessage($"[Skyblock Crate] +{amount} Dungeon Bricks!");
            }

            if (NPC.downedPlantBoss && amount > 0)
            {
                player.GiveItem(ItemID.LihzahrdBrick, amount);
                player.SendInfoMessage($"[Skyblock Crate] +{amount} Lihzahrd Bricks!");
            }

            if (isGolden && !Main.hardMode)
            {
                if (NPC.downedBoss1 && Rand.Next(100) < 35)
                {
                    int altarID = WorldGen.crimson ? ItemID.CrimsonAltar : ItemID.DemonAltar;
                    player.GiveItem(altarID, 1);
                    player.SendSuccessMessage("[Skyblock Golden Crate] Mendapatkan Altar!");
                }

                if (NPC.downedBoss3 && Rand.Next(100) < 35)
                {
                    player.GiveItem(ItemID.Hellforge, 1);
                    player.SendSuccessMessage("[Skyblock Golden Crate] Mendapatkan Hellforge!");
                }
            }

            if (isGolden && NPC.downedPlantBoss)
            {
                if (Rand.Next(100) < 35)
                {
                    player.GiveItem(ItemID.LihzahrdAltar, 1);
                    player.SendSuccessMessage("[Skyblock Golden Crate] Mendapatkan Lihzahrd Altar!");
                }
            }
        }

        private int RollEnhancedLoot(TSPlayer tsPlayer)
        {
            Player p = tsPlayer.TPlayer;

            if (NPC.downedPlantBoss && CountNearbyTempleBlocks(p) >= 150)
                return GetValidItemFromPool(TempleLoot);

            if (CountNearbyDungeonBlocks(p) >= 150)
            {
                List<int> dungeonPool = new List<int>(DungeonPrePlanteraLoot);
                if (NPC.downedPlantBoss) dungeonPool.AddRange(DungeonPostPlanteraLoot);
                return GetValidItemFromPool(dungeonPool);
            }

            if (p.ZoneGlowshroom) return GetValidItemFromPool(MushroomLoot);
            if (p.ZoneSkyHeight) return GetValidItemFromPool(SkyAndAzureLoot);

            if (p.ZoneHallow && Main.hardMode)
            {
                List<int> currentHallowPool = new List<int>(HallowLoot);
                if (NPC.downedPlantBoss) currentHallowPool.Add(ItemID.EmpressButterfly);
                return GetValidItemFromPool(currentHallowPool);
            }

            if (p.ZoneJungle) return GetValidItemFromPool(JungleLoot);
            if (p.ZoneDesert) return GetValidItemFromPool(DesertLoot);
            if (p.ZoneSnow) return GetValidItemFromPool(SnowLoot);
            if (p.ZoneCorrupt) return GetValidItemFromPool(CorruptLoot);
            if (p.ZoneCrimson) return GetValidItemFromPool(CrimsonLoot);
            if (p.ZoneBeach) return GetValidItemFromPool(OceanLoot);

            int roll = Rand.Next(100);

            // Peluang Underworld dari Surface: 3% sebelum Evil Boss kalah, naik jadi 15% setelah Evil Boss kalah
            int underworldChance = NPC.downedBoss2 ? 15 : 3;
            if (roll < underworldChance)
            {
                if (NPC.downedBoss3 && Rand.Next(100) < 10) return ItemID.Hellforge;
                return GetValidItemFromPool(UnderworldLoot);
            }

            // 10% Peluang isi Shadow Chest setelah Skeletron kalah
            if (roll >= 15 && roll < 25 && NPC.downedBoss3)
                return GetValidItemFromPool(ShadowChestLoot);

            // 3% Peluang langsung memancing Hellforge setelah Skeletron kalah
            if (roll >= 25 && roll < 28 && NPC.downedBoss3)
                return ItemID.Hellforge;

            return GetValidItemFromPool(SurfaceGeneralPool);
        }

        private int GetValidItemFromPool(List<int> pool)
        {
            if (pool == null || pool.Count == 0) return ItemID.Bass;

            for (int attempt = 0; attempt < 20; attempt++)
            {
                int candidate = pool[Rand.Next(pool.Count)];
                if (GlobalBannedItems.Contains(candidate)) continue;
                if (!Main.hardMode && HardmodeItems.Contains(candidate)) continue;
                return candidate;
            }
            return ItemID.WoodenCrate;
        }

        private int CountNearbyDungeonBlocks(Player player)
        {
            int centerX = (int)(player.Center.X / 16f);
            int centerY = (int)(player.Center.Y / 16f);
            int count = 0;

            for (int x = centerX - 15; x <= centerX + 15; x++)
            {
                for (int y = centerY - 15; y <= centerY + 15; y++)
                {
                    if (!WorldGen.InWorld(x, y)) continue;
                    ITile tile = Main.tile[x, y];
                    if (tile != null && tile.active())
                    {
                        ushort type = tile.type;
                        if (type == 41 || type == 43 || type == 44 || type == 677 || type == 678 || type == 679)
                        {
                            count++;
                            if (count >= 150) return count;
                        }
                    }
                }
            }
            return count;
        }

        private int CountNearbyTempleBlocks(Player player)
        {
            int centerX = (int)(player.Center.X / 16f);
            int centerY = (int)(player.Center.Y / 16f);
            int count = 0;

            for (int x = centerX - 15; x <= centerX + 15; x++)
            {
                for (int y = centerY - 15; y <= centerY + 15; y++)
                {
                    if (!WorldGen.InWorld(x, y)) continue;
                    ITile tile = Main.tile[x, y];
                    if (tile != null && tile.active() && tile.type == TileID.LihzahrdBrick)
                    {
                        count++;
                        if (count >= 150) return count;
                    }
                }
            }
            return count;
        }

        private void OnGameUpdate(EventArgs args)
        {
            if (!poolsBuilt) return;

            CheckNewFishingItems();

            npcCheckTimer++;
            if (npcCheckTimer < 300) return;
            npcCheckTimer = 0;

            if (NPC.downedBoss3)
            {
                NPC.savedMech = true;
                EnsureTownNPCSpawned(NPCID.Mechanic);
            }

            if (NPC.downedGoblins)
            {
                NPC.savedGoblin = true;
                EnsureTownNPCSpawned(NPCID.GoblinTinkerer);
            }

            if (Main.hardMode)
            {
                NPC.savedWizard = true;
                NPC.savedTaxCollector = true;
                EnsureTownNPCSpawned(NPCID.Wizard);
                EnsureTownNPCSpawned(NPCID.TaxCollector);
            }

            if (CountActiveTownNPCs() >= 5)
            {
                NPC.savedStylist = true;
                EnsureTownNPCSpawned(NPCID.Stylist);
            }

            if (DoesDesertExistInWorld())
            {
                NPC.savedGolfer = true;
                EnsureTownNPCSpawned(NPCID.Golfer);
            }
        }

        private void EnsureTownNPCSpawned(int npcType)
        {
            if (NPC.AnyNPCs(npcType)) return;

            int spawnX = Main.spawnTileX * 16;
            int spawnY = Main.spawnTileY * 16;
            int npcIndex = NPC.NewNPC(NPC.GetBossSpawnSource(0), spawnX, spawnY, npcType);
            if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
            {
                TSPlayer.All.SendData(PacketTypes.NpcUpdate, "", npcIndex);
            }
        }

        private int CountActiveTownNPCs()
        {
            int count = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i] != null && Main.npc[i].active && Main.npc[i].townNPC)
                {
                    count++;
                }
            }
            return count;
        }

        private bool DoesDesertExistInWorld()
        {
            foreach (TSPlayer p in TShock.Players)
            {
                if (p != null && p.Active && p.TPlayer.ZoneDesert) return true;
            }
            return Main.SceneMetrics.SandTileCount >= 1000;
        }
    }
}
