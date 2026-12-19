using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Scene Prompt")]
public class ScenePrompt : ScriptableObject
{
    [TextArea] public string prompt;
    public ActorRole roleA;
    public ActorRole roleB;




}