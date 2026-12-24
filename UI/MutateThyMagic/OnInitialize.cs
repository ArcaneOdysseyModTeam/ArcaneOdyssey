using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.MagicVariants.Base;
using ArcaneOdyssey.UI._BaseImbueUI;
using System;
using System.Collections.Generic;
using Terraria.GameContent.UI.Elements;

namespace ArcaneOdyssey.UI.MutateThyMagic;

public partial class MutateThyMagicUI : BaseImbueUI
{
	#region UI Panels declaration (but not setting the values)
	/// <summary>
	/// The second Shop containing the special offers of the day
	/// </summary>
	public UIPanel AuxPanel { get; protected set; } = new();

	/// <summary>
	/// Same as <see cref="BaseImbueUI.TheShop"/>, but for the mutations
	/// </summary>
	protected Dictionary<int, CustomProduct> TodaysOffers { get; set; } = [];

	/// <summary>
	/// The title that displays which mutation is being selected
	/// </summary>
	protected UIText AuxTitle = new("hmm");
	#endregion

	protected Dictionary<MagicTypes, MagicVariant> TheFiend = [];
	protected override List<MagicTypes> WhoAreWeDoing
	{
		get
		{
			List<MagicTypes> types = [];
			TheFiend = [];

			foreach (Item i in Main.LocalPlayer.inventory)
			{
				//Main.NewText($"hmm {i.Name}: {i.ModItem is Imbuable}, Magic?: {i.ModItem is AOMagic}");
				ModItem item = i.ModItem;
				if (item is MagicType magic && magic.ImbuableTier is ImbuableTiers.Normal)
				{
					MagicTypes type = TypeToMagicType(magic.Type);
					if (type is not MagicTypes.None)
					{
						types.Add(type);
						TheFiend.Add(type, magic.magicVariant);
					}
				}
			}
			return types;
		}
	}

	protected override string GetTitle() => Language.GetTextValue($"{LocalizationPath}Titles.WeAreGoingToMCDonalds");

	protected override void _OnInitializeExtras()
	{
		// Spoky (2026 March 07): None of these two will be appened here, they will be when they are needed
		#region Aux Title
		AuxTitle.HAlign = 0.5f;
		AuxTitle.VAlign = 0.2f;

		//int mainTop = ((64 + Separation) * TotalRows) + Separation;
		AuxTitle.Top.Set(main.Height.Pixels + Separation, 0f);
		#endregion

		#region Aux Panel
		AuxPanel.HAlign = AuxTitle.HAlign;
		AuxPanel.VAlign = AuxTitle.VAlign;

		AuxPanel.SetPadding(0);
		AuxPanel.BackgroundColor = new(73, 94, 171);

		AuxPanel.Width.Set(main.Width.Pixels, 0f);
		// Spoky (2026 Mars 07): Seems like height for uitext doesn't get set automatically
		AuxPanel.Top.Set(AuxTitle.Top.Pixels + /*AuxTitle.Height.Pixels */ 48 + Separation, 0f);
		#endregion

		foreach (var s in TheShop.Values) if (TheFiend.TryGetValue(s.CurrentType, out MagicVariant theFriend)) s.CurrentVariant = theFriend;
	}

	public MagicType CurrentMutation { get; protected set; }
	protected void SetUpVariantsPanel()
	{
		if (MagicVariants.Count > 1)
		{
			#region Setting up the space and location of the Panel
			VariantsPanel.HAlign = main.HAlign;
			VariantsPanel.VAlign = main.VAlign;

			int columms = (MagicVariants.Count / TotalRows) + (MagicVariants.Count % TotalRows > 0 ? +1 : 0);

			VariantsPanel.Height.Set(main.Height.Pixels, 0f);
			VariantsPanel.Width.Set((float)((64 + Separation) * columms) + Separation, 0f);

			VariantsPanel.Left.Set((main.Width.Pixels + VariantsPanel.Width.Pixels) / 2 + Separation, 0f);
			VariantsPanel.Top.Set(AuxPanel.Top.Pixels, 0f);
			#endregion

			#region Becoming one with the cheese
			VariantsPanel.RemoveAllChildren();
			TheVariants = [];

			int counting = 0, offsetX = 0;
			Asset<Texture2D> texture = ModContent.Request<Texture2D>($"{CurrentMutation.Texture}") ?? throw new Exception("Tula");

			for (int i = 0; i < MagicVariants.Count; i++)
			{
				MagicVariant mVar = MagicVariants[i];
				VariantProduct product;
				if (UsesSprites) product = new(this, mVar.Icon, mVar);
				else
				{
					//try { product = new(this, TextureAssets.Item[mType.ID]); }
					product = new(this, texture, mVar);
					product.Icon.Color = mVar.AnimatedColour;
				}

				product.BackGround.Width.Set(64, 0f);
				product.BackGround.Height.Set(64, 0f);

				//float left = (Separation * (offsetX + 1)) + (offsetX * product.BackGround.Width.Pixels),
				//	top = (Separation * (counting + 1)) + (counting * product.BackGround.Height.Pixels);

				float left = (Separation * (counting + 1)) + (counting * product.BackGround.Width.Pixels),
					top = (Separation * (offsetX + 1)) + (offsetX * product.BackGround.Height.Pixels);
				product.BackGround.Left.Set(left, 0f);
				product.BackGround.Top.Set(top, 0f);

				#region Mathing math to make the images not squished whilst being increased in size if needed
				float maxLength = (64 - (Separation * 2));
				float ratio = product.Icon.Width.Pixels / product.Icon.Height.Pixels;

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

				product.BackGround.OnLeftClick += VariantSelected;
				product.Icon.IgnoresMouseInteraction = true;

				VariantsPanel.Append(product.BackGround);
				VariantsPanel.Append(product.Icon);

				counting++;
				if (counting >= columms)
				{
					offsetX++;
					counting = 0;
				}

				TheVariants.Add(product);
				//Main.NewText($"Added variant product {product.Variant.Name}, type: {product.MagicType} of {mType}");
			}
			#endregion

			VariantsPanel.IgnoresMouseInteraction = false;
		}
		else
		{
			VariantsPanel.IgnoresMouseInteraction = true;
			VariantsPanel.Left.Set(float.MaxValue - 1, 0f);
		}
	}

	protected override void _EdgeCase()
	{
		foreach (var o in TodaysOffers.Values) o.EdgeCase();
	}
}
