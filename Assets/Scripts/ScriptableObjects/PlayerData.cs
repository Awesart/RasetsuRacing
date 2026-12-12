using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public float jumpHeight;
    public float jumpTime;
    public float horizontalDistance;
    public float horizontalVelocity;
    public float gravityMul;
}
