using Works.JES._01.Scripts.Core.EventSystems;

namespace Works.EJY._01.Scripts.Core
{
    public static class WaveEvents
    {
        public static WaveChangeEvent WaveChangeEvent = new WaveChangeEvent();
        public static AttackEvent AttackEvent = new AttackEvent();
        public static EnemyDeadEvent EnemyDeadEvent = new EnemyDeadEvent();
        public static WaveProgressEvent WaveProgressEvent = new WaveProgressEvent();
    }

    public class WaveChangeEvent : GameEvent
    {
        public int waveIdx;

        public WaveChangeEvent Initializer(int waveIdx)
        {
            this.waveIdx = waveIdx;
            return this;
        }
    }

    public class AttackEvent : GameEvent
    {
        public float damage;
        public AttackEvent Initializer(float damage)
        {
            this.damage = damage;
            return this;
        }
    }

    public class EnemyDeadEvent : GameEvent
    {
    }
    
    public class WaveProgressEvent : GameEvent
    {
        public int currentWave, totalWave;

        public WaveProgressEvent Initializer(int currentWave, int totalWave)
        {
            this.currentWave = currentWave;
            this.totalWave = totalWave;
            return this;
        }
    }
}