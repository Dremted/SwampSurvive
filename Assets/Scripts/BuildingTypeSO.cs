using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Building Type")]
public class BuildingTypeSO : ScriptableObject
{
    public string buildingTypeName;
    public GameObject prefab;
    public Sprite sprite;
}
