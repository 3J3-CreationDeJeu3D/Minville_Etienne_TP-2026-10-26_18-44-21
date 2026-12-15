using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class debuterJeu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DemarrerJeu()
    {
        SceneManager.LoadScene("JeuPrincipal");
    }
    public void RecommencerJeu()
    {
        SceneManager.LoadScene("ecranTitre");
    }
}
