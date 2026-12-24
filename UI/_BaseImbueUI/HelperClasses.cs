using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.MagicVariants.Base;
using ArcaneOdyssey.UI.MutateThyMagic;
using Humanizer;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using System;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace ArcaneOdyssey.UI._BaseImbueUI;

public abstract partial class BaseImbueUI : UIState
{

	/// <summary>
	/// Shrimple thingy that contains a simple <see cref="UIImage"/> for a background an Icon
	/// </summary>
	protected abstract class BaseProduct
	{
		protected BaseImbueUI MainUI;

		protected readonly string TexturePath;
		public MagicTypes CurrentType;
		public MagicVariant CurrentVariant = null;

		public UIImage BackGround;
		public UIImage Icon;

		public BaseProduct(BaseImbueUI mainUI, Asset<Texture2D> texture)
		{
			MainUI = mainUI;
			TexturePath = $"{mainUI.TexturePath}Product/";

			BackGround = new(ModContent.Request<Texture2D>($"{TexturePath}Neutral"));
			Icon = new(texture) { ScaleToFit = true };
		}

		/// <summary>
		/// <b>Set Icon to something in this constructor</b>
		/// </summary>
		/// <param name="mainUI"></param>
		public BaseProduct(BaseImbueUI mainUI)
		{
			MainUI = mainUI;
			TexturePath = $"{mainUI.TexturePath}Product/";
			BackGround = new(ModContent.Request<Texture2D>($"{TexturePath}Neutral"));
		}

		public virtual void Update()
		{
			Color color = new(80, 80, 80, 80);

			if (BackGround.IsMouseHovering)
			{
				color = new(160, 160, 160, 160);
				if (!HasPlayedSound)
				{
					SoundEngine.PlaySound(SoundID.MenuTick, Main.LocalPlayer.position);
					HasPlayedSound = true;
				}
			}
			else HasPlayedSound = false;

			BackGround.Color = color;
		}
		public bool HasPlayedSound = false;
	}

	/// <summary>
	/// A <see cref="MagicProduct"/> is a bunch of ui stuff to represent an option for the player to select, kind of like a product, hmm. <b>Uses <see cref="MagicTypes"/></b>
	/// </summary>
	protected class MagicProduct : BaseProduct
	{
		public MagicProduct(BaseImbueUI mainUI, MagicTypes type) : base(mainUI)
		{
			CurrentType = type;

			if (MagicTypesToImbueID(CurrentType).HasValue && ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value])
			{
				CurrentVariant = MagicVariant.GetFromID(ImbueID.Sets.DefaultVariant[MagicTypesToImbueID(CurrentType).Value]);
			}
			else
			{
				CurrentVariant = null;
			}

			Asset<Texture2D> texture = MagicTypeToMagicTexture(CurrentType);
			if (texture is null)
			{
				Main.NewText($"{nameof(MagicTypes)} {CurrentType} is not supported in {nameof(MagicTypeToMagicTexture)}", new Color(255, 0, 255));
				texture = ModContent.Request<Texture2D>($"{TexturePath}Neutral");
			}



			Icon = new(texture)
			{
				ScaleToFit = true,
			};

