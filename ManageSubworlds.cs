using ArcaneOdyssey.Subworlds.Base;
using SubworldLibrary;
using Terraria.Chat;

namespace ArcaneOdyssey;

public class PlayersSyncSubworld : ModSystem
{
	public static byte Packet;
	public static string current;
	public override void Load()
	{
		ArcaneOdysseyMod.HandleExtraPacket += AllPlayersLeaveOrExit;
		Packet = ArcaneOdysseyMod.PacketID.ExtraHandle++;
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(current ?? "");
	}

	public override void NetReceive(BinaryReader reader)
	{
		current = reader.ReadString();
	}

	private static void AllPlayersLeaveOrExit(BinaryReader reader, int whoAmI, byte command)
	{
		if (command == Packet)
		{
			if (Main.dedServ)
			{
				var subworld = reader.ReadByte();
				if (NetMessage.DoesPlayerSlotCountAsAHost(whoAmI))
				{
					if (subworld < byte.MaxValue)
					{
						current = AOSubworld.Get(subworld).FullName;
						foreach (var player in Main.ActivePlayers)
							SubworldSystem.MovePlayerToSubworld(current, player.whoAmI);
					}
					else
					{
						current = null;
						foreach (var player in Main.ActivePlayers)
							SubworldSystem.MovePlayerToMainWorld(player.whoAmI);
					}
				}
				else
				{
					ChatHelper.SendChatMessageToClient(ArcaneOdysseyMod.Instance.CustomLocalization("UI.Subworld.AdminOnly").ToNetworkText(), Color.Red, whoAmI);
				}
			}
		}
	}

	public override void PostUpdateEverything()
	{
		if (!AOUtils.ServerOrSingleplayer)
		{
			if (!current.IsNullOrWhiteSpace())
			{
				if (!SubworldSystem.IsActive(current))
				{
					Mod.NewPacket(SendMeToSubworldPlsSystem.Packet).Send();
				}
			}
			else
			{
				if (SubworldSystem.AnyActive() && SubworldSystem.Current is AOSubworld)
				{
					Mod.NewPacket(SendMeToSubworldPlsSystem.Packet).Send();
				}
			}
		}
	}

	public override void Unload()
	{
		ArcaneOdysseyMod.HandleExtraPacket -= AllPlayersLeaveOrExit;
		ArcaneOdysseyMod.PacketID.ExtraHandle--;
	}
}

public class SendMeToSubworldPlsSystem : ModSystem
{
	public static byte Packet;

	public override void Load()
	{
		ArcaneOdysseyMod.HandleExtraPacket += SendPlayerToSubworld;
		Packet = ArcaneOdysseyMod.PacketID.ExtraHandle++;
	}
	public override void Unload()
	{
		ArcaneOdysseyMod.HandleExtraPacket -= SendPlayerToSubworld; ;
		ArcaneOdysseyMod.PacketID.ExtraHandle--;
	}

	private static void SendPlayerToSubworld(BinaryReader reader, int whoAmI, byte command)
	{
		if (command == Packet)
		{
			if (Main.dedServ)
			{
				if (PlayersSyncSubworld.current.IsNullOrWhiteSpace())
					SubworldSystem.MovePlayerToMainWorld(whoAmI);
				else
					SubworldSystem.MovePlayerToSubworld(PlayersSyncSubworld.current, whoAmI);
			}
		}
	}
}
