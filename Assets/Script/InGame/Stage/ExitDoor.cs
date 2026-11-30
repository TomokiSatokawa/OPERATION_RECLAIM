using InGame;
using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    private bool _isInteracted = false;
    public void Interact()
    {
        GameManager.Instance.GameClear();
        _isInteracted = true;
    }

    public bool IsValid()
    {
        return !_isInteracted;
    }
}
