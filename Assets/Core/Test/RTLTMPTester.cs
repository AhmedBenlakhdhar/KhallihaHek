using UnityEngine;

public class RTLTMPTester : MonoBehaviour
{
    public SubtitleManager subtitleManager;
    [TextArea(3, 10)]
    public string text;
    public float duration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [MyBox.ButtonMethod]
    public void UpdateText()
    {
        subtitleManager.ShowSubtitle(text, duration);
    }
}
