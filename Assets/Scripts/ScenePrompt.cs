using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Scene Prompt")]
public class ScenePrompt : ScriptableObject
{
    [TextArea] public string prompt;
    public ActorRole roleA;
    public ActorRole roleB;



    private void OnValidate()
    {
       
     
        if (roleA == roleB || defaultBadRole(roleA) || defaultBadRole(roleB))
          Warning.Error("WARNING: " + this.name + " needs two different playable roles (" + prompt + ")");

    }

    bool defaultBadRole(ActorRole role)
    {
        return role == ActorRole.None;
    }
}