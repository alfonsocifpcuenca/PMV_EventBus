using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class EventEmisor : MonoBehaviour
{
    [SerializeField] private string _message;

    private IEventService _eventService;
    private Button _button;

    private void Awake()
    {
        this._eventService = ServiceLocator.Get<IEventService>();
        this._button = GetComponent<Button>();

        this._button.onClick.AddListener(SendMessage);
    }

    private void SendMessage()
    {
        TestEvent testEvent = new TestEvent();
        testEvent.Message = this._message;

        this._eventService.Publish(testEvent);
    }    
}
