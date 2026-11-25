using UnityEngine;

public class LadrilloDestructible : MonoBehaviour,IImpactable
{
    public void RecibirImpacto()
    {
        Romper();
    }

    public void Romper()
    {
        gameObject.SetActive(false);
    }
}
