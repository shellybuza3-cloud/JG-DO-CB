using UnityEngine;

public class Controlador : MonoBehaviour
{
    public AudioSource som;
    public AudioClip somperdeu;
    public AudioSource musica;
    bool perdeu = false;

    public void reiniciar()
    {
        if (perdeu) return;
        perdeu = true;
        PlayerPrefs.DeleteAll();
        musica.Stop();
        som.PlayOneShot(somperdeu);
        Invoke("recarregar", 2);
    }

    void recarregar()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("JG ACTUALIZADO");
    }

    public void proximoNivel(int vidas, int moedas)
    {
        PlayerPrefs.SetInt("vidas", vidas);
        PlayerPrefs.SetInt("moedas", moedas);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Nivel 2");
    }
}