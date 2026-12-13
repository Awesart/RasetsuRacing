using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public float jumpHeight;
    public float jumpTime;
    public float maxRunSpeed;
    public float runAccel;
    public float gravityMul;
}
