using ArcaneOdyssey.Buffs;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Passive.Rare;
using ArcaneOdyssey.Skills.Base;
using System.Collections.Generic;

namespace ArcaneOdyssey.Skills.Passive.Rare
{
	public class EnchantmentSkill : PassiveSkill
	{
		public override int Length => 60 * 60 * 5;

		public override int Scroll => ModContent.ItemType<EnchantmentSpell>();

		public override bool PreActivate(Player player, Imbuable imbue)
		{
			if (Main.netMode != NetmodeID.SinglePlayer)
			{
				if (Main.myPlayer == player.whoAmI)
					return true;
			}
			else
			{
				imbue.RemoveSkill(Imbuable.SlotIndexID.Passive);
			}
			return false;
		}

		public override void SetStaticDefaults()
		{
			for (byte i = 0; i < Main.maxPlayers; i++)
			{
				msgCooldowns[i] = 0;
			}
		}

		internal static Dictionary<byte, int> msgCooldowns = [];

		public override void Activate(Player player, Imbuable imbue)
		{
			if (Main.myPlayer == player.whoAmI)
			{
				bool makeMeACircle = false;
				foreach (var _player in Main.ActivePlayers)
				{
					if (!_player.HasBuff<Enchanted>())
					{
						var manaCost = 200 / AOUtils.PlayerCount;
						if (player.CheckMana(manaCost, true, true))
						{
							makeMeACircle = true;
							Main.NewText(Mod.CustomLocalization(this.GetLocalizationKey("Refresh"), manaCost, _player.name), Color.AliceBlue);
							ActivateAbility(player, imbue);
							_player.AddBuff(ModContent.BuffType<Enchanted>(), 60 * 60 * 5, false); // 5 mins
						}
						else
						{
							if (msgCooldowns[(byte)_player.whoAmI] <= 0)
							{
								Main.NewText(Mod.CustomLocalization(this.GetLocalizationKey("FailedRefresh"), manaCost - player.statMana, _player.name), Color.Red);
								msgCooldowns[(byte)_player.whoAmI] = 60 * 30; // 30 seconds? might be too long or short
							}
						}
					}
				}
				if (makeMeACircle)
					Imbuable.CreateMagicCircle(imbue.Item, player, Projectiles.MagicCircleMode.Rotating, true);
			}
		}
	}

	public class DecreaseCooldown : ModSystem
	{
		public override void PostUpdateEverything()
		{
			foreach (var key in EnchantmentSkill.msgCooldowns.Keys)
			{
				if (EnchantmentSkill.msgCooldowns[key] > 0)
				{
					EnchantmentSkill.msgCooldowns[key]--;
				}
			}
		}
	}
}