using UnityEngine;
using UnityEngine.UI;

public class TurboUI : MonoBehaviour
{
    [SerializeField] private ShipController shipController;
    [SerializeField] private Image turboFillImage;

    private void Update()
    {
        float turboDuration = shipController.GetTurboDuration();
        float turboTimeLeft = shipController.GetTurboTimeLeft();
        float turboCooldown = shipController.GetTurboCooldown();
        float turboCooldownTimer = shipController.GetTurboCooldownTimer();

        if (turboCooldownTimer > 0f)
        {
            turboFillImage.fillAmount = 1f - (turboCooldownTimer / turboCooldown);
        }
        else
        {
            turboFillImage.fillAmount = turboTimeLeft / turboDuration;
        }
    }
}