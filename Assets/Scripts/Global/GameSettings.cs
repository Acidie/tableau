using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "GameSettings")]
public class GameSettings : ScriptableObject
{
    private static GameSettings _instance;
    public static GameSettings Instance
    {

        get
        {
            if (!_instance)
            {
                _instance = Resources.Load<GameSettings>("Data/GameSettings"); // Load by asset name
                if (!_instance)
                {
                    Debug.LogError("GameSettings asset not found in Resources folder!");
                }
            }
            return _instance;
        }
        set
        {

        }
    }


    public GameObject Prefab_PersonCard;
    public GameObject Prefab_PersonalCard;
}