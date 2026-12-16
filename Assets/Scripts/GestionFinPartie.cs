using UnityEngine;
public class GestionFinPartie : MonoBehaviour
{
    public BesoinsTamagotchi besoins;
    public GameObject ecranGameOver;
    void Start() { ecranGameOver.SetActive(false); }
    void Update() { if (besoins.EstMort()) { besoins.estActif = false; ecranGameOver.SetActive(true); } }
    public void Rejouer() { besoins.Reinitialiser(); ecranGameOver.SetActive(false); }
}
