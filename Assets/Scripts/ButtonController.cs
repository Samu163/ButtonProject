using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float holdThreshold = 0.4f;
    public float doubleClickDelay = 0.25f;

    private bool isHeld;
    private int clickCount;
    private CancellationTokenSource tokenSource;

    public void OnPointerDown(PointerEventData data)
    {
        isHeld = false;
        tokenSource = new CancellationTokenSource();
        WaitForHold(tokenSource.Token);      
    }

    public void OnPointerUp(PointerEventData data)
    {
        tokenSource.Cancel();
        if (isHeld)
        {
            Debug.Log("Release Button");
            return;
        }

        clickCount++;
        if (clickCount == 1)
        {
            tokenSource = new CancellationTokenSource(); 
            WaitForDoubleClick(tokenSource.Token);
        }
    }

    async void WaitForHold(CancellationToken token)
    {
        await Task.Delay((int)(holdThreshold * 1000));
        if (token.IsCancellationRequested)
        {
            return;
        }

        isHeld = true;
        Debug.Log("Button Held");
    }

    async void WaitForDoubleClick(CancellationToken token)
    {
        await Task.Delay((int)(doubleClickDelay * 1000));
        if (token.IsCancellationRequested)
        { 
            return;
        }

        if (clickCount >= 2)
        {
            Debug.Log("Doble click");
        }
        else
        {
            Debug.Log("One click");
        }
        clickCount = 0;
    }

    private void OnDestroy()
    {
        tokenSource.Cancel();
    }
}