using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public ScriptableTraductions UK;
    public ScriptableTraductions ES;
    public ScriptableTraductions CAT;

    public void ClickUK()
    {
        TraductionManager.Instance.Translate(UK);
    }

    public void ClickES()
    {
        TraductionManager.Instance.Translate(ES);
    }

    public void ClickCAT()
    {
        TraductionManager.Instance.Translate(CAT);
    }
}
