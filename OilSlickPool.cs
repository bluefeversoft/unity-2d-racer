using System;
using UnityEngine;
using UnityEngine.Pool;

public class OilSlickPool : MonoBehaviour
{
    [SerializeField] private OilSlick _slickPrefab;
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private ObjectPool<OilSlick> _pool;
    private int _createdCount = 0;

    public OilSlick Get() => _pool.Get();
    public void Release(OilSlick slick) => _pool.Release(slick);

    void Awake()
    {
        _pool = new ObjectPool<OilSlick>(
            createFunc: CreateSlick,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxSize
        );
    }

    private void OnDestroyItem(OilSlick slick)
    {
        Debug.Log($"[POOL] Destroy {slick.name}");
        Destroy(slick);
    }

    private void OnRelease(OilSlick slick)
    {
        slick.gameObject.SetActive(false);
        Debug.Log($"[POOL] OnRelease {slick.name}");
    }

    private void OnGet(OilSlick slick)
    {
        slick.gameObject.SetActive(true);
        Debug.Log($"[POOL] OnGet {slick.name}");
    }

    private OilSlick CreateSlick()
    {
        _createdCount++;
        OilSlick slick = Instantiate(_slickPrefab);
        slick.name = $"SLICK_{_createdCount:D2}";
        Debug.Log($"[POOL] CreateSlick {slick.name} total:{_createdCount}");
        return slick;
    }
}
