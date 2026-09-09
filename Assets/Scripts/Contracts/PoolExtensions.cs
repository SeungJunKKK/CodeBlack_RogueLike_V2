using UnityEngine;

public static class PoolExtensions
{
    /// <summary>
    /// 풀에서 꺼낸 오브젝트면 풀로 반납하고, 아니면 파괴한다.
    /// </summary>
    public static void ReturnToPool(this Component self)
    {
        if (self.TryGetComponent(out PooledObject pooledObj))
        {
            pooledObj.Return();
        }
        else
        {
            Object.Destroy(self.gameObject);
        }
    }
}
