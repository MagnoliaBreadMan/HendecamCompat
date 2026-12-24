using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HendecamCompat
{
	
	public class HendecamCompat : Mod
	{
        public enum PacketID : byte
        {
            SyncPlayerBuff = 0,
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            byte id = reader.ReadByte();
            if (id == (byte)PacketID.SyncPlayerBuff)
            {
                int playerIndex = reader.ReadByte();
                short buffType = reader.ReadInt16();
                short duration = reader.ReadInt16();

               
                if (playerIndex < 0 || playerIndex >= Main.maxPlayers)
                    return;

                Player target = Main.player[playerIndex];
                if (!target.active || target.dead)
                    return;

              
                target.AddBuff(buffType, duration);

               
                if (Main.netMode == NetmodeID.Server)
                {
                    ModPacket relay = GetPacket();
                    relay.Write((byte)PacketID.SyncPlayerBuff);
                    relay.Write((byte)playerIndex);
                    relay.Write(buffType);
                    relay.Write(duration);
                    relay.Send(ignoreClient: whoAmI);
                }
            }
        }
    }
}
