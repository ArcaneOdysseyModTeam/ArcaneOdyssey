using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Passive.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Passive.Common
{
	public class AuraSkill : PassiveSkill
	{
		public override int Scroll => ModContent.ItemType<AuraScroll>();

		public AuraMode Mode = AuraMode.Resistance;

		public override int Length => 60 * 60;

		public override void Activate(Player player, Imbuable imbue)
		{
			if (Main.GameUpdateCount % 2 == 0)
			{
				imbue?.LingeringEffects(player.Hitbox.Scaled(2f), player.velocity, player);
			}

			if (Main.myPlayer == player.whoAmI && AOKeybinds.CycleAuraMode.JustPressed)
			{
				if (Mode == AuraMode.Resistance)
				{
					Mode = AuraMode.Power;
				}
				else if (Mode == AuraMode.Power)
				{
					Mode = AuraMode.Destruction;
				}
				else if (Mode == AuraMode.Destruction)
				{
					Mode = AuraMode.Resistance;
				}
				Main.NewText(Mod.CustomLocalization("RandomWords.ModeCycled", Mode), imbue.Colour);
			}

			if (Mode == AuraMode.Resistance)
			{
				player.statLifeMax2 += imbue.AuraHP(player);
			}

			if (Mode == AuraMode.Power)
			{
				player.GetDamage(DamageClass.Generic) += .15f;
				if (imbue is FightingStyle && player.ArcaneOdyssey().acumen)
				{
					player.GetDamage(DamageClass.Generic) += .05f;
				}
			}

			if (Mode == AuraMode.Destruction)
			{
				player.ArcaneOdyssey().StatSize += 35;
				if (imbue is FightingStyle && player.ArcaneOdyssey().acumen)
				{
					player.ArcaneOdyssey().StatSize += 15;
				}
			}
		}
	}
}
