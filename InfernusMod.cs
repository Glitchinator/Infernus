using Infernus.NPCs;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Infernus
{
    public class InfernusMod : Mod
    {
        private ModProperties Properties;

        public InfernusMod()
        {
            Properties = new ModProperties()
            {
                Autoload = true,
                AutoloadGores = true,
                AutoloadSounds = true
            };
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            byte msgType = reader.ReadByte();
            if (msgType == 0)
            { // Boss spawn packet ID
                int playerIndex = reader.ReadByte();
                int bossType = ModContent.NPCType<Raiko>();

                if (Main.netMode == NetmodeID.Server && !NPC.AnyNPCs(bossType))
                {
                    NPC.SpawnOnPlayer(playerIndex, bossType);
                }
            }
        }
        internal class ModProperties
        {
            public bool Autoload { get; set; }
            public bool AutoloadGores { get; set; }
            public bool AutoloadSounds { get; set; }
        }
    }
}