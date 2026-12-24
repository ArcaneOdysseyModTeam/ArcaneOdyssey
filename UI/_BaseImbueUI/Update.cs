using ArcaneOdyssey.UI.MutateThyMagic;
using Terraria.UI;

namespace ArcaneOdyssey.UI._BaseImbueUI;

public abstract partial class BaseImbueUI : UIState
{
	public sealed override void Update(GameTime gameTime)
	{
		if (Main.gameMenu || Main.dedServ) YoungMan_KillYourself();

		// Spoky (2026 Jan 28): Made an oopise, thought I could just set Main.LocalPlayer.mouseInterface to = main.IsMouseHovering, but that breaks every other UI 
		if (main.IsMouseHovering || CloseButton.IsMouseHovering || ChooseButton.IsMouseHovering || VariantsPanel.IsMouseHovering) Main.LocalPlayer.mouseInterface = true;

		_UpdateExtras();

		#region Visual Changes for the Products 
		VisualUpdate(); void VisualUpdate()
		{
			// Spoky (2026 Feb 05): Unsure if keeping this counter so it runs once every 2 ticks instead of every tick; Can't tell if running it every tick might make it too resource intensive

			//VisualUpdateCounter++;
			//if (VisualUpdateCounter < 2) return;
			//VisualUpdateCounter = 0;

			foreach (var p in TheShop.Values) p.Update();
			foreach (var v in TheVariants) v.Update();
			ProductSpotLight?.Update();
			_VisualUpdateExtras();

			EdgeCounter++;
			if (EdgeCounter >= 5)
			{
				foreach (MagicProduct p in TheShop.Values)
				{
					if (p is MagicProduct magic) magic.EdgeCase();
				}
				_EdgeCase();
				ProductSpotLight?.EdgeCase();
				EdgeCounter = 0;
			}
		}
		#endregion
	}
	protected virtual void _VisualUpdateExtras() { }
	protected virtual void _UpdateExtras() { }
	protected virtual void _EdgeCase() { }

	//private int VisualUpdateCounter = 0;
}
