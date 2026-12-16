using UnityEngine;
using UnityEngine.UI;
public class TamagotchiUI : MonoBehaviour
{
    public BesoinsTamagotchi besoins;
    public Image barreFaim, barreEnergie, barreHumeur;
    public Text texteFaim, texteEnergie, texteHumeur;
    void Update()
    {
        Actualiser(barreFaim, texteFaim, besoins.faim);
        Actualiser(barreEnergie, texteEnergie, besoins.energie);
        Actualiser(barreHumeur, texteHumeur, besoins.humeur);
    }
    void Actualiser(Image barre, Text texte, float valeur)
    {
        RectTransform fond = (RectTransform)barre.transform.parent;
        barre.rectTransform.sizeDelta = new Vector2(fond.rect.width * valeur / 100f, 13);
        texte.text = Mathf.CeilToInt(valeur) + "%";
    }
}
