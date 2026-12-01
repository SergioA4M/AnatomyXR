using UnityEngine;

public class InfoPosicion : MonoBehaviour
{
   void Update(){
    //pulsa play y mueve el padre en la vista Scene para ver como cambian
     Debug.Log($"{name} → mundo: {transform.position}  |  local: {transform.localPosition}");
   }
   
}
