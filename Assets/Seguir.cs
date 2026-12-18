
using UnityEngine;

public class Seguir : MonoBehaviour
{
    public Transform alvo;
    private Vector3 distancia;

    void Start()
    {
        distancia = transform.position - alvo.position;
    }

    void LateUpdate()
    {
        transform.position = alvo.position + distancia;
    }
}
