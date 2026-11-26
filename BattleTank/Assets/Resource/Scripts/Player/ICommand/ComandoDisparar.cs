using UnityEngine;
using System;

public class ComandoDisparar : ICommand
{
    private readonly Action disparar;

    public ComandoDisparar(Action disparar)
    {
        this.disparar = disparar;
    }

    public void Execute()
    {
        disparar();
    }
}
