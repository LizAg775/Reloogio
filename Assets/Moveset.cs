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

       rotacao_ponteiro = ponteiro_min.localEulerAngles;
       rotacao_ponteiro.y = System.DateTime.Now.Minute * -6; 
       ponteiro_min.localEulerAngles = rotacao_ponteiro;

        rotacao_ponteiro = ponteiro_hora.localEulerAngles;
        rotacao_ponteiro.y = System.DateTime.Now.Hour * -12;
        ponteiro_hora.localEulerAngles = rotacao_ponteiro;
    }
}
