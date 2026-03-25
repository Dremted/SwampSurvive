using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingGhost : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (BuilderManager.Instance != null)
        {
            BuilderManager.Instance.OnSetBuildingType += BuilderGhost_OnSetBuildingType;

            UpdateVisual(BuilderManager.Instance.GetActiveBuildingType());
        }
    }

    private void OnDisable()
    {
        BuilderManager.Instance.OnSetBuildingType -= BuilderGhost_OnSetBuildingType;
    }

    private void BuilderGhost_OnSetBuildingType(object sender, BuildingTypeSO e)
    {

    }

    void Update()
    {
        transform.position = UtilClass.GetMouseWorldPosition();
    }

    private void UpdateVisual(BuildingTypeSO buildingType)
    {
        if (buildingType != null)
        {
            spriteRenderer.sprite = buildingType.sprite;
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        spriteRenderer.enabled = true;
    }

    private void Hide()
    {
        spriteRenderer.enabled = false;
    }
}
