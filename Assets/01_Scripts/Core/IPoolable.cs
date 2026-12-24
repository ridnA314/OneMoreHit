using System;

// PrefabPool로 돌려쓰는 물건. 없애는 대신 다 썼다고 알려 풀로 돌아간다
public interface IPoolable<T>
{
    event Action<T> Finished;
}
