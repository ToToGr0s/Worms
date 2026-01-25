using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Player target;
    [SerializeField] Slider slider;
    [SerializeField] Transform followTarget;
    [SerializeField] Vector3 offset;

    public void LateUpdate()
    {
        if (target == null) return;

        float h = target.GetCurrentHealth();
        slider.value = h;

        if (followTarget != null)
        {
            transform.position = followTarget.position + offset;
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        }
    }
}
