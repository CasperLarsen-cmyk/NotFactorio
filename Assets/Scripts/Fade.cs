using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    public float time = 2;
    float timer;

    Image image;
    Color color;
    Color colorTrans;
    void Start()
    {
        image = GetComponent<Image>();
        color = image.color;
        colorTrans = color;
        colorTrans.a = 0;
        image.color = colorTrans;
    }

    // Update is called once per frame
    void Update()
    {
        timer += System.MathF.Min(Time.deltaTime, 0.05f) / time;
        image.color = Color.Lerp(colorTrans, color, timer);
        if (timer > 1)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(true);
            }
            Destroy(this);
        }
    }
}
