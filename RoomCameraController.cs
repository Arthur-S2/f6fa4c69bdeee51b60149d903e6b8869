using UnityEngine;

public class RoomCameraController : MonoBehaviour
{
    public Transform player;
    public Vector2 roomSize = new Vector2(16f, 9f);
    public float smooth = 4f;

    private Vector3 targetPos;

    void LateUpdate()
    {
        // Posição do jogador
        Vector2 pos = player.position;

        // Em qual sala o jogador está?
        int roomX = Mathf.FloorToInt(pos.x / roomSize.x);
        int roomY = Mathf.FloorToInt(pos.y / roomSize.y);

        // Centro da sala
        targetPos = new Vector3(
            roomX * roomSize.x + roomSize.x / 2f,
            roomY * roomSize.y + roomSize.y / 2f,
            -10f
        );

        // Lerp suave
        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            Time.deltaTime * smooth
        );
    }
}
