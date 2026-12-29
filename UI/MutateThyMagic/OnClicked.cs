using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Consumable;
using ArcaneOdyssey.UI._BaseImbueUI;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.UI;

namespace ArcaneOdyssey.UI.MutateThyMagic;

public partial class MutateThyMagicUI : BaseImbueUI
{
	protected override void ChosenButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
	{
		if (WhoWeMutating is not MagicTypes.None)
		{
			Player player = Main.LocalPlayer;
			int normieIndex = player.FindItem((int)MagicTypesToItemType(WhoWeMutating)), hecateIndex = player.FindItem(ModContent.ItemType<HecateShard>());

			if (normieIndex >= 0 && hecateIndex >= 0 && ProductSpotLight.Mutation is not null)
			{
				var og = player.inventory[normieIndex].ModItem as Imbuable;
				player.inventory[normieIndex].SetDefaults(ProductSpotLight.Mutation.Type);
				if (player.inventory[normieIndex].ModItem is MagicType thierry && ProductSpotLight.CurrentVariant is not null) thierry.SetMagicVariant(ProductSpotLight.CurrentVariant);

				player.inventory[hecateIndex].TurnToAir();

				var newItem = player.inventory[normieIndex];

				//if (player.GetItem(player.whoAmI, ContentSamples.ItemsByType[ProductSpotLight.Mutation.Type].Clone(), GetItemSettings.InventoryEntityToPlayerInventorySettings) is Item)
				//{
				//	if (newItem.netID != ItemID.None)
				//	{
				//		newItem = player.QuickSpawnItemDirect(player.GetSource_FromThis(), newItem, newItem.stack);
				//	}
				//}

				if (newItem.ModItem is MagicType magic)
				{
					magic.OriginalImbue = og;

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
			else if (normieIndex < 0)
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Have you managed to lose your [i:{(int)MagicTypesToItemType(WhoWeMutating)}]? What a fool.");
			}
			else if (hecateIndex < 0)
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Were you really thinking I wouldn't check if you dropped your [i:{ModContent.ItemType<HecateShard>()}]!?");
			}
			else if (ProductSpotLight.Mutation is null)
			{
				SoundEngine.PlaySound(SoundID.Tink);
				Main.NewText($"Did you even have the decency of clicking a mutation to choose from?");
			}
		}
	}

