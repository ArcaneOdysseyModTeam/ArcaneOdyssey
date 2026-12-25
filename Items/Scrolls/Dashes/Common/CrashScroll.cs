using ArcaneOdyssey.AOPlayers;
using ArcaneOdyssey.Dusts;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Base;
using ArcaneOdyssey.Skills.Dashes.Common;
using ReLogic.Utilities;
using Terraria.Audio;


namespace ArcaneOdyssey.Items.Scrolls.Dashes.Common
{
	public class CrashScroll : CommonScroll
	{
		public override bool CanHaveFS => true;

		public override ModSkill Skill => ModContent.GetInstance<CrashSkill>();

		public const int Cooldown = 60 * 5;
	}

	public class Crash(Imbuable scroll) : ModDash(scroll.Item)
	{
		public override DamageClass DamageType => DamageClass.MeleeNoSpeed;
		public override int Cooldown => CrashScroll.Cooldown;

		public override bool LocksPlayer => true;

		public override bool OnHit(Player player, NPC target)
		{
			var pos = Vector2.Lerp(player.Hitbox.ClosestPointInRect(target.Center), target.Hitbox.ClosestPointInRect(player.Center), .5f);
			Dust.NewDustPerfect(pos, ModContent.DustType<Impact>(), newColor: SecondImbue?.Colour ?? Imbue?.Colour ?? default);
			return true;
		}

		public override void OnEnd(Player player)
		{
			player.velocity = Vector2.Zero;
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -.25f }, player.MountedCenter + player.velocity);
		}

		public override float DashSpeed => 15;

		public override int DashMax => 15;

		public override bool Immune => true;

		public override void NaturalEnd(Player player)
		{
			Dust.NewDustPerfect(player.Bottom + player.velocity, ModContent.DustType<Impact>(), newColor: SecondImbue?.Colour ?? Imbue?.Colour ?? default);
			player.ArcaneOdyssey()?.StartDash(new Smash(Source), 2, Imbue);
		}

		public override int DisplayedCooldownID => ModContent.BuffType<CrashCooldown>();
	}

	public class Smash(Entity source) : ModDash(source)
	{
		public override bool FallThrough => false;
		public override DamageClass DamageType => DamageClass.MeleeNoSpeed;

		public override bool LocksPlayer => true;
		public override int Cooldown => 0;

		public override float DashSpeed => 10;

		public override int DashMax => 600;
		public override bool Immune => true;

		public override bool ExtraCheck(Player player) => !player.wet;
		public override bool OnHit(Player player, NPC target)
		{
			var pos = Vector2.Lerp(player.Hitbox.ClosestPointInRect(target.Center), target.Hitbox.ClosestPointInRect(player.Center), .5f);
			Dust.NewDustPerfect(pos, ModContent.DustType<Impact>(), newColor: SecondImbue?.Colour ?? Imbue?.Colour ?? default);
			return false;
		}

		public override void OnEnd(Player player)
		{
			Dust.NewDustPerfect(player.Bottom, ModContent.DustType<Impact>(), newColor: SecondImbue?.Colour ?? Imbue?.Colour ?? default);

			AOUtils.SimulateAOE(Player.defaultHeight * 3, Damage, player.Bottom, Knockback, player, DamageType);
			player.ArcaneOdyssey().timeTillNextMove += 15;
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -.25f }, player.MountedCenter + player.velocity);
			if (sound.HasValue)
			{
				if (SoundEngine.TryGetActiveSound(sound.Value, out var activeSound))
				{
					activeSound.Stop();
				}
			}
		}

		public SlotId? sound = null;

		public override void DashEffect(Player player)
		{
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
	}

	public class CrashCooldown : DisplayedCooldown
	{
		public override string Texture => AOUtils.GetTexture<CrashScroll>();
	}
}
