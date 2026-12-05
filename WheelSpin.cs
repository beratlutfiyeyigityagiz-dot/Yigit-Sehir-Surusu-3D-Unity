using UnityEngine;
public class WheelSpin : MonoBehaviour {
    public float degreesPerSecond=900f;
    void Update(){
        float speed=0;
        if(GameBootstrap.I!=null && GameBootstrap.I.carController!=null) {
            var rb=GameBootstrap.I.carController.GetComponent<Rigidbody>();
            if(rb)speed=rb.velocity.magnitude;
        }
        if(speed>.15f) transform.Rotate(Vector3.right,degreesPerSecond*(speed/34f)*Time.deltaTime,Space.Self);
    }
}
