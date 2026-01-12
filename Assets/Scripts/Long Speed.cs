using UnityEngine;

[CreateAssetMenu(fileName = "Long Speed", menuName = "LongSpeedSO")]
public class NewScriptableObjectScript : ScriptableObject
{
    [SerializeField] string poweruptype;
    [SerializeField] float valueChange;
    [SerializeField] float time;
}