	public MagicTypes WhoWeMutating { get; protected set; } = MagicTypes.None;
	protected override void OptionChosen(MagicProduct p)
	{
		SoundEngine.PlaySound(SoundID.MenuOpen, Main.LocalPlayer.position);
		Item item = MagicTypeToItem(p.CurrentType).Clone();
		if (item.ModItem is not MagicType magic)
		{
			Main.NewText($"Item {item.Name}([i:{item.type}]) is not a magic? ? ?");
			return;
		}
		WhoWeMutating = p.CurrentType;
		ProductSpotLight.ChangeType();
		SpotTitle.SetText($"");
		SpotStats.SetText($"");

		bool doingASilly = Main.rand.NextBool(100) && false;

		#region Title Handling
		string suffix;
		if (doingASilly)
		{
			suffix = p.CurrentType switch
			{
				MagicTypes.Acid or MagicTypes.Sand or MagicTypes.Sand or MagicTypes.Shadow => Main.rand.Next(["AndJustGoingToTheToilet", "ANDORDERING54NUGGETS"]),

				MagicTypes.Ash or MagicTypes.Crystal or MagicTypes.Magma or MagicTypes.Glass => Main.rand.Next(["AndScanning500Coupons", "AndJustBuyingABigMac", "AndJustGoingToTheToilet"]),

				MagicTypes.Earth or MagicTypes.Explosion or MagicTypes.Fire or MagicTypes.Lightning or MagicTypes.Earth => Main.rand.Next(["AndOrderingSomethingActuallyInteresting", "ANDORDERING54NUGGETS"]),

				MagicTypes.Light or MagicTypes.Metal or MagicTypes.Plasma or MagicTypes.Poison => Main.rand.Next(["AndJustBuyingABigMac", "ANDORDERING54NUGGETS", "AndJustGoingToTheToilet"]),

				MagicTypes.Ice or MagicTypes.Snow or MagicTypes.Water or MagicTypes.Wind or MagicTypes.Wood => Main.rand.Next(["AndOrderingSodaWITHEXTRAICE"]),

				MagicTypes.None or MagicTypes.ReturnToMonke or MagicTypes.MonkLife or MagicTypes.HeHasAcceptedChristInHisHeart or _ => "AndWaitWaitWhat",
			};
		}
		else suffix = "AndEatingLikeANormalPerson";
		TitleText.SetText(Language.GetTextValue($"{LocalizationPath}Titles.{suffix}", item.Name));
		#endregion

		AuxTitle.SetText(Language.GetTextValue($"{LocalizationPath}Titles.HowLongIsThisGuyGoingToTakeToMakeASimpleOrderForChristsSake"));

		#region Clearing Previous Offers
		// Spoky (2026 March 07): Hope removing them fixes problems
		//foreach (var i in TodaysOffers)
		//{
		//	i.BackGround.Remove();
		//	i.Icon.Remove();
		//}
		AuxPanel.RemoveAllChildren();
		// Spoky (2026 March 07): Should use Clear(), but last time I used it deleted things outside the list itself; so call it PTSD
		TodaysOffers = [];
		#endregion

		List<int> mutations = ImbueID.Sets.Mutations[magic.ID];

		int total = mutations.Count, totalRows = (total / ProductsPerRow) + (total % ProductsPerRow > 0 ? +1 : 0);
		AuxPanel.Height.Set(((64 + Separation) * totalRows) + Separation, 0f);

		Append(AuxTitle);
		Append(AuxPanel);

		#region Getting Todays Offers, better buy now! Or you'll miss out!
		int counting = 0, offsetY = 0;
		for (int i = 0; i < mutations.Count; i++)
		{
			int id = mutations[i];
			ModItem mutation = Imbuable.GetImbuable(id).Item.Clone().ModItem;
			CustomProduct product = new(this, mutation);

			product.BackGround.Width.Set(64, 0f);
			product.BackGround.Height.Set(64, 0f);

			float left = (Separation * (counting + 1)) + (counting * product.BackGround.Width.Pixels),
				top = (Separation * (offsetY + 1)) + (offsetY * product.BackGround.Height.Pixels);

			product.BackGround.Left.Set(left, 0f);
			product.BackGround.Top.Set(top, 0f);

			#region Mathing math to make the images not squished whilst being increased in size if needed
			float maxLength = (64 - (Separation * 2));
			float ratio = product.Icon.Width.Pixels / product.Icon.Height.Pixels;

			//Main.NewText($"Product: {mType}, ratio: {ratio}, width{product.Icon.Width.Pixels}, height: {product.Icon.Height.Pixels}");

			if (ratio >= 1f) // Fat and Short; Tragedy
			{
				float height = (int)(maxLength / ratio), topReal = (maxLength - height) / 2;
				//Main.NewText($"On est gros; height: {height}, expected: {topReal}");
				product.Icon.Width.Set(maxLength, 0f);
				product.Icon.Left.Set(left + Separation, 0f);

				product.Icon.Height.Set(height, 0f);
				product.Icon.Top.Set(top + topReal + Separation, 0f);
			}
			else // Paper Straw build
			{
				float width = (int)(maxLength * ratio), leftReal = (maxLength - width) / 2;
				//Main.NewText($"On est grand; width: {width}, expected: {leftReal}");

				product.Icon.Height.Set(maxLength, 0f);
				product.Icon.Top.Set(top + Separation, 0f);

				product.Icon.Width.Set((int)(maxLength * ratio), 0f);
				product.Icon.Left.Set(left + leftReal + Separation, 0f);
			}

			//Main.NewText($"\tNew, width{product.Icon.Width.Pixels}, height: {product.Icon.Height.Pixels}");
			//product.Icon.Left.Set(left + Separation, 0f);
			//product.Icon.Top.Set(top + Separation, 0f);
			#endregion

			product.BackGround.OnLeftClick += MutationSelected;
			product.Icon.IgnoresMouseInteraction = true;

			AuxPanel.Append(product.BackGround);
			AuxPanel.Append(product.Icon);

			counting++;
			if (counting >= ProductsPerRow)
			{
				offsetY++;
				counting = 0;
			}

			TodaysOffers.Add(Imbuable.GetImbuable(id).ID, product);
		}
		#endregion

		//string text = "";
		//foreach (var s in mutations) text += $"[i:{s}], ";
		//Main.NewText($"Hmming {text}, {mutations.Count}, {magic.Name}");
	}

	protected void MutationChosen(CustomProduct product)
	{
		SoundEngine.PlaySound(SoundID.MenuOpen, Main.LocalPlayer.position);
		ProductSpotLight.ChangeType(product.Item);

		SpotTitle.SetText(product.Item.Item.Name);
		if (product.Item is Imbuable imbue)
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
				abiliytext += $"{imbue.Gimmick.DisplayName.Value}: {imbue.Gimmick.Description.Value}\n";
			}

			if (imbue.Property.HasValue)
			{
				abiliytext += imbue.Property.Value.Name + "\n";
			}

			if (imbue is MagicType magic)
			{
				MagicVariants = magic.Variants.ToList();
				UsesSprites = ImbueID.Sets.VariantsUseSprites[magic.ID];
				CurrentVariant = product.CurrentVariant;
				CurrentMutation = magic;
				SetUpVariantsPanel();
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

			SpotStats.SetText(
				abiliytext +
				$"Size: {imbue.ScrollSize} \n" +
				$"Speed: {imbue.ScrollSpeed} \n" +
				$"Damage: {imbue.ScrollDamage} \n" +
				$"{prefix} {text}");
		}
	}

	protected void MutationSelected(UIMouseEvent evt, UIElement listeningElement)
	{
		bool changed = false;
		foreach (CustomProduct p in TodaysOffers.Values) if (p.BackGround.IsMouseHovering || p.Icon.IsMouseHovering)
		{
			MutationChosen(p);

			changed = true;
			break;
		}
		if (!changed && ProductSpotLight.Mutation is not null)
		{
			ProductSpotLight.ChangeType();
			SpotTitle.SetText("");
			SpotStats.SetText("");
		}
	}

	protected override void VariantChosen(VariantProduct v)
	{
		CurrentVariant = v.Variant;

		TodaysOffers[CurrentMutation.ID].CurrentVariant = CurrentVariant;

		if (ImbueID.Sets.VariantsUseSprites[CurrentMutation.ID])
		{
			//Main.NewText($"No cheese, colr {}");
			//ProductSpotLight.Icon.Color;
		}

		ProductSpotLight.Mutation = CurrentMutation;
		ProductSpotLight.CurrentVariant = CurrentVariant;
	}
}
