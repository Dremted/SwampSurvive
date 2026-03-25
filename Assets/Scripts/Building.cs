using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour
{
    [SerializeField] private BuildingTypeSO buidingTypeSO;

    public BuildingTypeSO GetBuidingTypeSO()
    {
        return buidingTypeSO;
    }
}
