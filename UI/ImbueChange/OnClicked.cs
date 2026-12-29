using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Consumable;
using ArcaneOdyssey.UI._BaseImbueUI;
using Terraria.Audio;
using Terraria.UI;

namespace ArcaneOdyssey.UI.ImbueChange;

public partial class ImbueChangeUI : BaseImbueUI
{
	protected override void OptionChosen(MagicProduct p)
	{
		base.OptionChosen(p);
		UpdateTitle();
	}
	protected override void VariantChosen(VariantProduct v)
	{
		base.VariantChosen(v);
		UpdateTitle();
	}

	protected void UpdateTitle()
	{
		var heWhoFellOff = TheGuyThatFellOff.Item;
		//Main.NewText($"Check, felloff: {TheGuyThatFellOff.Item.Name}, spot: {SpotTitle.Text}, hmm: {string.Equals(TheGuyThatFellOff.Item.Name.ToLower(), SpotTitle.Text.ToLower())}");
		if (string.Equals(heWhoFellOff.Name.ToLower(), SpotTitle.Text.ToLower()))
		{
			if (ProductSpotLight.CurrentVariant is null || heWhoFellOff.ModItem is not MagicType magic) TitleText.SetText(Language.GetTextValue($"{LocalizationPath}SwappingImbue.PleaseDontTellMeThisGuyIsAboutToWasteTheirAcrimony"));
			else
			{
				if (magic.magicVariant == ProductSpotLight.CurrentVariant) TitleText.SetText(Language.GetTextValue($"{LocalizationPath}SwappingImbue.PleaseDontTellMeThisGuyIsAboutToWasteTheirAcrimony"));
				else TitleText.SetText(Language.GetTextValue($"{LocalizationPath}SwappingImbue.NewYearNewMe", magic.magicVariant.DisplayName, ProductSpotLight.CurrentVariant.DisplayName));
			}
		}
		else
		{
			if (ProductSpotLight.CurrentVariant is null) TitleText.SetText(Language.GetTextValue($"{LocalizationPath}SwappingImbue.BetrayalAmogstUs", heWhoFellOff.Name, SpotTitle.Text));
			else TitleText.SetText(Language.GetTextValue($"{LocalizationPath}SwappingImbue.OoohShiny", heWhoFellOff.Name, SpotTitle.Text, ProductSpotLight.CurrentVariant.DisplayName));
		}
	}


	protected override void ChosenButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
	{
		if (ProductSpotLight.CurrentType is not MagicTypes.None)
		{
			Player player = Main.LocalPlayer;
			int acrIndex = player.FindItem(ModContent.ItemType<Acrimony>()), imbuIndex = player.BetterFindItem(TheGuyThatFellOff.Type);

			//Main.NewText($"Player still has imbueable {player.HasItem(TheGuyThatFellOff.Type)} [i:{TheGuyThatFellOff.Type}], \n" +
			//	$"Index: {imbuIndex}, Acrindex: {acrIndex}");

			if (acrIndex >= 0 && imbuIndex >= 0)
			{
				var og = player.inventory[imbuIndex].ModItem as Imbuable;
				player.inventory[imbuIndex].SetDefaults(Imbuable.GenerateDynamicImbuable(MagicTypesToImbueID(ProductSpotLight.CurrentType).Value, ProductSpotLight.CurrentVariant).Type);

				if (player.inventory[imbuIndex].ModItem is MagicType thierry && ProductSpotLight.CurrentVariant is not null)
					thierry.SetMagicVariant(ProductSpotLight.CurrentVariant);

				player.inventory[acrIndex].TurnToAir();


				var newItem = player.inventory[imbuIndex];

				if (newItem.ModItem is MagicType magic && og is MagicType)
				{
					for (byte i = 0; i < magic.Skills.Length; i++)
					{
						if (og.Skills[i].CanBeAppliedTo(magic))
						{
							magic.SetSkill(i, og.Skills[i], false);
						}
						else
						{
							og.RemoveSkill(i);
						}
					}
					magic.selectedIndex = og.selectedIndex;
				}
				else
				{
					og.RemoveAllSkills();
				}

				SoundEngine.PlaySound(SoundID.Unlock);
				YoungMan_KillYourself();
			}
			else if (acrIndex <= 0)
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Did you drop the acrimony? Pick it up before choosing an option!");
			}
			else if (imbuIndex <= 0)
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Have you already managed to lose your [i:{TheGuyThatFellOff.Type}]{TheGuyThatFellOff.Item.Name}!? I'm actually impressed! At your incompetence");
			}
		}
		else
		{
			SoundEngine.PlaySound(SoundID.Tink);
			Main.NewText($"Choose an option first");
		}
	}
}
