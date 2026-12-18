using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Jogador : MonoBehaviour
{
    public Rigidbody variavel;
    public TMP_Text Vida;
    public TMP_Text Pontinhos;
    public float limiteQueda = -5;
    public AudioSource som;
    public AudioClip sombom;
    public AudioClip sommau;

    void Start()
    {
        if (PlayerPrefs.HasKey("vidas"))
        {
            Vida.text = PlayerPrefs.GetInt("vidas").ToString();
            Pontinhos.text = PlayerPrefs.GetInt("moedas").ToString();
        }
    }

    void Update()
    {
        variavel.AddForce(0, 0, 10);

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            variavel.AddForce(-20, 0, 0);
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            variavel.AddForce(20, 0, 0);
        }

        if (transform.position.y < limiteQueda)
        {
            FindAnyObjectByType<Controlador>().reiniciar();
        }
    }

    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag == "Mau")
        {
            Vida.text = (int.Parse(Vida.text) - 1).ToString();
            Debug.Log("bateu");
            som.PlayOneShot(sommau);
            Destroy(quem.gameObject);
            if (int.Parse(Vida.text) <= 0)
            {
                FindAnyObjectByType<Controlador>().reiniciar();
            }
        }
    }

    private void OnTriggerEnter(Collider quem)
    {
        if (quem.gameObject.tag == "Bom")
        {
            Pontinhos.text = (int.Parse(Pontinhos.text) + 10).ToString();
            Debug.Log("passou");
            som.PlayOneShot(sombom);
            Destroy(quem.gameObject);
        }
        if (quem.gameObject.tag == "Portal")
        {
            FindAnyObjectByType<Controlador>().proximoNivel(int.Parse(Vida.text), int.Parse(Pontinhos.text));
        }
    }
}