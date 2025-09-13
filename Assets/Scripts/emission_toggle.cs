using UnityEngine;

public class emission_toggle : MonoBehaviour
{
    // Start is called before the first frame update
    public ParticleSystem particleSystem;

    private void Start()
    {
        particleSystem.enableEmission = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            particleSystem.enableEmission = true;
        }
        else
        {
            particleSystem.enableEmission = false;
        }
    }
}