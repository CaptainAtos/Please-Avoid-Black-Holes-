using UnityEngine;

public class GunParticles : MonoBehaviour
{
    [SerializeField] private ParticleSystem gunParticles1;
    [SerializeField] private ParticleSystem gunParticles2;

    void Shoot() 
    {
        gunParticles1.Play();
        gunParticles2.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            Shoot();
        }        
    }
}
