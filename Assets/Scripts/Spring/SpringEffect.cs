using UnityEngine;

public class StableSpringSphere : MonoBehaviour
{
    [Header("Anchor (rest reference point)")]
    public Transform anchor;

    [Header("Spring Settings")]
    public float springStrength = 30f;
    public float damping = 6f;

    [Header("Physics")]
    public float mass = 1f;

    private Vector3 velocity;

    void Start()
    {
        velocity = Vector3.down;
    }

    void FixedUpdate()
    {
        /**
         * The timestep represents the amount of simulated time between two physics updates.
         * Using fixedDeltaTime ensures consistent physics calculations regardless of frame rate.
         * By default, Unity's fixed timestep is 0.02 seconds, corresponding to 50 physics updates per simulated second.
        **/
        float dt = Time.fixedDeltaTime;

        /**
         * Gravity force (Fg = mg)
         * Gravity is applied in the downward direction, scaled by the mass of the object.
         * The heavier the object, the greater the gravitational force acting upon it.
        **/
        Vector3 gravity = Physics.gravity * mass;

        /** 
         * Spring displacement
         * The displacement vector contains both the distance and direction from the anchor to the object.
        **/
        Vector3 displacement = transform.position - anchor.position;

        /** 
         * Spring force (Hooke's Law)
         * F = -k * x
         * Spring strength (k): The stiffness of the spring.
         * Displacement (x): How far the object is from the anchor.
        **/
        Vector3 springForce = -springStrength * displacement;

        /** 
         * Damping force
         * F = -c * v
         * Damping (c): The resistance to motion.
         * Velocity (v): The speed and direction of the object.
        **/
        Vector3 dampingForce = -damping * velocity;

        /** 
         * Total force
         * The total force acting on the object is the sum of the spring force, damping force, and gravity.
        **/
        Vector3 force = springForce + dampingForce + gravity;

        /** 
         * Acceleration (F = m a)
         * Using Newton's second law, we convert the total force into acceleration.
         * For the same force, a heavier object accelerates less than a lighter object.
         * For the same spring stiffness, displacement and damping coefficient:
            - Low mass: Faster, more responsive oscillations.
            - High mass: Slower oscillations, giving the impression of a heavier object.
        **/
        Vector3 acceleration = force / mass;

        /** 
         * Integrate velocity
         * Acceleration represents the rate of change of velocity over time.
         * The object is still moving downward, but its downward movement is slowing because the resulting acceleration is directed upward.
        **/
        velocity += acceleration * dt;

        /** 
         * Integrate position
         * Velocity (upward and downward) represents the rate of change of position over time.
         * We use the newly calculated velocity to move the object.
        **/
        transform.position += velocity * dt;
    }
}