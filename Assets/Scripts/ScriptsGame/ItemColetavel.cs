using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    public int valor = 1; 

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            // Chama o GameManager para somar os pontos
            GameManager.instance.AdicionarPontos(valor);

            Destroy(gameObject);
        }
    }
}