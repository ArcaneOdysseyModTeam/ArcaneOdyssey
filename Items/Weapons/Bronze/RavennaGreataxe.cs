using ArcaneOdyssey.AOPlayers;
using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Items.Materials;
using ArcaneOdyssey.Items.Weapons.Old;
using ArcaneOdyssey.Projectiles.Abilities;
using ReLogic.Utilities;
using Terraria.Audio;
using Terraria.GameContent;


namespace ArcaneOdyssey.Items.Weapons.Bronze
{
	public class RavennaGreataxe : Weapon
	{
		public override int Value => 100;
		public override float Size => 1.025f;
		public override float Speed => .925f;
		public override float Damage => 1.025f;
		public override ItemRarities Rarity => ItemRarities.Uncommon;
		public override ItemTiers WeaponTier => ItemTiers.Average;
		public override Color Motif => Color.Orange;

		public override void SetDefaults()
		{
			base.SetDefaults();
			Item.height = 40;
			Item.height = 40;
			Item.useTurn = true;
			Item.DamageType = DamageClass.Melee;
			Item.axe = 90 / 5;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;
		}
		public override bool TryGetSigilIcon(out Asset<Texture2D> tex)
		{
			tex = BronzeFlintlock.sigilsprite;
			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe().AddIngredient<BronzeBar>(10).AddIngredient<OldGreataxe>().AddTile(TileID.Anvils).Register();
		}

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			ArcaneOdysseyMod.Sets.greataxe[Type] = true;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (player.AltUse())
			{
				var dash = new Devastate(this);
				if (!dash.OnCooldown(player))
				{
					player.ArcaneOdyssey().StartDash(dash, 2, Imbue);
				}
			}
			return null;
		}
	}

	public class Devastate(Weapon axe) : ModDash(axe.Item)
	{
		public override bool FallThrough => false;
		public override bool LocksPlayer => true;
		public override int Cooldown => 300;
		public override float DashSpeed => 15;
		public override int DashMax => 600;
		public override bool Immune => true;
		public override bool ContactDamage => false;
		public override bool OnHit(Player player, NPC target) => false;

		public override int DisplayedCooldownID => ModContent.BuffType<DevastateCooldown>();

		public override void DashEffect(Player player)
		{
			if (player.ItemAnimationEndingOrEnded)
				player.itemAnimation = player.itemTime = 2;

			if (player.ArcaneOdyssey().DashLeft < (DashMax - 30))
			{
				if (!Main.dedServ)
				{
					if (!sound.HasValue || !SoundEngine.TryGetActiveSound(sound.Value, out var activeSound))
					{
						sound = SoundEngine.PlaySound(SoundID.DD2_BookStaffTwisterLoop with { Pitch = .25f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, player.Center);
					}
					else
					{
						activeSound.Position = player.Center;
					}
				}
			}
		}

		public SlotId? sound = null;

		public override bool ExtraCheck(Player player) => !player.wet;

		public override void OnEnd(Player player)
		{
			player.ArcaneOdyssey().timeTillNextMove += 15;
			axe.ActivateAbility(player, false);
			if (!Main.dedServ)
			{
				if (player.whoAmI == Main.myPlayer)
				{
					AOUtils.ShootProjectile(Source.GetSource_ItemUse(player), player.Bottom + new Vector2(TextureAssets.Item[player.PlayerItem().type].Size().Length() * .75f * player.direction, 0), Vector2.Zero, ModContent.ProjectileType<DevastateShockwave>(), Damage * 2, Knockback, player.whoAmI, Imbue, SecondImbue);
				}
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -.25f }, player.Bottom);
			}
			if (sound.HasValue && SoundEngine.TryGetActiveSound(sound.Value, out var activeSound))
			{
				activeSound.Stop();
			}
		}
	}

	public class DevastateCooldown : DisplayedCooldown
	{
		public override string Texture => AOUtils.GetTexture<RavennaGreataxe>();
	}
}
