using UnityEngine;

[CreateAssetMenu(fileName = "TorquePowerUPOS", menuName = "Scriptable Objects/TorquePowerUPOS")]
public class TorquePowerUPOS : ScriptableObject
{
    [SerializeField] string poweruptype;
    [SerializeField] float valueChange;
    [SerializeField] float time;
}
