using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class CollisionSystem : ModSystem
    {
        public const int CellSize = 128;
        public Dictionary<Point, List<Projectile>> hostileProjectileGrid = new();
        private readonly Stack<List<Projectile>> listPool = new();
        public override void PostUpdateProjectiles()
        {
            foreach (var list in hostileProjectileGrid.Values)
            {
                list.Clear();
                listPool.Push(list);
            }
            hostileProjectileGrid.Clear();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || !proj.hostile) continue;
                Point cell = new Point((int)proj.Center.X / CellSize, (int)proj.Center.Y / CellSize);
                if (!hostileProjectileGrid.TryGetValue(cell, out var list))
                {
                    list = listPool.Count > 0 ? listPool.Pop() : new List<Projectile>();
                    hostileProjectileGrid[cell] = list;
                }
                list.Add(proj);
            }
        }
    }
}