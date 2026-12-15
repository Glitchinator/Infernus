using Terraria;
using Terraria.ModLoader;

namespace Infernus.Invas
{
    public class Boulder_Effect_Scene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override float GetWeight(Player player)
        {
            return 1;
        }
        public override int Music => MusicLoader.GetMusicSlot("Infernus/Music/Provenance_17");

        public override bool IsSceneEffectActive(Player player)
        {
            int spawnx = (int)player.position.X / 16 - Main.spawnTileX;
            int spawny = (int)player.position.Y / 16 - Main.spawnTileY;

            bool inspawn = (spawnx * spawnx + spawny * spawny <= 100 * 100);
            return InfernusWorld.BoulderInvasionUp && (Main.invasionX == Main.spawnTileX) && inspawn;
        }

    }
}