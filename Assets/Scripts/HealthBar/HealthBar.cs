using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("UI")]
    public Slider slider;
    //public Gradient gradient;
    public Image fill;

    [Header("Follow")]
    public Vector3 offset = new Vector3(0, 0.002f, 0); // vị trí lệch lên đầu nhân vật
    private Transform target;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Luôn đặt thanh máu trên đầu target
            transform.position = target.position + offset;

            // Quay về hướng camera
            if (cam != null)
                transform.LookAt(transform.position + cam.transform.forward);
        }
    }

    public void SetTarget(Transform t)
    {
        target = t;
    }

    public void SetMaxHealth(int health)
    {
        if (slider == null) return;

        slider.maxValue = health;
        slider.value = health;

        //if (fill != null && gradient != null)
            //fill.color = gradient.Evaluate(1f);
    }

    public void SetHealth(int health)
    {
        if (slider == null) return;

        slider.value = health;

        //if (fill != null && gradient != null)
           // fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
