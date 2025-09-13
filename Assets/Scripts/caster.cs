using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class caster : MonoBehaviour
{
    public LayerMask mask;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hitInfo;
        if(Physics.Raycast(ray, out hitInfo, 100f, mask, QueryTriggerInteraction.Ignore))
        {
            if (hitInfo.collider.CompareTag("enemy"))
            {
                GameObject detected =  hitInfo.collider.gameObject;
                BoxCollider enem_Bc = detected.GetComponent<BoxCollider>();
                
                Destroy(detected);

            }
            Debug.DrawLine(ray.origin, hitInfo.point,Color.red);
        }
        else
        {
            Debug.DrawLine(ray.origin, ray.direction * 100 + ray.origin, Color.green);
        }
    }
}
