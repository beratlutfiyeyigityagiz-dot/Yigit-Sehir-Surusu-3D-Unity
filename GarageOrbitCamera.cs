using UnityEngine;
public class GarageOrbitCamera : MonoBehaviour {
    public Transform target; public float distance=8.5f, minDistance=4f, maxDistance=15f, height=2.4f;
    float yaw=28f; bool driving; int view=2; Vector3 velocity;
    void LateUpdate() {
        if(!target)return;
        if(!driving) {
            if(Input.GetMouseButton(0)){yaw+=Input.GetAxis("Mouse X")*4f;}
            if(Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Moved) yaw+=Input.GetTouch(0).deltaPosition.x*.16f;
            Vector3 dir=Quaternion.Euler(0,yaw,0)*new Vector3(0,0,-distance);
            Vector3 desired=target.position+dir+Vector3.up*height;
            transform.position=Vector3.SmoothDamp(transform.position,desired,ref velocity,0.12f);
            transform.LookAt(target.position+Vector3.up*.8f);
        } else {
            Vector3 offset;
            if(view==0) offset=new Vector3(0,1.15f,1.9f); // bumper view
            else if(view==1) offset=new Vector3(0,1.35f,.15f); // cockpit approximation
            else offset=new Vector3(0,2.5f,-5.8f);
            Vector3 desired=target.position+target.TransformDirection(offset);
            transform.position=Vector3.Lerp(transform.position,desired,Time.deltaTime*8f);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position+target.forward*8f+Vector3.up*1.1f-transform.position),Time.deltaTime*8f);
        }
    }
    public void SetDriving(bool v){driving=v;}
    public void SetView(int v){view=Mathf.Clamp(v,0,2);}
    public void Zoom(float amount){distance=Mathf.Clamp(distance+amount,minDistance,maxDistance);}
}
