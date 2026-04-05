using UnityEngine;
using UnityEngine.UI;

public class TraductionManager : MonoBehaviour
{
    public static TraductionManager Instance;

    public Text Title;
    public Text Text1;
    public Text Text2;
    public Text Text3;
    public Text ButtonUKText;
    public Text ButtonESText;
    public Text ButtonCATText;

    void Awake()
    {
        if(Instance != this && Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void Translate(ScriptableTraductions traduction)
    {
        Title.text = traduction.Title;
        Text1.text = traduction.Text1;
        Text2.text = traduction.Text2;
        Text3.text = traduction.Text3;
        ButtonUKText.text = traduction.ButtonUKText;
        ButtonESText.text = traduction.ButtonESText;
        ButtonCATText.text = traduction.ButtonCATText;
    }
}
