using TMPro;
using UnityEngine;

public class GlobalWoodTextUpdater : MonoBehaviour
{
    public GamingResources res;
    [HideInInspector] public TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        text.SetText(
            "Wood: " + res.wood + " (lvl " + res.woodLevel + ")\n"
            + "Stone: " + res.stone + " (lvl " + res.stoneLevel + ")\n"
        );
    }
}
