using UnityEngine;
using UnityEngine.EventSystems;
public class HoldDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
    public int control; bool held;
    public void OnPointerDown(PointerEventData e){held=true;}
    public void OnPointerUp(PointerEventData e){held=false;Apply();}
    public void OnPointerExit(PointerEventData e){held=false;Apply();}
    void Update(){if(!held||GameBootstrap.I==null||GameBootstrap.I.carController==null)return;Apply();}
    void Apply(){if(GameBootstrap.I==null||GameBootstrap.I.carController==null)return;
        float gas=control==0&&held?1:0, brake=control==1&&held?1:0, steer=control==2&&held?-1:control==3&&held?1:0;
        GameBootstrap.I.carController.SetInput(gas,brake,steer);
    }
}
