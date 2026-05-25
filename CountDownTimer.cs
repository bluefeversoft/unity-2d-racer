using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class CountDownTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;

    private bool _started;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameInput.Instance == null)
        {
            Debug.LogError("GameInput.Instance missing from scene");
            enabled = false;
            return;
        }

        if (_label == null)
        {
            Debug.LogError("CountDownTimer label missing");
            enabled = false;
            return;
        }
        _label.gameObject.SetActive(false);
        GameInput.Instance.StartRacePressed += OnStartRacePressed;
    }

    private void OnDisable()
    {
        if (GameInput.Instance == null) return;
        GameInput.Instance.StartRacePressed -= OnStartRacePressed;
    }

    private void OnStartRacePressed()
    {
        if(_started) return;
        _started = true;
        StartCoroutine(RunCountDown());
    }

    private IEnumerator RunCountDown()
    {
        _label.gameObject.SetActive(true);
        
        yield return new WaitForSeconds(1f);

        _label.text = "2";
        yield return new WaitForSeconds(1f);

        _label.text = "1";
        yield return new WaitForSeconds(1f);

        _label.text = "GO!";
        RaceEvents.EmitRaceStart();
        yield return new WaitForSeconds(0.3f);

        _label.gameObject.SetActive(false);
    }
}
