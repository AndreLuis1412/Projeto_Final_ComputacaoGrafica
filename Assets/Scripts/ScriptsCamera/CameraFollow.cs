using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    public Transform alvo; 

    [Header("Configurações")]
    [Range(0.01f, 1f)]
    public float suavidade = 0.125f; 
    public Vector3 offset; 

    void LateUpdate() 
    {
        if (alvo == null) return;

        Vector3 posicaoDesejada = alvo.position + offset;

        posicaoDesejada.z = transform.position.z;

        Vector3 posicaoSuave = Vector3.Lerp(transform.position, posicaoDesejada, suavidade);

        transform.position = posicaoSuave;
    }
}