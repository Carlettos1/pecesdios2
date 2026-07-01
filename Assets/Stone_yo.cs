using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Stone_yo : MonoBehaviour, IInteractable
{

    public GameObject menu;
    public GamingResources res;
    [SerializeField] private float gatherCooldown = 5.0F;
    [HideInInspector] public float cooldown = 0.0F;

    void Start()
    {
        menu.SetActive(false);
        cooldown = this.gatherCooldown;
    }

    void IInteractable.ShowUI()
    {
        menu.SetActive(true);
    }

    void IInteractable.HideUI()
    {
        menu.SetActive(false);
    }

    void IInteractable.Interact()
    {
        this.cooldown = MathF.Max(0.0F, this.cooldown - Time.fixedDeltaTime);
        if (InputSystem.actions["Interact"].IsPressed() && this.cooldown <= 0.0F)
        {
            Gather();
            this.cooldown = this.gatherCooldown;
        }
    }

    public void Gather()
    {
        res.stone += res.stoneLevel;
    }
}
