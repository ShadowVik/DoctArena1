using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public enum SpawnState { SPAWNING, WAITING, COUNTING };

    public float timeBetweenWaves = 5f;

    private float waveCountdown;

    public List<Waves> WavesList;

    [System.Serializable]
    public class Waves
    {
        public string name;
        public List<Enemy> Enemies;

        // You can add an event here if needed
        // public UnityEvent OnWaveEnd;

        [System.Serializable]
        public class Enemy
        {
            public GameObject obj;
            public int count;
            public float rate;
            public bool shouldWaitWaveClear = true;
        }
    }

    private int nextWave = 0;
    private int currentWave = 0;

    public int NextWave
    {
        get { return nextWave + 1; }
    }

    public Transform[] spawnPoints;

    public float WaveCountdown
    {
        get { return waveCountdown; }
    }

    private float searchCountdown = 1f;

    private SpawnState state = SpawnState.COUNTING;
    public SpawnState State
    {
        get { return state; }
    }

    void Start()
    {
        if (WavesList.Count == 0)
        {
            Debug.LogError("No waves defined.");
        }
        waveCountdown = timeBetweenWaves;
    }

    void Update()
    {
        if (state == SpawnState.WAITING)
        {
            // Check if all enemies are spawned and killed
            if (!EnemyIsAlive() || !WavesList[currentWave].Enemies[0].shouldWaitWaveClear)
            {
                WaveCompleted(WavesList[currentWave]);
            }
            else
            {
                return;
            }
        }

        if (waveCountdown <= 0)
        {
            if (state != SpawnState.SPAWNING)
            {
                StartCoroutine(SpawnWave(WavesList[nextWave]));
            }
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }
    }

    void WaveCompleted(Waves _wave)
    {
        Debug.Log("Wave Completed!");

        //_wave.OnWaveEnd.Invoke(); // Uncomment this if you have defined the event

        state = SpawnState.COUNTING;
        waveCountdown = timeBetweenWaves;

        if (nextWave + 1 > WavesList.Count - 1)
        {
            Debug.Log("ALL WAVES COMPLETE! Looping...");
            this.enabled = false;
        }
        else
        {
            nextWave++;
            currentWave++;
        }
    }

    bool EnemyIsAlive()
    {
        searchCountdown -= Time.deltaTime;
        if (searchCountdown <= 0f)
        {
            searchCountdown = 1f;
            if (GameObject.FindGameObjectWithTag("Enemy") == null)
            {
                return false;
            }
        }
        return true;
    }

    IEnumerator SpawnWave(Waves _wave)
    {
        Debug.Log("Spawning Wave: " + _wave.name);

        state = SpawnState.SPAWNING;

        foreach (var enemy in _wave.Enemies)
        {
            for (int i = 0; i < enemy.count; i++)
            {
                SpawnEnemy(enemy.obj);
                yield return new WaitForSeconds(1f / enemy.rate);
            }
        }

        state = SpawnState.WAITING;

        yield break;
    }

    void SpawnEnemy(GameObject _enemy)
    {
        Debug.Log("Spawning Enemy: " + _enemy.name);

        Transform _sp = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Instantiate(_enemy, _sp.position, _sp.rotation);
    }
}
