using UnityEngine;

public class VFX_Torque : MonoBehaviour
{
    private ParticleSystem particles;
    public Torque torque;
    private Material mat;
    
    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        mat = particles.GetComponent<Renderer>().material;
    }

    void Update()
    {
        var e = particles.emission;
        e.rateOverTime = torque.angularVelocity;
        mat.SetFloat("_AngularVelocity", torque.angularVelocity);
    }
}
