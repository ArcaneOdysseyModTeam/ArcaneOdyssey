using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.MagicVariants.Base;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.UI;

namespace ArcaneOdyssey.UI._BaseImbueUI;

public abstract partial class BaseImbueUI : UIState
{
	protected virtual void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
	{
		SoundEngine.PlaySound(SoundID.MenuClose);
		YoungMan_KillYourself();
	}
	protected abstract void ChosenButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement);

	protected virtual void OptionChosen(MagicProduct p)
	{
		SoundEngine.PlaySound(SoundID.MenuOpen);

		ProductSpotLight.ChangeType(p.CurrentType);
		var item = MagicTypeToItem(p.CurrentType).Clone();

		SpotTitle.SetText(item.Name, 1, true);
		if (item.ModItem is Imbuable imbue)
		{
			// Spoky (2026 Feb 05): Doesn't work? Maybe it does?

			string prefix = imbue.ImbueDebuffs.Length switch
			{
				> 1 => "Status Effects:",
				1 => "Status Effect:",
				_ => "",
			},
			text = "";
			if (imbue.ImbueDebuffs.Length > 1)
			{
				for (int i = 0; i < imbue.ImbueDebuffs.Length; i++)
				{
					string debuff = Lang.GetBuffName(imbue.ImbueDebuffs[i].debuffID);
					text += i < imbue.ImbueDebuffs.Length - 1 ? $"{debuff}, " : $"{debuff}";
				}
			}
			else if (imbue.ImbueDebuffs.Length == 1) text = $"{Lang.GetBuffName(imbue.ImbueDebuffs[0].debuffID)}";

			var abiliytext = "";

			if (imbue.Gimmick is not null)
			{
				abiliytext += $"{imbue.Gimmick.DisplayName.Value}: {imbue.Gimmick.Description.Value}";
			}

			if (imbue.Property.HasValue)
			{
				abiliytext += imbue.Property.Value.Name;
			}

			var fulltext = abiliytext;
			if (imbue is not WarriorSigil)
			{
				fulltext += "\n" + 
					$"Size: {imbue.ScrollSize}\n" +
					$"Speed: {imbue.ScrollSpeed}\n" +
					$"Damage: {imbue.ScrollDamage}\n" +
					$"{prefix} {text}";
			}

			SpotStats.SetText(fulltext);

			if (imbue is MagicType magic)
			{
				MagicVariants = magic.Variants.ToList();
				UsesSprites = ImbueID.Sets.VariantsUseSprites[magic.ID];
				CurrentVariant = p.CurrentVariant;
				SetUpVariantsPanel(TypeToMagicType(magic.Type));
				ProductSpotLight.CurrentVariant = CurrentVariant;
				//Main.NewText($"Chose {p.CurrentType}, var: {p.CurrentVariant}");
			}
			else
			{
				MagicVariants = [];
				UsesSprites = false;
				CurrentVariant = null;
				SetUpVariantsPanel(MagicTypes.None);
			}

		}
		else
		{
			SpotStats.SetText($"Error with {item.Name}");
		}
	}
	protected virtual void OptionSelected(UIMouseEvent evt, UIElement listeningElement)
	{
		bool changed = false;
		foreach (MagicProduct p in TheShop.Values) if (p.BackGround.IsMouseHovering || p.Icon.IsMouseHovering)
		{
			OptionChosen(p);

			changed = true;
			break;
		}
		if (!changed && ProductSpotLight.CurrentType is not MagicTypes.None)
		{
			ProductSpotLight.ChangeType(MagicTypes.None);
			SpotTitle.SetText("");
			SpotStats.SetText("");
		}
	}

	protected virtual void VariantChosen(VariantProduct v)
	{
		CurrentVariant = v.Variant;
		if (v.MagicType is not null)
		{
			if (v.MagicType is not MagicTypes.None)
			{
				MagicProduct the = TheShop[(MagicTypes)v.MagicType];

				the.CurrentVariant = CurrentVariant;
				ProductSpotLight.CurrentVariant = CurrentVariant;
			}
			//else Main.NewText($"Type is none {v.MagicType}");
		}
		//else Main.NewText($"Magic type is null");
	}
	protected virtual void VariantSelected(UIMouseEvent evt, UIElement listeningElement)
	{
		foreach (VariantProduct v in TheVariants) if (v.BackGround.IsMouseHovering || v.Icon.IsMouseHovering)
		{
			VariantChosen(v);
			break;
		}
	}
}
