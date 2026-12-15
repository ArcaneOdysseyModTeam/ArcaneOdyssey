using ArcaneOdyssey.Items.Base;

namespace ArcaneOdyssey.Items.Accessories
{
	public class EvanderGauntlet : BaseArmour
	{
		public override ItemRarities Rarity => ItemRarities.Uncommon;
		public override void Load()
		{
			EquipLoader.AddEquipTexture(Mod, Texture + "_HandsOff", EquipType.HandsOff, this);
			EquipLoader.AddEquipTexture(Mod, Texture + "_HandsOn", EquipType.HandsOn, this);

		}

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOff);
			EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOn);
		}

		public override ItemTiers ArmourTier => ItemTiers.Good;
		public override ushort AODefense => 226;
		public override short AOPierce => 28;
		public override int Value => 200;

		public override void SetDefaults()
		{
			base.SetDefaults();
			Item.accessory = true;
		}

		public override void UpdateVanity(Player player)
		{
			base.UpdateVanity(player);
			if (player.direction == -1)
			{
				player.handon = EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOn);
			}
			else
			{
				player.handoff = EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOff);
			}
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			base.UpdateAccessory(player, hideVisual);
			if (!hideVisual)
			{
				if (player.direction == -1)
				{
					player.handon = EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOn);
				}
				else
				{
					player.handoff = EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOff);
				}
			}
		}
	}
}
