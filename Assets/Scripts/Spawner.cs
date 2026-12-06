using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    private const float FullCircleDegrees = 360f;
    private static readonly Vector3 AreaSize = new Vector3(1, 0, 1);

    [SerializeField] private Enemy _enemyPrefab;

    private ObjectPool<Enemy> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: CreateEnemy,
            actionOnGet: OnEnemyGet,
            actionOnRelease: OnEnemyRelease,
            actionOnDestroy: OnEnemyDestroy
        );
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, AreaSize);
    }
    public void Spawn()
    {
        Enemy enemy = _pool.Get();
        enemy.SetDirection(GetRandomDirection());
        enemy.transform.position = transform.position;
    }

    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(_enemyPrefab);
        enemy.Expired += OnEnemyExpired;
        return enemy;
    }

    private void OnEnemyGet(Enemy enemy) => enemy.gameObject.SetActive(true);

    private void OnEnemyRelease(Enemy enemy) => enemy.gameObject.SetActive(false);

    private void OnEnemyDestroy(Enemy enemy)
    {
        enemy.Expired -= OnEnemyExpired;
        Destroy(enemy.gameObject);
    }

    private void OnEnemyExpired(Enemy enemy)
    {
        _pool.Release(enemy);
    }

    private Vector3 GetRandomDirection()
    {
        float randomAngle = Random.Range(0f, FullCircleDegrees);
        Quaternion turnOnRandomAngle = Quaternion.Euler(0f, randomAngle, 0f);
        return turnOnRandomAngle * Vector3.forward;
    }

}
