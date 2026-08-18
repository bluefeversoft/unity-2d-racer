using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OilDropper : MonoBehaviour
{    
    [SerializeField] private OilSlickPool _pool;
    [SerializeField] private Vector2 _dropTimeRange = new(3f, 8f);
    [SerializeField] private Vector2 _lifeTimeRange = new(4f, 6f);
    [SerializeField] private float _dropScatter = 1.0f;

    private float _nextDropTime;
    private bool _running;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(!TryGetComponent<SplineWalker2D>(out _))
        {
            Debug.LogError("OilDropper missing SplineWalker2D");
            enabled = false;
            return;
        }

        if(_pool == null)
        {
            Debug.LogError("OilDropper missing OilSlickPool");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        RaceEvents.RaceOver += OnRaceOver;
        RaceEvents.RaceStart += OnRaceStart;
    }

    private void OnDisable()
    {
        RaceEvents.RaceOver -= OnRaceOver;
        RaceEvents.RaceStart -= OnRaceStart;
    }

    private void OnRaceStart()
    {
        _running = true;
        ScheduleDrop();
    }

    private void OnRaceOver(List<CarRaceData> list)
    {
        _running = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if(!_running) return;
        if (Time.time < _nextDropTime) return;

        DropOil();
        ScheduleDrop();
    }

    private void DropOil()
    {
        Vector2 offset = Random.insideUnitCircle * _dropScatter;
        Vector2 position = (Vector2)transform.position + offset;

        OilSlick slick = _pool.Get();
        slick.transform.position = position;

        float life = Random.Range(_lifeTimeRange.x, _lifeTimeRange.y);

        StartCoroutine(ReturnAfter(slick, life));
    }

    private IEnumerator ReturnAfter(OilSlick slick, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _pool.Release(slick);
    }

    private void ScheduleDrop()
    {
        _nextDropTime = Time.time + Random.Range(_dropTimeRange.x, _dropTimeRange.y);
    }
}
