using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Health health;
    public Image fill;
    public TMP_Text label;
    public bool faceCamera = false;

    public Color fullColor = new Color(0.2f, 0.9f, 0.2f);
    public Color lowColor = new Color(0.9f, 0.15f, 0.15f);

    void Start()
    {
        if (fill == null)
        {
            foreach (Image image in GetComponentsInChildren<Image>(true))
                if (image.name == "Fill")
                    fill = image;
        }

        if (label == null)
            label = GetComponentInChildren<TMP_Text>(true);

        if (fill == null)
            Debug.LogWarning(name + ": Health Bar has no Fill. Name the green image \"Fill\" or drag it into the Fill slot.");
    }

    void LateUpdate()
    {
        if (health == null)
            health = GetComponentInParent<Health>();
        if (health == null || fill == null)
            return;

        float fraction = Mathf.Clamp01(health.current / health.maxHealth);

        RectTransform fillRect = fill.rectTransform;
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(fraction, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        fill.color = Color.Lerp(lowColor, fullColor, fraction);

        if (label != null)
            label.text = "HP " + Mathf.CeilToInt(health.current);

        if (faceCamera)
            transform.rotation = Camera.main.transform.rotation;
    }
}
