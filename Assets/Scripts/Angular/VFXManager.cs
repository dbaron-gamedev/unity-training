using UnityEngine;

public class VFXManager : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps;
    [SerializeField] private Torque torqueScript;
    [SerializeField] private float particleMultiplier;
   
    void Start()
    {
        if (torqueScript == null)
        {
            torqueScript = GetComponent<Torque>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        ApplyParticles();
    }

    private void ApplyParticles()
    {
        float angularVelocity = torqueScript.angularVelocity;
        Color baseColor = Color.white;
        Color finalColor = Color.red;
       
        var emission = ps.emission;
        var main = ps.main;
        var color =ps.main.startColor;
        
       main.startColor =Color.Lerp(baseColor, finalColor, angularVelocity/10 );
        emission.rateOverTime = angularVelocity *  particleMultiplier;
    }
}
