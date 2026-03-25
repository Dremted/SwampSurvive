using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuilderManager : MonoBehaviour
{
    public static BuilderManager Instance {  get; private set; }

    public event EventHandler<BuildingTypeSO> OnSetBuildingType; 

    [SerializeField] private ListBuildingTypeSO listBuildingType;
    private BuildingTypeSO buildingType;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (listBuildingType == null)
        {
            Debug.LogError("ListBuildingTypeSO do not in BuilderManager!");
            return;
        }

        if (listBuildingType.buildingsTypeSO.Count > 0)
        {
            SetBuilding(0);
        }
    }

    private void Start()
    {
        GameInput.Instance.OnClickLeftButtonMouse += BuilderManager_OnClickLeftButtonMouse;
        GameInput.Instance.OnNumberPressed += BuilderManager_OnNumberPressed;
    }

    private void BuilderManager_OnNumberPressed(object sender, int e)
    {
        int newIndex = e - 1;
        if (newIndex >= 0 && newIndex < listBuildingType.buildingsTypeSO.Count)
        {
            SetBuilding(newIndex);
        }
    }

    private void BuilderManager_OnClickLeftButtonMouse(object sender, EventArgs e)
    {
        Instantiate(buildingType.prefab, UtilClass.GetMouseWorldPosition(), Quaternion.identity);
    }

    private void SetBuilding(int index)
    {
        buildingType = listBuildingType.buildingsTypeSO[index];
        OnSetBuildingType?.Invoke(this, buildingType);
    }

    public BuildingTypeSO GetActiveBuildingType()
    {
        return buildingType;
    }
}
