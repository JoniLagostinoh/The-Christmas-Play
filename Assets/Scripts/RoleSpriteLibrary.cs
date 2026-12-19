using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Role Sprite Library")]
public class RoleSpriteLibrary : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public ActorRole role;
        public Sprite sprite;
    }

    [SerializeField] private Entry[] entries;

    public Sprite Get(ActorRole role)
    {
        foreach (var e in entries)
            if (e.role == role) return e.sprite;

        Debug.LogError($"No sprite set for role {role}", this);
        return null;
    }
}