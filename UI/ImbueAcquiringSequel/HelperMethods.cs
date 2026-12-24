using ArcaneOdyssey.UI._BaseImbueUI;

namespace ArcaneOdyssey.UI.ImbueAcquiringSequel;

public partial class ImbueAcquireSequelUI : BaseImbueUI
{
	protected override void YoungMan_KillYourself() => ModContent.GetInstance<ModUISystem>().HideTheImbueSequelAcquire();
}
