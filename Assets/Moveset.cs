using UnityEngine;
using System;

public class Moveset : MonoBehaviour
{
    [SerializeField]Transform ponteiro_seg;
    [SerializeField]Transform ponteiro_min;
    [SerializeField]Transform ponteiro_hora;
    Vector3 rotacao_ponteiro;
    
    void Start()
    {

    }

    void Update()
    {   
        rotacao_ponteiro = ponteiro_seg.localEulerAngles;
        rotacao_ponteiro.y = System.DateTime.Now.Second * -6; 
        ponteiro_seg.localEulerAngles = rotacao_ponteiro;

        float dec_min = System.DateTime.Now.Second/60f;
        float dec_hour = System.DateTime.Now.Minute/60f;

        rotacao_ponteiro = ponteiro_min.localEulerAngles;
        rotacao_ponteiro.y = (System.DateTime.Now.Minute+dec_min) * -6; 
        ponteiro_min.localEulerAngles = rotacao_ponteiro;

        rotacao_ponteiro = ponteiro_hora.localEulerAngles;
        rotacao_ponteiro.y = (System.DateTime.Now.Hour+dec_hour) * -30f;
        ponteiro_hora.localEulerAngles = rotacao_ponteiro;


    }
}
