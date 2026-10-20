using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Music Data", menuName = "Scriptable Objects/MusicData", order = 1)]
public class MusicData : ScriptableObject
{
    public List<MusicGenre> AllGenres = new List<MusicGenre>();
}
