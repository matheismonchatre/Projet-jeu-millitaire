using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private ControleurTopDown _player;

    private void LateUpdate()
    {
        Vector3 playerPostion = _player.transform.position;
        //transform.position = playerPostion; // suis de puis le centre du player
        transform.position = new Vector3(playerPostion.x, playerPostion.y+10, playerPostion.z); // Distance player x camera
    }
    //void LateUpdate()
    //{
    //}
}
