using UnityEngine;
public class BesoinsTamagotchi : MonoBehaviour
{
    public float faim = 100, energie = 100, humeur = 100;
    public float vitesseFaim = 4, vitesseEnergie = 3, vitesseHumeur = 3;
    public bool estActif = true;
    void Update()
    {
        if (!estActif) return;
        faim = Mathf.Max(0, faim - vitesseFaim * Time.deltaTime);
        energie = Mathf.Max(0, energie - vitesseEnergie * Time.deltaTime);
        humeur = Mathf.Max(0, humeur - vitesseHumeur * Time.deltaTime);
    }
    public bool EstMort() { return faim <= 0 || energie <= 0 || humeur <= 0; }
    public void Reinitialiser() { faim = 100; energie = 100; humeur = 100; estActif = true; }
}
