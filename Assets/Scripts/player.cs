using UnityEngine;

public class player : MonoBehaviour
{
    // Start is called before the first frame update
    private float speed = 15.6f;

    private Vector3 direction;
    public Transform cameraT;
    public ParticleSystem ps;
    private AudioSource thrust;
    private Vector3 prev_pos;
    //public Transform wing;
    Vector3 curr_pos;

    int i;
    private void Start()
    {
        cameraT = Camera.main.transform;
        thrust = (AudioSource)gameObject.GetComponent<AudioSource>();
        prev_pos = transform.position;
        curr_pos = transform.position;
        i = 0;
    }

    // Update is called once per frame
    private void Update()
    {
       /* if (gameObject.GetComponent<Rigidbody>().velocity.y < 0)
        {
            ps.transform.localEulerAngles = new Vector3(388, 0, 180);
        }
        else
        {
            ps.transform.localEulerAngles = new Vector3(0, 180, 0);
        }*/
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        direction = input.normalized;
        if (direction.z >= 0)
        {
            direction.z = 0;
        }
        Vector3 velocity = speed * direction;
        Vector3 move_amout = velocity * Time.deltaTime;
        if (input != Vector3.zero)
        {
            //transform.eulerAngles = Vector3.up * (direction.z*Mathf.Rad2Deg);
            transform.Translate(transform.forward * speed * Time.deltaTime, Space.World);
        }
        if (ps.emission.enabled == true)
        {
            transform.position += transform.forward * 15.6f * Time.deltaTime;

            if (!thrust.isPlaying)
                thrust.Play();
            if (Input.GetKey(KeyCode.Space))
            {
                //ps.transform.localPosition = new Vector3(0, -0.5f, -1);
                transform.position += Vector3.up * 40 * Time.deltaTime;
                //  wing.eulerAngles = Vector3.Lerp(new Vector3(0,0,90),new Vector3(0,0,0),3);
            }
            else
            {
                // wing.eulerAngles = Vector3.Lerp(new Vector3(0, 0, 0), new Vector3(0, 0, 90), 3);
            }

        }
        else
        {

            ps.transform.localPosition = new Vector3(0, 0, -1);
            if (Input.GetKey(KeyCode.Space))
            {
                //  wing.eulerAngles = Vector3.Lerp(new Vector3(0, 0, 90), new Vector3(0, 0, 0), 3);
                transform.position += Vector3.up * 15 * Time.deltaTime;
            }
            else
            {
                //wing.eulerAngles = Vector3.Lerp(new Vector3(0, 0, 0), new Vector3(0, 0, 90), 3);
            }
            if (thrust.isPlaying)
            {
                thrust.Stop();
            }
        }
    }

    private void LateUpdate()
    {


        transform.eulerAngles = Vector3.up * (direction.x * Mathf.Rad2Deg * Mathf.PI / 2 + cameraT.eulerAngles.y + direction.z * Mathf.PI * Mathf.Rad2Deg);
    }
}