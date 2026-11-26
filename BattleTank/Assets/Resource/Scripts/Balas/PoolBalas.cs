using UnityEngine;

public class PoolBalas : MonoBehaviour
{
    [SerializeField] private Bala prefabBala;
    [SerializeField, Min(1)] private int cantidad = 8;

    private Bala[] balas;

    private void Awake()
    {
        balas = new Bala[cantidad];

        for (int i = 0; i < balas.Length; i++)
        {
            balas[i] = Instantiate(prefabBala, transform);
            balas[i].gameObject.SetActive(false);
        }
    }

    public void DispararDesde(Transform puntoDisparo, LayerMask capasDeImpacto)
    {
        DispararDesde(puntoDisparo.position, puntoDisparo.rotation, capasDeImpacto);
    }

    public void DispararDesde(Vector3 posicion, Quaternion rotacion, LayerMask capasDeImpacto, int dano=1)
    {
        foreach (Bala bala in balas)
        {
            if (bala.gameObject.activeSelf) continue;

            bala.Lanzar(posicion, rotacion, capasDeImpacto, dano);
            return;
        }
    }
}
