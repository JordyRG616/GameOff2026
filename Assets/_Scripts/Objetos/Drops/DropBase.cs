using UnityEngine;
using UnityEngine.EventSystems;

public abstract class DropBase : MonoBehaviour, IPointerClickHandler
{
    public Signal<DropBase> OnClicked = new();
    
    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick();
        OnClicked.Fire(this);
    }

    protected abstract void OnClick();
}
