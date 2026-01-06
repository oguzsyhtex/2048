using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Create NumberColorData", fileName = "NumberColorData", order=0)]
public class NumberColorData : ScriptableObject
{
    public List<Color> NumberColor;
}
