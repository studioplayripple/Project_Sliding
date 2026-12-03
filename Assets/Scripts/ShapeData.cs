using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


[Serializable]
public class Targetdata
{
    public ShapeCode goalShapeCode;
    public int totalCount;
}
[Serializable]
public class Leveldata
{
    public Targetdata[] TargetData;
    public int maxShapeCount;
    public int maxCoinSpawn;
    public int maxPoints = 30;
    public int obstacleIndex;
    public int ObstacleLevel;
}



[Serializable]
public enum ShapeCode
{
    None,
    Any,
    Circle,
    Square,
    Polygon,
    Shurican,
    Diamopnd,
    Triangle,
    Trapiz
}

[Serializable]
public class Shape
{
    public ShapeCode shapeCode = ShapeCode.None;
    public Gradient colorGradient;
    public ShapeMovement shapePrefab;
}

public class ShapeData : MonoBehaviour
{

    public static ShapeData Instance;
    public Shape[] allShapes;
    public Leveldata[] allLevelData;

    public static readonly string FirstPlayPref = "FirstPlayPref";
    public static readonly string TutorialCodePref = "TutorialCodePref";
    public static readonly string LevelNumberPref = "LevelNumberPref";
    public static readonly string CoinCountPref = "CoinCountPref";
    public static readonly string CameraSizePref = "CameraSizePref1";

    public static readonly string SelectAbilityPref = "SelectAbilityPref";
    public static readonly string RocketAbilityPref = "RocketAbilityPref";
    public static readonly string WandAbilityPref = "WandAbilityPref";
    public static readonly string HammerAbilityPref = "HammerAbilityPref";




    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }


    public List<ShapeCode> AnyShapeCodes(int totalCount)
    {
        int count = allShapes.Length;

        if (count == 0 || totalCount <= 0)
            return new List<ShapeCode>();

        List<ShapeCode> shapeCodes = new List<ShapeCode>();
        int[] shapeCount = new int[count];

        int max = Mathf.CeilToInt((float)totalCount / count);

        for (int i = 0; i < totalCount; i++)
        {
            int random;

            // Find a shape that has not reached its maximum
            do
            {
                random = UnityEngine.Random.Range(0, count);
            }
            while (shapeCount[random] >= max);

            ShapeCode shapeCode = allShapes[random].shapeCode;

            shapeCount[random]++;
            shapeCodes.Add(shapeCode);
        }

        return shapeCodes;
    }
}
