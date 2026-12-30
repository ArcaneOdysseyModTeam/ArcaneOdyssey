using ArcaneOdyssey.Biomes;
using ArcaneOdyssey.Buffs.Base;
using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Items.Debug;
using ArcaneOdyssey.Projectiles;
using ArcaneOdyssey.Projectiles.Base;
using System;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader.IO;


namespace ArcaneOdyssey.GlobalTypes
{
	public partial class AOProjectile : GlobalProjectile, IImbuable
	{
		public float ApplySpeed(float value, bool flipfloat = false)
		{
			if (BenifitsFromScrollStats.HasValue)
			{
				if (BenifitsFromScrollStats.Value)
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ScrollSpeed;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSpeed;
						}
						else
						{
							value *= Imbue.ScrollSpeed.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSpeed.FlipFloat();
						}
					}
				}
				else
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ImbueSpeed;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSpeed;
						}
						else
						{
							value *= Imbue.ImbueSpeed.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSpeed.FlipFloat();
						}
					}
				}
			}
			return value;
		}

		public float ApplySize(float value, bool flipfloat = false)
		{
			value *= Main.player[thisProjectile?.owner ?? 255]?.ArcaneOdyssey()?.SizeMulti ?? 1f;
			if (BenifitsFromScrollStats.HasValue)
			{
				if (BenifitsFromScrollStats.Value)
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ScrollSize;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize;
						}
						else
						{
							value *= Imbue.ScrollSize.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize.FlipFloat();
						}
					}
				}
				else
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ImbueSize;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize;
						}
						else
						{
							value *= Imbue.ImbueSize.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize.FlipFloat();
						}
					}
				}
			}
			return value;
		}

		public float ApplyKnockback(float value, bool flipfloat = false)
		{
			if (BenifitsFromScrollStats.HasValue)
			{
				if (!flipfloat)
				{
					if (Imbue is not null)
					{
						value *= ImbueID.Sets.KBMulti[Imbue.ID];
						if (SecondImbue is not null)
							value *= ImbueID.Sets.KBMulti[SecondImbue.ID];
					}
				}
				else
				{
					if (Imbue is not null)
					{
						value *= 1f / ImbueID.Sets.KBMulti[Imbue.ID];
						if (SecondImbue is not null)
							value *= 1f / ImbueID.Sets.KBMulti[SecondImbue.ID];
					}
				}
				if (BenifitsFromScrollStats.Value)
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ScrollSize * Imbue.ScrollSize;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize * SecondImbue.ImbueSize;
						}
						else
						{
							value *= Imbue.ScrollSize.FlipFloat() * Imbue.ScrollSize.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize.FlipFloat() * SecondImbue.ImbueSize.FlipFloat();
						}
					}
				}
				else
				{
					if (Imbue is not null)
					{
						if (!flipfloat)
						{
							value *= Imbue.ImbueSize * Imbue.ImbueSize;
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize * SecondImbue.ImbueSize;
						}
						else
						{
							value *= Imbue.ImbueSize.FlipFloat();
							if (SecondImbue is not null)
								value *= SecondImbue.ImbueSize.FlipFloat() * SecondImbue.ImbueSize.FlipFloat();
						}
					}
				}
			}
			return value;
		}

		public bool? BenifitsFromScrollStats
		{
			get
			{
				if (thisProjectile is not null)
				{
					if (OriginWeaponType == WeaponType.Artisinal && Imbue is not WarriorSigil)
						return null;
					if (thisProjectile.ModProjectile is null or BaseProjectile || ArcaneOdysseyConfig.Instance.AffectsOtherMods)
						return thisProjectile.ModProjectile is IStrengthTechnique or IMagicSpell or ISpiritProjectile or Circle or MobilityCircle || OriginWeaponType != WeaponType.Normal;
				}
				return null;
			}
		}

		public override void SetDefaults(Projectile projectile)
		{
			thisProjectile = projectile;
			if (ArcaneOdysseyMod.Sets.excludedProjectile[projectile.type])
			{
				CanBeAffected = false;
			}
		}

		public override bool InstancePerEntity => true;

		public Imbuable Imbue { get; set; }
		public Imbuable SecondImbue { get; set; }
		public Projectile thisProjectile = null;

		public WeaponType OriginWeaponType;

		private bool _canImbue = true;
		public bool CanBeAffected
		{
			get
			{
				if (thisProjectile is not null && thisProjectile.ModProjectile is PlayerProjectile proj)
				{
					return proj.CanHaveImbue;
				}
				return _canImbue;
			}
			set => _canImbue = value;
		}

		public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write(Imbue?.Type ?? ItemID.None);
			Imbue?.NetSend(binaryWriter);
			binaryWriter.Write(SecondImbue?.Type ?? ItemID.None);
			SecondImbue?.NetSend(binaryWriter);
			if (ArcaneOdysseyConfig.Instance.SyncProjectileSizes)
			{
				binaryWriter.Write(projectile.scale);
				binaryWriter.Write(projectile.Size);
			}
			SendEvenMoreAI(projectile, bitWriter, binaryWriter);
		}

		public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
		{
			Imbue = AOUtils.Safe<Imbuable>(ModContent.GetModItem(binaryReader.ReadInt32()));
			Imbue?.NetReceive(binaryReader);
			SecondImbue = AOUtils.Safe<Imbuable>(ModContent.GetModItem(binaryReader.ReadInt32()));
			SecondImbue?.NetReceive(binaryReader);
			if (ArcaneOdysseyConfig.Instance.SyncProjectileSizes)
			{
				projectile.scale = binaryReader.ReadSingle();
				projectile.Size = binaryReader.ReadVector2();
			}
			ReceiveEvenMoreAI(projectile, bitReader, binaryReader);
		}

		public bool? Cold;

		public override void OnKill(Projectile projectile, int timeLeft)
		{
			thisProjectile = projectile;
			Death(projectile, timeLeft);
			if (!CanBeAffected)
				return;
			if (!Main.dedServ)
			{
				if (Imbuable.PreEffects(projectile))
				{
					Imbue?.KillEffects(projectile.Hitbox, projectile);
					SecondImbue?.KillEffects(projectile.Hitbox, projectile);
				}
			}
			if (projectile.owner == Main.myPlayer && !ArcaneOdysseyMod.Sets.imbueEffect[projectile.type])
			{
				Imbue?.Gimmick?.KillEffects(projectile);
				SecondImbue?.Gimmick?.KillEffects(projectile);
			}
		}

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
		{
			thisProjectile = projectile;
			if (!CanBeAffected)
				return;

			Imbue?.Gimmick?.ModifyHitNPC(projectile, target, ref modifiers);
			SecondImbue?.Gimmick?.ModifyHitNPC(projectile, target, ref modifiers);

			if (projectile.ModProjectile is PlayerProjectile proj)
			{
				if (proj.ProjectileDebuff.HasValue) // is done here instead of under AOPlayerProjectile to have damage calculation done in the correct order
				{
					target.AddBuff(proj.ProjectileDebuff.Value.debuffID, proj.ProjectileDebuff.Value.debuffDuration);
				}

				if (proj.HitSound.HasValue)
				{
					SoundEngine.PlaySound(proj.HitSound.Value, target.position);
				}
			}

			modifiers = AOUtils.CalculateImbueDamage(Imbue, target, modifiers);
			modifiers = AOUtils.CalculateImbueDamage(SecondImbue, target, modifiers);
		}

		public Item sourceItem = null;

		public override void OnSpawn(Projectile projectile, IEntitySource source)
		{
			thisProjectile = projectile;
			Spawn(projectile, source);
			if (!CanBeAffected || projectile.hostile || projectile.owner == 255 || !projectile.active || projectile.npcProj || projectile.trap)
				return;

			if (source is EntitySource_ItemUse { Item: Item weap })
			{
				OriginWeaponType = ArcaneOdysseyMod.Sets.weaponType[weap.type];
				sourceItem = weap;
			}
			else if (source is EntitySource_Parent { Entity: Item sourcething })
			{
				OriginWeaponType = ArcaneOdysseyMod.Sets.weaponType[sourcething.type];
				sourceItem = sourcething;
			}

			if (AOUtils.ImbueClassCheck(projectile))
			{
				if (source is EntitySource_Parent { Entity: Projectile proj })
				{
					if (proj.ArcaneOdyssey() is not null)
					{
						Imbue ??= proj.ArcaneOdyssey().Imbue;
						SecondImbue ??= proj.ArcaneOdyssey().SecondImbue;
						Cold ??= proj.ArcaneOdyssey().Cold;
						OriginWeaponType = proj.ArcaneOdyssey().OriginWeaponType;
					}
				}
				else if (source is EntitySource_OnHit { Entity: Projectile proj2 })
				{
					if (proj2.ArcaneOdyssey() is not null)
					{
						Imbue ??= proj2.ArcaneOdyssey().Imbue;
						SecondImbue ??= proj2.ArcaneOdyssey().SecondImbue;
						Cold ??= proj2.ArcaneOdyssey().Cold;
						OriginWeaponType = proj2.ArcaneOdyssey().OriginWeaponType;
					}
				}
				else if (source is EntitySource_OnHit { Entity: Item item1 })
				{
					if (item1.ModItem is Imbuable relic)
					{
						Imbue ??= relic;
						SecondImbue ??= relic.Imbue;
						Cold = ArcaneOdysseyMod.Sets.cold[relic.Type];
					}
					else if (item1.TryGetGlobalItem<AOItem>(out var aOItem))
					{
						Imbue ??= aOItem.Imbue;
						SecondImbue ??= aOItem.SecondImbue;
					}
					Cold ??= ArcaneOdysseyMod.Sets.cold[item1.type];
				}
				else if (source is EntitySource_ItemUse { Item: Item sourceitem })
				{
					if (sourceitem.ModItem is Imbuable relic)
					{
						Imbue ??= relic;
						SecondImbue ??= relic.Imbue;
						Cold = ArcaneOdysseyMod.Sets.cold[relic.Type];
					}
					else if (sourceitem.TryGetGlobalItem<AOItem>(out var aOItem))
					{
						Imbue ??= aOItem.Imbue;
						SecondImbue ??= aOItem.SecondImbue;
					}
					Cold ??= ArcaneOdysseyMod.Sets.cold[sourceitem.type];
				}
				else if (source is EntitySource_Parent { Entity: Player player })
				{
					Imbue ??= player.ArcaneOdyssey().Imbue;
					if (player.TryGetSecondImbue(Imbue, out var second))
						SecondImbue ??= second;
				}

				if (Imbue is not null && Cold.HasValue && ArcaneOdysseyMod.Sets.cold[Imbue.Type].HasValue && (Cold.Value != ArcaneOdysseyMod.Sets.cold[Imbue.Type].Value))
				{
					Imbue = SteamImbue.Create(Imbue);
				}

				if (Imbue is not null && Imbue.Imbue is not null && ArcaneOdysseyMod.Sets.cold[Imbue.Type].HasValue && ArcaneOdysseyMod.Sets.cold[Imbue.Type].HasValue && (ArcaneOdysseyMod.Sets.cold[Imbue.Type].Value != ArcaneOdysseyMod.Sets.cold[Imbue.Type].Value))
				{
					Imbue.Imbue = SteamImbue.Create(Imbue);
				}

				if (Imbuable.PreEffects(projectile))
				{
					Imbue?.SpawningEffects(projectile.Hitbox, projectile.velocity);
					SecondImbue?.SpawningEffects(projectile.Hitbox, projectile.velocity);
				}

				if (projectile.owner == Main.myPlayer)
				{
					Imbue?.Gimmick?.SpawningEffects(projectile);
					SecondImbue?.Gimmick?.SpawningEffects(projectile);
				}
			}

			var mult = ApplySize(1f);

			if (source is EntitySource_ItemUse { Item: Item item })
			{
				if (projectile.TryGetOwner(out var player) && player.HasSigil())
				{
					ArcaneOdysseyMod.Sets.SigilEffect[item.type]?.ModifyWeaponSize(player, item, ref mult);
				}
			}

			if (projectile.ModProjectile is null or BaseProjectile || ArcaneOdysseyConfig.Instance.AffectsOtherMods)
			{
				projectile.Hitbox = projectile.Hitbox.Scaled(mult);
				projectile.scale *= mult;
			}
		}

		public override bool PreAI(Projectile projectile)
		{
			thisProjectile = projectile;
			return true;
		}

		public override void AI(Projectile projectile)
		{
			thisProjectile = projectile;
			Update(projectile);
			if (!CanBeAffected)
				return;
			if (Imbue is not null && Imbuable.PreEffects(projectile))
			{
				Imbue.LingeringEffects(projectile.Hitbox, projectile.velocity, projectile);
			}
			if (SecondImbue is not null && Imbuable.PreEffects(projectile))
			{
				SecondImbue.LingeringEffects(projectile.Hitbox, projectile.velocity, projectile);
			}
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
		{
			thisProjectile = projectile;

			if (projectile.TryGetOwner(out var player))
			{
				if (player.meleeEnchant == GelBuff.meleeEnchantID && !(projectile.noEnchantments || projectile.noEnchantmentVisuals) && (projectile.DamageType.CountsAsClass(DamageClass.Melee) || projectile.DamageType == DamageClass.SummonMeleeSpeed))
				{
					if (player.ArcaneOdyssey().GelDebuff != 0)
						target.AddBuff(player.ArcaneOdyssey().GelDebuff, 60 * Main.rand.Next(5, 10));
				}

				if (player.ArcaneOdyssey().BloodDisease != 0 && !projectile.noEnchantments)
				{
					target.AddBuff(player.ArcaneOdyssey().BloodDisease, 60 * Main.rand.Next(4, 10));
				}
			}

			if (!CanBeAffected)
				return;

			Imbue?.Gimmick?.OnHitNPC(projectile, target, hit, damageDone);
			SecondImbue?.Gimmick?.OnHitNPC(projectile, target, hit, damageDone);

			if (projectile.TryGetOwner(out var owner))
			{
				if (sourceItem is not null && owner.HasSigil())
				{
					ArcaneOdysseyMod.Sets.SigilEffect[sourceItem.type]?.OnHit(owner, projectile, target, damageDone);
				}

				if (Imbue is SpiritEnergy)
				{
					if (!target.immortal)
						owner.ArcaneOdyssey()?.TrySpiritLifesteal(Math.Min(projectile.originalDamage, projectile.damage), projectile.ModProjectile is not ISpiritProjectile);
				}
			}
		}

		public override void Load()
		{
			On_Projectile.Damage_GetHitbox += DrawDebugHitboxes;
			On_Projectile.Kill += DontKillPiercingShot;
			On_Projectile.EmitEnchantmentVisualsAt += GelEffects;
		}

		private static void GelEffects(On_Projectile.orig_EmitEnchantmentVisualsAt orig, Projectile self, Vector2 boxPosition, int boxWidth, int boxHeight)
		{
			if (!Main.dedServ && self.TryGetOwner(out var player) && player.meleeEnchant == GelBuff.meleeEnchantID)
			{
				if (!self.noEnchantments && (self.DamageType.CountsAsClass(DamageClass.Melee) || ProjectileID.Sets.IsAWhip[self.type]))
				{
					player.ArcaneOdyssey()?.Gel?.Effects(boxPosition.ToRectangle(boxWidth, boxHeight));
				}
			}
			orig(self, boxPosition, boxWidth, boxHeight);
		}

		private static Rectangle DrawDebugHitboxes(On_Projectile.orig_Damage_GetHitbox orig, Projectile self)
		{
			var box = orig(self);
			if (Main.LocalPlayer.HasTypeInInventory<TesterGoggles>())
			{
				Dust.DrawDebugBox(box);
			}
			return box;
		}
	}

	public class AntiArenaCheese : GlobalProjectile
	{
		public override void Load()
		{
			On_Projectile.CanExplodeTile += EliusTileCheck;
			On_Projectile.ShouldWallExplode += EliusWallCheck;
			On_Player.DropTombstone += EliusArenaNoTombstones;
		}

		public override bool? CanUseGrapple(int type, Player player)
		{
			if (AOUtils.InAOSubworld)
				return false;
			return base.CanUseGrapple(type, player);
		}

		private static void EliusArenaNoTombstones(On_Player.orig_DropTombstone orig, Player self, long coinsOwned, NetworkText deathText, int hitDirection)
		{
			if (self.Hitbox.Intersects(EliusArenaLoader.eliusArena.ToWorldRect()) || AOUtils.InAOSubworld)
			{
				return;
			}

			orig(self, coinsOwned, deathText, hitDirection);
		}

		public override bool? CanCutTiles(Projectile projectile)
		{
			if (AOUtils.InAOSubworld)
			{
				// maybe add pots exception here later?
				return false;
			}
			return base.CanCutTiles(projectile);
		}

		private static bool EliusWallCheck(On_Projectile.orig_ShouldWallExplode orig, Projectile self, Vector2 compareSpot, int radius, int minI, int maxI, int minJ, int maxJ)
		{
			if (orig(self, compareSpot, radius, minI, maxI, minJ, maxJ) && !EliusArenaLoader.eliusArena.Intersects(Utils.CenteredRectangle(compareSpot.ToTileCoordinates().ToVector2(), new(radius))))
			{
				return !AOUtils.InAOSubworld;
			}
			return false;
		}

		private static bool EliusTileCheck(On_Projectile.orig_CanExplodeTile orig, Projectile self, int x, int y)
		{
			if (orig(self, x, y) && !EliusArenaLoader.eliusArena.Contains(x, y))
			{
				return !AOUtils.InAOSubworld;
			}
			return false;
		}

		public override void Unload()
		{
			On_Projectile.CanExplodeTile -= EliusTileCheck;
			On_Projectile.ShouldWallExplode -= EliusWallCheck;
			On_Player.DropTombstone -= EliusArenaNoTombstones;
		}
	}
}
