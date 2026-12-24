using UnityEngine;
using UnityEngine.Pool;

// 자주 나타났다 사라지는 프리팹을 없애지 않고 돌려쓴다. 지난번 상태를 지우는 일은 꺼낸 물건이 스스로 한다
public class PrefabPool<T> where T : Component, IPoolable<T>
{
    private readonly T _prefab;
    private readonly Transform _root;
    private readonly ObjectPool<T> _pool;

    // 만든 쪽이 꺼져도 남은 물건이 끝까지 움직이도록 씬의 최상위에 모아 둔다
    public PrefabPool(T prefab)
    {
        _prefab = prefab;
        _root = new GameObject($"{prefab.name}Pool").transform;
        _pool = new ObjectPool<T>(Create, actionOnRelease: Deactivate);
    }

    public T Get(Vector2 position)
    {
        T instance = _pool.Get();

        // 콜라이더가 지난 자리에서 켜지지 않도록 옮긴 다음에 켠다
        instance.transform.position = position;
        instance.gameObject.SetActive(true);
        return instance;
    }

    private T Create()
    {
        T instance = Object.Instantiate(_prefab, _root);
        Deactivate(instance);
        instance.Finished += _pool.Release;
        return instance;
    }

    private static void Deactivate(T instance)
    {
        instance.gameObject.SetActive(false);
    }
}
