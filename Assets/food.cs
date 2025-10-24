using UnityEngine;



public class food : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject mathPanel;
    public GameObject madPanel;
    public GameObject videoPanel;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void changeThat(string nameOfPanel)
    {
        mathPanel.SetActive(nameOfPanel == "math");
        madPanel.SetActive(nameOfPanel == "mad");
        videoPanel.SetActive(nameOfPanel == "video");
    }
}
