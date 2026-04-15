using DevlabDefender.Chipmunk.Wave;
using UnityEngine;
using Works.EJY._01.Scripts.Enemies;

namespace Works.EJY._01.Scripts.InfiniteWave
{
    public class RandomSpawnAction : BaseSpawnActionSO
    {
        public Enemy[] enemies;
        public override float Duration => 0;    
        public override SpawnActionState UpdateAction(WavePoint wavePoint)
        {
            wavePoint.Spawn(enemies[Random.Range(0, enemies.Length)]);
            return SpawnActionState.End;
        }
    }
}