using System.Collections.Generic;
using UnityEngine;

// 좀비 게임 오브젝트를 주기적으로 생성
public class ZombieSpawner : MonoBehaviour
{
    public Zombie zombiePrefab; // 생성할 좀비 원본 프리팹
    public Bear bearPrefab;
    public Rake rakePrefab;


    public ZombieData[] zombieDatas; // 사용할 좀비 셋업 데이터들
    public ZombieData bearData;
    public ZombieData rakedata;

    public Transform[] spawnPoints; // 좀비 AI를 소환할 위치들

    private List<LivingEntity> zombies = new List<LivingEntity>(); // 생성된 좀비들을 담는 리스트
    private int wave; // 현재 웨이브

    private void Update()
    {
        // 게임 오버 상태일때는 생성하지 않음
        if (GameManager.instance != null && GameManager.instance.isGameover)
        {
            return;
        }

        // 좀비를 모두 물리친 경우 다음 스폰 실행
        if (zombies.Count <= 0)
        {
            SpawnWave();
        }

        // UI 갱신
        UpdateUI();
    }

    // 웨이브 정보를 UI로 표시
    private void UpdateUI()
    {
        // 현재 웨이브와 남은 적 수 표시
        UIManager.instance.UpdateWaveText(wave, zombies.Count);
    }

    // 현재 웨이브에 맞춰 좀비들을 생성
    private void SpawnWave()
    {
        wave++;

        int spawnCount = Mathf.RoundToInt(wave * 1.2f);

        int bearCount = 0;

        int rakeCount = 0;

        if (wave >= 5)
        {
            bearCount = Mathf.FloorToInt((wave - 4) / 5f) + 1;
        }


        if (wave >= 10)
        {
            rakeCount = Mathf.FloorToInt((wave - 9) / 5f) + 1;
        }



        for (int i = 0; i < spawnCount; i++)
        {
            CreateZombie();
        }

        for (int i = 0; i < rakeCount; i++)
        {
            Createrake();
        }

        for (int i = 0; i < bearCount; i++)
        {
            CreateBear();
        }
        GameManager.instance.StartWaveTimer(wave);
    }

    private void Createrake()
    {

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Rake newrake = Instantiate(rakePrefab, spawnPoint.position, spawnPoint.rotation);

        newrake.Setup(rakedata);

        zombies.Add(newrake); // 리스트에 넣기 (좀비랑 곰을 같은 리스트에 담으면 관리 편해!)

        newrake.onDeath += () => zombies.Remove(newrake);

        newrake.onDeath += () => Destroy(newrake.gameObject, 10f);

        newrake.onDeath += () => GameManager.instance.AddScore(200); // 점수는 좀 더 높게 줘도 되고!
    }

    private void CreateBear()
    {

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Bear newBear = Instantiate(bearPrefab, spawnPoint.position, spawnPoint.rotation);

        newBear.Setup(bearData);

        zombies.Add(newBear); // 리스트에 넣기 (좀비랑 곰을 같은 리스트에 담으면 관리 편해!)

        newBear.onDeath += () => zombies.Remove(newBear);

        newBear.onDeath += () => Destroy(newBear.gameObject, 10f);

        newBear.onDeath += () => GameManager.instance.AddScore(200); // 점수는 좀 더 높게 줘도 되고!
    }
    // 좀비를 생성하고 생성한 좀비에게 추적할 대상을 할당
    private void CreateZombie()
    {

        ZombieData zombieData = zombieDatas[Random.Range(0, zombieDatas.Length)];

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Zombie zombie = Instantiate(zombiePrefab, spawnPoint.position, spawnPoint.rotation);

        zombie.Setup(zombieData);

        zombies.Add(zombie);

        zombie.onDeath += () => zombies.Remove(zombie);

        zombie.onDeath += () => Destroy(zombie.gameObject, 10f);

        zombie.onDeath += () => GameManager.instance.AddScore(100);

    }
}