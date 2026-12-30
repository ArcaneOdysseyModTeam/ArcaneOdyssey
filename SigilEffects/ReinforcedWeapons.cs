using ArcaneOdyssey.SigilEffects.Base;
using System;

namespace ArcaneOdyssey.SigilEffects
{
	public class ReinforcedWeapons : SigilEffect
	{
		public override void SetStaticDefaults()
		{
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumDrill] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumPickaxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumRepeater] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumSword] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumTrident] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumWaraxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.TitaniumChainsaw] = this;

			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumDrill] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumHalberd] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumPickaxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumRepeater] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumSword] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumWaraxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.OrichalcumChainsaw] = this;

			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumDrill] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumPickaxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumPike] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumRepeater] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumSword] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumWaraxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.PalladiumChainsaw] = this;

			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteClaymore] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteDrill] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteGreataxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteJackhammer] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophytePartisan] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophytePickaxe] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteSaber] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteShotbow] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteWarhammer] = this;
			ArcaneOdysseyMod.Sets.SigilEffect[ItemID.ChlorophyteChainsaw] = this;
		}

		public override void Load()
		{
			On_Player.OnHit_Inner += HitEffects;
		}

		private static void HitEffects(On_Player.orig_OnHit_Inner orig, Player player, float x, float y, Entity target)
		{
			orig(player, x, y, target);

			if (!player.HasSigil())
				return;

			void SpawnShards()
			{
				if (!player.onHitTitaniumStorm)
				{
					if (player.titaniumStormCooldown <= 0)
					{
						player.titaniumStormCooldown = 10;
						player.AddBuff(BuffID.TitaniumStorm, 300);
						if (player.ownedProjectileCounts[ProjectileID.TitaniumStormShard] < 5)
						{
							player.ownedProjectileCounts[ProjectileID.TitaniumStormShard]++;
							// why does vanilla make it be an unholy arrow lol
							Projectile.NewProjectile(player.GetProjectileSource_OnHit(target, 4), player.Center, Vector2.Zero, ProjectileID.TitaniumStormShard, 40, 10f, player.whoAmI);
						}
					}
				}
				else
				{
					player.AddBuff(BuffID.TitaniumStorm, 900);
				}
			}

			void SpawnPetals()
			{
				if (player.onHitPetal)
				{
					player.petalTimer = 10; // not much else i can do here
				}
				else if (player.petalTimer == 0)
				{
					// copied vanilla code
					player.petalTimer = 20;
					_ = player.position;
					_ = player.width / 2;
					int dir = player.direction;
					float spawnX = Main.screenPosition.X;
					if (dir < 0)
					{
						spawnX += (float)Main.screenWidth;
					}
					float spawnY = Main.screenPosition.Y;
					spawnY += (float)Main.rand.Next(Main.screenHeight);
					Vector2 vector2 = new(spawnX, spawnY);
					float speedX = x - vector2.X;
					float speedY = y - vector2.Y;
					speedX += (float)Main.rand.Next(-50, 51) * 0.1f;
					speedY += (float)Main.rand.Next(-50, 51) * 0.1f;
					float num5 = (float)Math.Sqrt(speedX * speedX + speedY * speedY);
					num5 = 24f / num5;
					speedX *= num5;
					speedY *= num5;
					Projectile.NewProjectile(player.GetProjectileSource_OnHit(target, 5), spawnX, spawnY, speedX, speedY, ProjectileID.FlowerPetal, 36 / 2, 0f, player.whoAmI);
				}
			}

			void RapidHealing()
			{
				player.AddBuff(BuffID.RapidHealing, player.onHitRegen ? 450 : 150);
			}

			void Crystal()
			{
				if (player.crystalLeaf)
				{
					player.petalTimer /= 2;
					player.crystalLeafCooldown /= 2;
				}
				else if (player.petalTimer <= 0)
				{
					player.petalTimer = 50;
					Projectile.NewProjectile(player.GetProjectileSource_SetBonus(6), player.Center, player.SafeDirectionTo(new Vector2(x, y)) * 10f, ProjectileID.CrystalLeafShot, Player.crystalLeafDamage / 2, Player.crystalLeafKB / 2f, player.whoAmI);
					//player.crystalLeaf = true;
					//Projectile.NewProjectile(player.GetProjectileSource_SetBonus(6), player.Center - (Vector2.UnitY * 30f), Vector2.Zero, ProjectileID.CrystalLeaf, 0, 0, player.whoAmI);
				}
			}

			switch (player.PlayerItem().type)
			{
				case ItemID.TitaniumDrill:
				case ItemID.TitaniumPickaxe:
				case ItemID.TitaniumRepeater:
				case ItemID.TitaniumSword:
				case ItemID.TitaniumTrident:
				case ItemID.TitaniumWaraxe:
				case ItemID.TitaniumChainsaw:
					SpawnShards();
					break;

				case ItemID.OrichalcumDrill:
				case ItemID.OrichalcumHalberd:
				case ItemID.OrichalcumPickaxe:
				case ItemID.OrichalcumRepeater:
				case ItemID.OrichalcumSword:
				case ItemID.OrichalcumWaraxe:
				case ItemID.OrichalcumChainsaw:
					SpawnPetals();
					break;

				case ItemID.PalladiumDrill:
				case ItemID.PalladiumPickaxe:
				case ItemID.PalladiumPike:
				case ItemID.PalladiumRepeater:
				case ItemID.PalladiumSword:
				case ItemID.PalladiumWaraxe:
				case ItemID.PalladiumChainsaw:
					RapidHealing();
					break;

				case ItemID.ChlorophyteClaymore:
				case ItemID.ChlorophyteDrill:
				case ItemID.ChlorophyteGreataxe:
				case ItemID.ChlorophyteJackhammer:
				case ItemID.ChlorophytePartisan:
				case ItemID.ChlorophytePickaxe:
				case ItemID.ChlorophyteSaber:
				case ItemID.ChlorophyteShotbow:
				case ItemID.ChlorophyteWarhammer:
				case ItemID.ChlorophyteChainsaw:
					Crystal();
					break;
			}
		}
	}
}
