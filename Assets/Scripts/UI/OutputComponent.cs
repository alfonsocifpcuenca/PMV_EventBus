using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class OutputComponent : MonoBehaviour
{
    private IEventService _eventService;
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._eventService = ServiceLocator.Get<IEventService>();
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        this._eventService.Subscribe<TestEvent>(AddText);
    }

    private void OnDisable()
    {
        this._eventService.Unsubscribe<TestEvent>(AddText);
    }

    private void AddText(GameEventBase parameteres)
    {
        DateTime now = DateTime.Now;
        TestEvent data = (TestEvent)parameteres;
        this._textMeshProUGUI.text += $"\n[{now}] {data.Message}";
    }
}
