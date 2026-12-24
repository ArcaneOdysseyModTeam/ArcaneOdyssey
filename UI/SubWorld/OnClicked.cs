using ArcaneOdyssey.Subworlds.Base;
using SubworldLibrary;
using Terraria.Audio;
using Terraria.UI;

namespace ArcaneOdyssey.UI.SubWorld;

public partial class SubWorldUI : UIState
{
	private void EnterButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
	{
		if (ChosenSubworld is null) return;

		if (AOUtils.Singleplayer)
		{
			SubworldSystem.Enter(ChosenSubworld.FullName);
		}
		else
		{
			var packet = ArcaneOdysseyMod.Instance.NewPacket(PlayersSyncSubworld.Packet);
			packet.Write(ChosenSubworld.OrderNum);
			packet.Send();
		}

		ModContent.GetInstance<ModUISystem>().HideSubWorld();
	}

	#region Close button and Close method
	private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement) => CommitSudoku();

	/// <summary>
	/// Funny, when the method name is funny, funny
	/// </summary>
	protected void CommitSudoku()
	{
		SoundEngine.PlaySound(SoundID.MenuClose, Main.LocalPlayer.position);
		ModContent.GetInstance<ModUISystem>().HideSubWorld();
	}
	#endregion

	#region AT EASE WITH THE HARMONY
	protected void AtEaseWithTheHarmonyIAm(SubworldPicker picker)
	{
		var harmony = picker.Subworld;
		if (harmony == null) return;
		if (harmony == ChosenSubworld) ChosenSubworld = null;
		else ChosenSubworld = harmony;


		if (ChosenSubworld == null)
		{
			SoundEngine.PlaySound(SoundID.MenuClose);

			TitleSelection.SetText($"");
			TitleImage.Color = new Color(0, 0, 0, 0);
			TitleDescription.SetText($"");

			EnterText.SetText("");
			EnterButton.IgnoresMouseInteraction = true;
			EnterButton.BackgroundColor = new(50, 70, 130);
		}
		else
		{
			SoundEngine.PlaySound(SoundID.MenuOpen);
			if (!ChosenSubworld.MetConditions)
			{
				SoundEngine.PlaySound(SoundID.MenuOpen, Player.position);

				TitleSelection.SetText("? ? ?");

				TitleImage.Color = new Color(60, 60, 60);
				SetImage();

				TitleDescription.SetText(harmony.UnlockCondition);

				DisableButton();
			}
			else
			{

				TitleSelection.SetText(harmony.DisplayName);

				TitleImage.Color = Color.White;
				SetImage();

				TitleDescription.SetText(harmony.Description);

				EnterText.SetText(Language.GetText("Mods.ArcaneOdyssey.UI.Subworld.Enter"));
				EnterButton.IgnoresMouseInteraction = false;
				EnterButton.BackgroundColor = new(73, 94, 171);
			}
		}

		void SetImage()
		{
			TitleImage.SetImage(harmony.MenuStyle?.BackgroundTexture ?? ModContent.Request<Texture2D>($"{harmony.Biome.BackgroundPath}", AssetRequestMode.ImmediateLoad));
			ReSetTitleImageSize();
		}

		void DisableButton()
		{
			EnterText.SetText("");
			EnterButton.IgnoresMouseInteraction = true;
			EnterButton.BackgroundColor = new(50, 70, 130);
		}
	}

	public void AtEaseWithTheHarmonyIAm(AOSubworld harmony, LocalizedText title, Asset<Texture2D> image, string description) => AtEaseWithTheHarmonyIAm(harmony, title.Value, image, description);
	public void AtEaseWithTheHarmonyIAm(AOSubworld harmony, string title, Asset<Texture2D> image, string description)
	{
		if (harmony == null) return;
		if (harmony == ChosenSubworld || !harmony.MetConditions) ChosenSubworld = null;
		else ChosenSubworld = harmony;

		if (ChosenSubworld == null)
		{
			SoundEngine.PlaySound(SoundID.MenuClose, Player.position);

			TitleSelection.SetText($"");
			TitleImage.Color = new Color(0, 0, 0, 0);
			TitleDescription.SetText($"");

			EnterText.SetText("");
			EnterButton.IgnoresMouseInteraction = true;
			EnterButton.BackgroundColor = new(50, 70, 130);
		}
		else
		{
			SoundEngine.PlaySound(SoundID.MenuOpen, Player.position);

			TitleSelection.SetText(title);

			TitleImage.Color = Color.White;
			TitleImage.SetImage(image);
			ReSetTitleImageSize();

			TitleDescription.SetText(description);

			EnterText.SetText(Language.GetText("Mods.ArcaneOdyssey.UI.Subworld.Enter"));
			EnterButton.IgnoresMouseInteraction = false;
			EnterButton.BackgroundColor = new(73, 94, 171);
		}
	}
	#endregion
}
