using UnityEngine;
using System.Collections.Generic;

public class choixMusique : MonoBehaviour
{
    public AudioSource sourceAudio;
    public List<AudioClip> listeMusiques;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChoisirMusiqueJeu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChoisirMusiqueJeu()
    {
        if(listeMusiques.Count > 0)
        {
            int indexAleatoire = Random.Range(0, listeMusiques.Count);
            AudioClip musiqueChoisie = listeMusiques[indexAleatoire];

            sourceAudio.clip = musiqueChoisie;
            sourceAudio.loop = true;
            sourceAudio.Play();
        }
    }
}
