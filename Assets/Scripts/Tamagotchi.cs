using UnityEngine;
using UnityEngine.UI;
public class Tamagotchi : MonoBehaviour
{
    public BesoinsTamagotchi besoins;
    public Text message;
    private float tempsMessage;
    void Update()
    {
        tempsMessage -= Time.deltaTime;
        if (tempsMessage <= 0 || !besoins.estActif) message.text = "";
    }
    public void Nourrir()
    {
        if (!besoins.estActif) return;
        float avant = besoins.faim;
        besoins.faim = Mathf.Min(100, besoins.faim + 30);
        Afficher(besoins.faim - avant, "Faim");
    }
    public void Dormir()
    {
        if (!besoins.estActif) return;
        float avant = besoins.energie;
        besoins.energie = Mathf.Min(100, besoins.energie + 40);
        Afficher(besoins.energie - avant, "Energie");
    }
    public void Jouer()
    {
        if (!besoins.estActif) return;
        float avant = besoins.humeur;
        besoins.humeur = Mathf.Min(100, besoins.humeur + 30);
        Afficher(besoins.humeur - avant, "Humeur");
    }
    void Afficher(float gain, string nom)
    {
        message.text = "+" + Mathf.RoundToInt(gain) + " " + nom;
        tempsMessage = 1.5f;
    }
}
