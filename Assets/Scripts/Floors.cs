using System.Collections.Generic;
using UnityEngine;

public class Floors : MonoBehaviour
{
    [SerializeField] private Gates[] allCurrentGates;
    [SerializeField] private GameObject[] ObstacleObjects;
    [SerializeField] private GameObject[] maskObjects;


    public void DisableMasks()
    {
        foreach (var obj in maskObjects)
        {
            obj.SetActive(false);
        }
    }

    public List<GateType> ActivegateTypes()
    {
        List<GateType> currentGateTypes = new List<GateType>();
        foreach (Gates gate in allCurrentGates)
        {
            GateType type = gate.thisGateType;
            currentGateTypes.Add(type);
        }
        return currentGateTypes;
    }

    public void DisableGateObject(int index, bool status)
    {
        if(index >= 0 && index < allCurrentGates.Length)
        {
            allCurrentGates[index].gameObject.SetActive(status);
        }
    }

    public int DisableRocketObstacle(Spawner sp)
    {
        int index = -1;
        int rand = Random.Range(0, 2);
        List<int> obsIndexes = new List<int>();
        if (rand == 0 && CheckForGateObsActive(true))
        {
            for (int i = 0; i < allCurrentGates.Length; i++)
            {
                var item = allCurrentGates[i];
                if (item.gameObject.activeInHierarchy)
                {
                    obsIndexes.Add(i);
                }
            }
            int num = Random.Range(0, obsIndexes.Count);
            index = obsIndexes[num];
            sp.KeyCollected(index);
        }
        else
        {
            if(CheckForGateObsActive(false))
            {
                for (int i = 0; i < ObstacleObjects.Length; i++)
                {
                    var item = ObstacleObjects[i];
                    if (item.activeInHierarchy)
                    {
                        obsIndexes.Add(i);
                    }
                }
                int num = Random.Range(0, obsIndexes.Count);
                index = obsIndexes[num];
                ObstacleObjects[index].SetActive(false);
            }
        }
        return index;
    }

    private bool CheckForGateObsActive(bool isgate)
    {
        if (isgate)
        {
            foreach (var item in allCurrentGates)
            {
                if (item.gameObject.activeInHierarchy)
                {
                    return true;
                }
            }
        }
        else
        {
            foreach (var item in ObstacleObjects)
            {
                if (item.activeInHierarchy)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void RestartLevel()
    {
        foreach (var item in ObstacleObjects)
        {
            if(!item.activeInHierarchy)
            {
                item.gameObject.SetActive(true);
            }
        }
    }
}
