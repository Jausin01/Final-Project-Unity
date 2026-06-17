using UnityEngine;

public class SkillPickup : MonoBehaviour
{
    [SerializeField] private SkillData skill;
    [SerializeField] private AudioClip pickupSound;

    public void Init(SkillData newSkill)
    {
        skill = newSkill;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerSkillController skills = other.GetComponent<PlayerSkillController>();

        if (skills == null)
            return;

        skills.SetSkill(skill);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}