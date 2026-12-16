using UnityEngine;
using UnityEngine.UI;
public class GestionImageTamagotchi : MonoBehaviour
{
    public BesoinsTamagotchi besoins;
    public Image imageAnimal;
    public Sprite joie, triste, fatigue;
    void Update()
    {
        if (besoins.energie <= 30) imageAnimal.sprite = fatigue;
        else if (besoins.faim <= 30 || besoins.humeur <= 30) imageAnimal.sprite = triste;
        else imageAnimal.sprite = joie;
    }
}
