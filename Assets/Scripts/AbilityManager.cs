using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[Serializable]
public class AbilityData
{
    public Sprite abilitySprite;
    public Button abilityButton;
    public Text abilityCountText;
    public GameObject lockObj;
    public int abilityCount;
    public int unlockLevel;
    public string abilityName;
    public string abilityDetails;
}

public class AbilityManager : MonoBehaviour
{
    public static AbilityManager Instance;
    [SerializeField] private AbilityData[] abilityDataRef;
    public LayerMask obstacleLayer;

    private Spawner spawner;
    private int currentlevel;
    private int currentAbilityActive = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    void Start()
    {
        abilityDataRef[0].abilityButton.onClick.AddListener(SelectAbility);
        abilityDataRef[1].abilityButton.onClick.AddListener(RocketAbility);
        abilityDataRef[2].abilityButton.onClick.AddListener(WandAbility);
        abilityDataRef[3].abilityButton.onClick.AddListener(HammerAbility);
    }
    public void SetUp(List<int> abilitycounts, int level, Spawner sp)
    {
        for (int i = 0; i < abilityDataRef.Length; i++)
        {
            int num = 0;
            if(i < abilitycounts.Count)
            {
                num = abilitycounts[i];
            }
            SetAbilityCount(i, num);
        }
        currentlevel = level;
        spawner = sp;
        currentAbilityActive = -1;
        AbilityStatus();
    }



    private void SetAbilityCount(int index, int num)
    {
        if(index >= 0 && index < abilityDataRef.Length)
        {
            abilityDataRef[index].abilityCount = num;
            abilityDataRef[index].abilityCountText.text = $"x{num}";
        }
    }

    private void AbilityStatus()
    {
        for (int i = 0; i < abilityDataRef.Length; i++)
        {
            bool initial = false;
            bool isActive = false;
            if (abilityDataRef[i].unlockLevel <= currentlevel)
            {
                initial = true;
                if (abilityDataRef[i].abilityCount > 0)
                    isActive = true;
            }
            else
            {
                abilityDataRef[i].abilityCountText.text = $"Lv {abilityDataRef[i].unlockLevel}";
            }
            abilityDataRef[i].abilityButton.interactable = isActive;
            abilityDataRef[i].lockObj.SetActive(!initial);
        }
    }
    private void SelectAbility()
    {
        currentAbilityActive = 0;
        if (spawner != null && spawner.CurrentSelectedShape != null)
        {
            spawner.CurrentSelectedShape.ResetSelectShape();
            AbilityUsed(true);
        }
        
    }
    private void RocketAbility()
    {
        currentAbilityActive = 1;
        if (spawner != null)
        {
            if (spawner.RocketAbility())
            {
                AbilityUsed(true);
            }
        }
    }
    private void WandAbility()
    {
        currentAbilityActive = 2;
        if (spawner != null)
        {
            bool isused = false;
            if (spawner.CurrentSelectedShape != null)
            {
                spawner.CurrentSelectedShape.ShapeOut();
                isused = true;
            }
            else
            {
                if (spawner.WandAbility())
                {
                    isused = true;
                }
            }
            AbilityUsed(isused);
        }
    }
    private void HammerAbility()
    {
        if(currentAbilityActive != 3)
        {
            currentAbilityActive = 3;
            SetButtonsDisable();
        }
        else
        {
            ResetActiveAbility();
        }
        
    }
    private void Update()
    {
        if(currentAbilityActive == 3)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 screenPosition = Input.mousePosition;

                Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

                //Collider2D hit = Physics2D.OverlapCircle(worldPosition, 1, obstacleLayer);
                //if (hit != null)
                //{

                //}

                RaycastHit2D hitobj = Physics2D.Raycast(worldPosition, Vector2.zero, 10f, obstacleLayer);
                if (hitobj.collider != null && hitobj.collider is PolygonCollider2D && (hitobj.transform.CompareTag("Obstacle") || hitobj.transform.gameObject.CompareTag("Gate")))
                {
                    hitobj.transform.gameObject.SetActive(false);
                    AbilityUsed(true);
                }
                else
                {
                    ResetActiveAbility();
                }
            }
        }
    }

    private void SetButtonsDisable()
    {
        abilityDataRef[currentAbilityActive].abilityButton.interactable = false;
    }

    public void AbilityUsed(bool used)
    {
        int num = 0;
        if(used)
        {
            num = -1;
        }
        if (abilityDataRef[currentAbilityActive].abilityCount > 0)
        {
            int val = abilityDataRef[currentAbilityActive].abilityCount + num;
            SetAbilityCount(currentAbilityActive, val);
        }
        ResetActiveAbility();
    }
    private void ResetActiveAbility()
    {
        abilityDataRef[currentAbilityActive].abilityButton.interactable = true;
        currentAbilityActive = -1;
        AbilityStatus();
    }

    public Sprite AbilitySprite(int index)
    {
        return abilityDataRef[index].abilitySprite;
    }
    public string AbilityName(int index)
    {
        return abilityDataRef[index].abilityName;
    }
    private void OnDestroy()
    {
        PlayerPrefs.SetInt(ShapeData.SelectAbilityPref, abilityDataRef[0].abilityCount);
        PlayerPrefs.SetInt(ShapeData.RocketAbilityPref, abilityDataRef[1].abilityCount);
        PlayerPrefs.SetInt(ShapeData.WandAbilityPref, abilityDataRef[2].abilityCount);
        PlayerPrefs.SetInt(ShapeData.HammerAbilityPref, abilityDataRef[3].abilityCount);
    }
}
