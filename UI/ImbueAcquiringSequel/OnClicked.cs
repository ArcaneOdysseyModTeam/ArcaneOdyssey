using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Consumable;
using ArcaneOdyssey.UI._BaseImbueUI;
using Terraria.Audio;
using Terraria.UI;

namespace ArcaneOdyssey.UI.ImbueAcquiringSequel;

public partial class ImbueAcquireSequelUI : BaseImbueUI
{
	protected override void ChosenButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
	{
		if (ProductSpotLight.CurrentType is not MagicTypes.None)
		{
			Player player = Main.LocalPlayer;
			int acrIndex = player.FindItem(ModContent.ItemType<PoseidonSpirit>());

			if (player.HasTypeInInventory<WarriorSigil>(out var sigil))
			{
				Main.NewText($"You cannot have an imbue when you have [i:{sigil.Mod.Name}/{sigil.Name}]{sigil.DisplayName}");
				player.inventory[acrIndex].TurnToAir();
				YoungMan_KillYourself();
				return;
			}

			if (acrIndex >= 0)
			{
				player.inventory[acrIndex].TurnToAir();
				if (player.GetItem(player.whoAmI, Imbuable.GenerateDynamicImbuable(MagicTypesToImbueID(ProductSpotLight.CurrentType).Value, ProductSpotLight.CurrentVariant).Item, GetItemSettings.InventoryEntityToPlayerInventorySettings) is Item newItem && newItem.netID != ItemID.None)
					player.QuickSpawnItem(player.GetSource_FromThis(), newItem, newItem.stack);
				SoundEngine.PlaySound(SoundID.Unlock);
				YoungMan_KillYourself();
			}
			else
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Did you drop your [i:{ModContent.ItemType<PoseidonSpirit>()}]Spirit!? Pick it up before choosing an option");
			}
		}
		else
		{
			SoundEngine.PlaySound(SoundID.Tink);
			Main.NewText($"Choose an option first");
		}
	}
}
