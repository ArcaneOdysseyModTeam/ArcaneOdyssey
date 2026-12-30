using ArcaneOdyssey.GodSouls;
using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.UI;
using System;
using System.Collections.Generic;
using Terraria.ModLoader.IO;

namespace ArcaneOdyssey.Items.Consumable;

public class PoseidonSpirit : BaseItem
{
	public override int Value => 10000;
	public override ItemRarities Rarity => ItemRarities.Mythical;

	public override void SetDefaults()
	{
		base.SetDefaults();
		Item.width = Item.height = 64;
		Item.useStyle = ItemUseStyleID.HiddenAnimation;
		Item.useAnimation = 20;
		Item.useTime = 20;
		Item.noUseGraphic = true;
	}

	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		this.GetLocalization("HasSigil", () => "Cannot be used due to the Warrior's Sigil");
		ItemID.Sets.ItemIconPulse[Type] = true;
		ItemID.Sets.ItemNoGravity[Type] = true;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		Main.GetItemDrawFrame(Type, out var itemTexture, out var frame);

		var origin = frame.Size() / 2f;
		var offset = new Vector2((Item.width / 2) - origin.X, Item.height - frame.Height);
		var drawPos = Item.position - Main.screenPosition + origin + offset;

		spriteBatch.Draw(itemTexture, drawPos, frame, Item.GetAlpha(Color.White), rotation, origin, scale, SpriteEffects.None, 0f);
		return false;
	}

	public override void UpdateInventory(Player player)
	{
		player.ArcaneOdyssey().AddSoul(ModContent.GetInstance<PoseidonSoul>());
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		base.ModifyTooltips(tooltips);
		if (Main.LocalPlayer.HasTypeInInventory<WarriorSigil>())
		{
			tooltips.AddTooltip(new(Mod, "WarriorSigilNotice", this.GetLocalizedValue("HasSigil")), Color.Yellow);
		}
	}

	#region UI system
	public override bool CanUseItem(Player player)
	{
		try
		{
			//Main.NewText($"Can use item {!ModContent.GetInstance<ImbueAnythingUISystem>().CanShowImbueSequelAcquire()}");
			return !(player.HasTypeInInventory<WarriorSigil>() || ModContent.GetInstance<ModUISystem>().CanShowImbueSequelAcquire());
		}
		catch (Exception ex)
		{
			Main.NewText($"Error in {nameof(CanUseItem)}: \n{ex}", new Color(255, 0, 255));
			return false;
		}
	}
	public override bool? UseItem(Player player)
	{
		// Spoky (2026 Jan 25): Expected for errors to have an error message but it appears we don't have said luxury, therefore gotta get errors, manually
		try
		{
			if (player.whoAmI == Main.myPlayer)
			{
				ModContent.GetInstance<ModUISystem>().ShowAcquireSequelUI();
				Main.playerInventory = false;
			}
		}
		// Spoky (2026 Jan 25): By the way, I like putting exceptions in purple
		catch (Exception ex) { Main.NewText($"Error in {nameof(UseItem)}: \n{ex}", new Color(255, 0, 255)); }
		return true;
	}
	#endregion
}

public class MechBossSpiritDropSystem : ModSystem
{
	public static bool dropped = false;

	public override void Load()
	{
		dropped = false;
	}

	public override void Unload()
	{
		dropped = false;
	}

	public override void LoadWorldData(TagCompound tag)
	{
		dropped = tag.GetBool("dropped");
	}

	public override void SaveWorldData(TagCompound tag)
	{
		tag["dropped"] = dropped;
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(dropped);
	}

	public override void NetReceive(BinaryReader reader)
	{
		dropped = reader.ReadBoolean();
	}
}
