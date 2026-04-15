using DevlabDefender.Chipmunk.Wave;
using UnityEngine;
using Works.EJY._01.Scripts.Enemies;

namespace Works.EJY._01.Scripts.InfiniteWave
{
    public class RandomRepeatSpawnAction : BaseSpawnActionSO
    {
        private float elapsedTime = 0f;
        public Enemy[] enemies;
        [SerializeField] private float delay = 0.5f;

        [SerializeField] private int repeats = 3;
        public override float Duration => delay * repeats;
        public override SpawnActionState UpdateAction(WavePoint wavePoint)
        {
            if (elapsedTime > 0)
            {
                elapsedTime -= Time.deltaTime;
                return SpawnActionState.Running;
            }
            else
            {
                elapsedTime = delay;
                repeats--;
                wavePoint.Spawn(enemies[Random.Range(0, enemies.Length)]);
                if (repeats <= 0)
                {
                    return SpawnActionState.End;
                }
                else
                {
                    return SpawnActionState.Running;
                }
            }
        }
    }
}