using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelSequence", menuName = "Scriptable Objects/LevelSequence")]
public class LevelSequence : ScriptableObject
{
    public List<string> Levels = new List<string>();

    public int IndexOf(string scenePathOrName)
    {
        for (int i=0; i<Levels.Count; i++)
        {
            string level = Levels[i];
            if(level == scenePathOrName || System.IO.Path.GetFileNameWithoutExtension(level) == scenePathOrName)
            {
                return i;
            }
        }
        return -1;
    }
}
