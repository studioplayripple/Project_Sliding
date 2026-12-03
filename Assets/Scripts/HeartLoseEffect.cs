using UnityEngine;

public class HeartLoseEffect : MonoBehaviour
{
    public static HeartLoseEffect Instance;
    public Transform heartTrans;




    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        DisableEffect();
    }

    public void ActiveHeartLoseeffect(Vector2 pos)
    {
        heartTrans.position = pos;
        heartTrans.gameObject.SetActive(true);
        Invoke(nameof(DisableEffect), 1f);
    }

    private void DisableEffect()
    {
        heartTrans.gameObject.SetActive(false);
    }
}
