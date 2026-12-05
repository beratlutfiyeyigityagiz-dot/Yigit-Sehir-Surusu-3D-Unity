using UnityEngine;
public class CarController : MonoBehaviour {
    public float acceleration=17f, maxSpeed=34f, steering=82f;
    Rigidbody rb; float gas,brake,turn; Vector3 velocity;
    void Awake(){rb=GetComponent<Rigidbody>();if(!rb)rb=gameObject.AddComponent<Rigidbody>();rb.mass=1400;rb.drag=.18f;rb.angularDrag=3f;rb.interpolation=RigidbodyInterpolation.Interpolate;rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;}
    public void SetInput(float g,float b,float s){gas=g;brake=b;turn=s;}
    void Update(){
        if(!Application.isMobilePlatform){gas=Input.GetAxisRaw("Vertical");turn=Input.GetAxisRaw("Horizontal");brake=Input.GetKey(KeyCode.Space)?1:0;}
    }
    void FixedUpdate(){
        Vector3 flat=new Vector3(rb.velocity.x,0,rb.velocity.z);
        rb.AddForce(transform.forward*(gas*acceleration-brake*acceleration*1.4f),ForceMode.Acceleration);
        if(flat.magnitude>maxSpeed)rb.velocity=new Vector3(flat.normalized.x*maxSpeed,rb.velocity.y,flat.normalized.z*maxSpeed);
        if(flat.magnitude>.4f)rb.MoveRotation(rb.rotation*Quaternion.Euler(0,turn*steering*Time.fixedDeltaTime*Mathf.Clamp01(flat.magnitude/4f),0));
    }
}