			if (MagicTypesToImbueID(CurrentType).HasValue && ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value] && !ImbueID.Sets.VariantsUseSprites[MagicTypesToImbueID(CurrentType).Value])
			{
				if (CurrentVariant is not null)
					Icon.Color = CurrentVariant.AnimatedColour;
				else
					Icon.Color = Imbuable.GetImbuable(MagicTypesToImbueID(CurrentType).Value).Colour;
			}
			else
			{
				Icon.Color = Color.White;
			}
		}

		public override void Update()
		{
			MagicTypes magicType = MainUI is MutateThyMagicUI mui ? mui.WhoWeMutating : MainUI.ProductSpotLight.CurrentType;

			#region BackGround Logic
			BackGroundLogic(); void BackGroundLogic()
			{
				if (CurrentType == magicType)
				{
					BackGround.Color = Color.White;
					return;
				}

				Color color = new(80, 80, 80, 80);

				if (BackGround.IsMouseHovering)
				{
					color = new(160, 160, 160, 160);
					if (!HasPlayedSound)
					{
						SoundEngine.PlaySound(SoundID.MenuTick, Main.LocalPlayer.position);
						HasPlayedSound = true;
					}
				}
				else HasPlayedSound = false;

				BackGround.Color = color;
			}
			#endregion

		}

		public void EdgeCase()
		{
			bool hasValue = MagicTypesToImbueID(CurrentType).HasValue,
				hasVariants = ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value];
			if (hasValue && hasVariants)
			{
				if (ImbueID.Sets.VariantsUseSprites[MagicTypesToImbueID(CurrentType).Value])
				{
					Icon.SetImage(CurrentVariant.Icon.Value);

					#region Mathing math to make the images not squished whilst being increased in size if needed
					float maxLength = (64 - (Separation * 2));
					float ratio = Icon.Width.Pixels / Icon.Height.Pixels;

					//Main.NewText($"Product: {mType}, ratio: {ratio}, width{Icon.Width.Pixels}, height: {Icon.Height.Pixels}");

					if (ratio >= 1f) // Fat and Short; Tragedy
					{
						float height = (int)(maxLength / ratio), topReal = (maxLength - height) / 2;
						//Main.NewText($"On est gros; height: {height}, expected: {topReal}");
						Icon.Width.Set(maxLength, 0f);
						Icon.Left.Set(BackGround.Left.Pixels + Separation, 0f);

						Icon.Height.Set(height, 0f);
						Icon.Top.Set(BackGround.Top.Pixels + topReal + Separation, 0f);
					}
					else // Paper Straw build
					{
						float width = (int)(maxLength * ratio), leftReal = (maxLength - width) / 2;
						//Main.NewText($"On est grand; width: {width}, expected: {leftReal}");

						Icon.Height.Set(maxLength, 0f);
						Icon.Top.Set(BackGround.Top.Pixels + Separation, 0f);

						Icon.Width.Set((int)(maxLength * ratio), 0f);
						Icon.Left.Set(BackGround.Left.Pixels + leftReal + Separation, 0f);
					}

					//Main.NewText($"\tNew, width{Icon.Width.Pixels}, height: {Icon.Height.Pixels}");
					//Icon.Left.Set(left + Separation, 0f);
					//Icon.Top.Set(top + Separation, 0f);
					#endregion
				}
				else if (CurrentVariant is not null)
				{
					Icon.Color = CurrentVariant.AnimatedColour;
				}
				else
				{
					Icon.Color = Imbuable.GetImbuable(MagicTypesToImbueID(CurrentType).Value).Colour;
				}
			}
			else
			{
				Icon.Color = Color.White;
			}
		}
	}

	protected class CustomProduct : BaseProduct
	{
		public ModItem Item { get; protected set; }
		public CustomProduct(BaseImbueUI mainUI, ModItem item) : base(mainUI)
		{
			Item = item;
			Icon = new(TextureAssets.Item[Item.Type]) { ScaleToFit = true };

			if (Item is MagicType magic)
			{
				if (ImbueID.Sets.HasVariants[magic.ID])
				{
					CurrentVariant = MagicVariant.GetFromID(ImbueID.Sets.DefaultVariant[magic.ID]);
				}
				else
				{
					CurrentVariant = null;
				}
			}
		}

		public override void Update()
		{
			if (MainUI is MutateThyMagicUI mui)
			{
				if (mui.ProductSpotLight.Mutation is not null)
				{
					if (Item.Type == mui.ProductSpotLight.Mutation.Type)
					{
						BackGround.Color = Color.White;
						return;
					}
				}
			}

			Color color = new(80, 80, 80, 80);

			if (BackGround.IsMouseHovering)
			{
				color = new(160, 160, 160, 160);
				if (!HasPlayedSound)
				{
					SoundEngine.PlaySound(SoundID.MenuTick, Main.LocalPlayer.position);
					HasPlayedSound = true;
				}
			}
			else HasPlayedSound = false;

			BackGround.Color = color;
		}

		public void EdgeCase()
		{
			if (Item is not MagicType magic) return;
			bool hasVariants = ImbueID.Sets.HasVariants[magic.ID];
			if (hasVariants)
			{
				if (ImbueID.Sets.VariantsUseSprites[magic.ID])
				{
					var guh = CurrentVariant.Icon.Value;
					Icon.SetImage(CurrentVariant.Icon.Value);

					#region Mathing math to make the images not squished whilst being increased in size if needed
					float maxLength = (64 - (Separation * 2));
					float ratio = Icon.Width.Pixels / Icon.Height.Pixels;

					//Main.NewText($"Product: {mType}, ratio: {ratio}, width{Icon.Width.Pixels}, height: {Icon.Height.Pixels}");

					if (ratio >= 1f) // Fat and Short; Tragedy
					{
						float height = (int)(maxLength / ratio), topReal = (maxLength - height) / 2;
						//Main.NewText($"On est gros; height: {height}, expected: {topReal}");
						Icon.Width.Set(maxLength, 0f);
						Icon.Left.Set(BackGround.Left.Pixels + Separation, 0f);

						Icon.Height.Set(height, 0f);
						Icon.Top.Set(BackGround.Top.Pixels + topReal + Separation, 0f);
					}
					else // Paper Straw build
					{
						float width = (int)(maxLength * ratio), leftReal = (maxLength - width) / 2;
						//Main.NewText($"On est grand; width: {width}, expected: {leftReal}");

						Icon.Height.Set(maxLength, 0f);
						Icon.Top.Set(BackGround.Top.Pixels + Separation, 0f);

						Icon.Width.Set((int)(maxLength * ratio), 0f);
						Icon.Left.Set(BackGround.Left.Pixels + leftReal + Separation, 0f);
					}

					//Main.NewText($"\tNew, width{Icon.Width.Pixels}, height: {Icon.Height.Pixels}");
					//Icon.Left.Set(left + Separation, 0f);
					//Icon.Top.Set(top + Separation, 0f);
					#endregion
				}
				else if (CurrentVariant is not null)
				{
					//Main.NewText($"I'm {Item.Name}, got cur: {CurrentVariant.Name}, {CurrentVariant.Colour}");
					Icon.Color = CurrentVariant.AnimatedColour;
				}
				else if (MainUI is MutateThyMagicUI ui && ui.CurrentMutation is not null)
				{
					//Main.NewText($"I'm {Item.Name}, got cur: {ui.CurrentMagic.Name}, {ui.CurrentMagic.ImbueColour}");
					Icon.Color = ui.CurrentMutation.VariantColour;
				}
			}
			else
			{
				Icon.Color = Color.White;
			}
		}
	}

	protected class DisplayProduct
	{
		public BaseImbueUI MainUI;
		protected readonly string TexturePath;
		public MagicTypes CurrentType { protected set; get; }
		public MagicVariant CurrentVariant { get; set; } = null;
		public ModItem Mutation { set; get; }

		public UIImage Icon;

		protected void SetIconSizes()
		{
			//Main.NewText($"Hmming, {Icon.Width.Pixels}, {Icon.Height.Pixels}, left {Icon.Left.Pixels}, {Icon.Top.Pixels}");

			RecalculateIcon();

			Icon.IgnoresMouseInteraction = true;

			Icon.VAlign = MainUI is MutateThyMagicUI ? 0.65f : 0.5f;
			Icon.HAlign = 0.3f;

			//float offset = MainUI.main.Width.Pixels / 2f;
			//Icon.Left.Set(-offset + separation, 0f);

			Icon.ScaleToFit = true;
			Icon.IgnoresMouseInteraction = true;
		}
		protected void RecalculateIcon()
		{
			float maxLength = 128;
			float ratio = Icon.Width.Pixels / Icon.Height.Pixels;

			if (ratio >= 1f) // Fat and Short; Tragedy
			{
				float height = (int)(maxLength / ratio), topReal = (maxLength - height) / 2;
				//Main.NewText($"On est gros; height: {height}, expected: {topReal}");
				Icon.Width.Set(maxLength, 0f);
				Icon.Left.Set(0, 0f);

				Icon.Height.Set(height, 0f);
				Icon.Top.Set(topReal, 0f);
			}
			else // Paper Straw build
			{
				float width = (int)(maxLength * ratio), leftReal = (maxLength - width) / 2;
				//Main.NewText($"On est grand; width: {width}, expected: {leftReal}");

				Icon.Height.Set(maxLength, 0f);
				Icon.Top.Set(0, 0f);

				Icon.Width.Set((int)(maxLength * ratio), 0f);
				Icon.Left.Set(leftReal, 0f);
			}
		}

		public DisplayProduct(BaseImbueUI mainUI, MagicTypes type)
		{
			TexturePath = $"{mainUI.TexturePath}Product/";
			MainUI = mainUI;

			Asset<Texture2D> texture = MagicTypeToMagicTexture(CurrentType);
			if (texture is null)
			{
				Main.NewText($"{nameof(MagicTypes)} {CurrentType} is not supported in {nameof(MagicTypeToMagicTexture)}", new Color(255, 0, 255));
				texture = ModContent.Request<Texture2D>($"{TexturePath}ThickBoi");
			}

			Icon = new(texture)
			{
				ScaleToFit = true,
			};

			if (MagicTypesToImbueID(CurrentType).HasValue && ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value] && !ImbueID.Sets.VariantsUseSprites[MagicTypesToImbueID(CurrentType).Value])
			{
				if (CurrentVariant is not null)
					Icon.Color = CurrentVariant.AnimatedColour;
				else
					Icon.Color = Imbuable.GetImbuable(MagicTypesToImbueID(CurrentType).Value).Colour;
			}
			else if (Mutation is MagicType mutation)
			{
				if (ImbueID.Sets.HasVariants[mutation.ID] && !ImbueID.Sets.VariantsUseSprites[mutation.ID])
				{
					if (CurrentVariant is not null)
						Icon.Color = CurrentVariant.AnimatedColour;
					else
						Icon.Color = Imbuable.GetImbuable(mutation.ID).Colour;
				}
			}
			else
			{
				Icon.Color = Color.White;
			}

			SetIconSizes();
			ChangeType(type);
		}


		public void ChangeType(MagicTypes type)
		{
			CurrentType = type;

			if (MagicTypesToImbueID(CurrentType).HasValue && ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value])
			{
				CurrentVariant = MagicVariant.GetFromID(ImbueID.Sets.DefaultVariant[MagicTypesToImbueID(CurrentType).Value]);
			}
			else
			{
				CurrentVariant = null;
			}

			Icon.SetImage(MagicTypeToMagicTexture(type));

			if (MagicTypesToImbueID(CurrentType).HasValue && ImbueID.Sets.HasVariants[MagicTypesToImbueID(CurrentType).Value] && !ImbueID.Sets.VariantsUseSprites[MagicTypesToImbueID(CurrentType).Value])
			{
				if (CurrentVariant is not null)
					Icon.Color = CurrentVariant.AnimatedColour;
				else
					Icon.Color = Imbuable.GetImbuable(MagicTypesToImbueID(CurrentType).Value).Colour;
			}
			else
			{
				Icon.Color = Color.White;
			}

			SetIconSizes();
			Mutation = null;
		}

		public void ChangeType(ModItem item = null)
		{
			//Main.NewText($"item? {item is null}");
			CurrentType = MagicTypes.None;
			CurrentVariant = null;
			if (item is not null)
			{
				Icon.Remove();
				Icon = new(TextureAssets.Item[item.Type]) { ScaleToFit = true, Color = item.Item.color };
				MainUI.Append(Icon);
			}
			else ChangeType(MagicTypes.None);
			SetIconSizes();
			Mutation = item;
		}

		public void Update()
		{
		}
		public void EdgeCase()
		{
			try
			{
				int? imbueID = MagicTypesToImbueID(CurrentType);
				if (imbueID is null && Mutation is MagicType mutation) imbueID = mutation.ID;
				bool hasValue = imbueID is not null && imbueID.HasValue,
					hasVariants = imbueID is not null && ImbueID.Sets.HasVariants[imbueID.Value];
				if (hasValue && hasVariants)
				{
					if (ImbueID.Sets.VariantsUseSprites[imbueID.Value])
					{
						var guh = CurrentVariant.Icon.Value;
						Icon.SetImage(CurrentVariant.Icon.Value);
						if (Icon.Color == Color.Transparent) Icon.Color = Color.White;
						//Main.NewText($"Uses sprites of {guh.Height}, {guh.Width}, size {Icon.Height.Pixels}, {Icon.Width.Pixels}; offset {Icon.Top.Pixels}, {Icon.Left.Pixels}, color: {Icon.Color}");
						RecalculateIcon();
					}
					else if (CurrentVariant is not null)
					{
						//Main.NewText($"CurrentVariant {CurrentVariant.Name}");
						Icon.Color = CurrentVariant.AnimatedColour;
					}
					else
					{
						//Main.NewText($"else");
						Icon.Color = Imbuable.GetImbuable(imbueID.Value).Colour;
					}
				}
				else
				{
					//Main.NewText($"No sir val: {hasValue}, var: {hasVariants}");
					Icon.Color = Color.White;
				}
			}
			catch (Exception ex)
			{
				Main.NewText($"Error with Product Spotlight's Edge case: Error {ex}");
				MainUI.YoungMan_KillYourself();
			}
		}
	}

	/// <summary>
	/// Used exclusively for <see cref="MagicVariant"/>
	/// </summary>
	protected class VariantProduct
	{
		protected BaseImbueUI MainUI;

		protected readonly string TexturePath;
		public MagicVariant Variant;

		public UIImage BackGround;
		public UIImage Icon;

		public MagicTypes? MagicType;

		/// <summary>
		/// Made this so I can reacess the texture of <see cref="Icon"/> because it decided to be private
		/// </summary>
		public Asset<Texture2D> Texture { get; protected set; }

		public VariantProduct(BaseImbueUI mainUI, Asset<Texture2D> texture, MagicVariant variant)
		{
			MainUI = mainUI;
			TexturePath = $"{mainUI.TexturePath}Product/";
			Variant = variant;

			BackGround = new(ModContent.Request<Texture2D>($"{TexturePath}Neutral"));
			Icon = new(texture) { ScaleToFit = true };
			Texture = texture;
		}

		public VariantProduct(BaseImbueUI mainUI, Asset<Texture2D> texture, MagicVariant variant, MagicTypes mType)
		{
			MainUI = mainUI;
			TexturePath = $"{mainUI.TexturePath}Product/";
			Variant = variant;
			MagicType = mType;

			BackGround = new(ModContent.Request<Texture2D>($"{TexturePath}Neutral"));
			Icon = new(texture) { ScaleToFit = true };
		}

		protected bool HasPlayedSound = true;
		public void Update()
		{
			MagicVariant variant = MainUI.CurrentVariant;

			if (variant == Variant)
			{
				BackGround.Color = Color.White;
				return;
			}

			Color color = new(80, 80, 80, 80);

			if (BackGround.IsMouseHovering)
			{
				color = new(160, 160, 160, 160);
				if (!HasPlayedSound)
				{
					SoundEngine.PlaySound(SoundID.MenuTick, Main.LocalPlayer.position);
					HasPlayedSound = true;
				}
			}
			else HasPlayedSound = false;

			BackGround.Color = color;
		}
	}
}
