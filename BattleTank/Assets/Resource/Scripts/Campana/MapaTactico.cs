using System.Collections.Generic;
using UnityEngine;

/// <summary>Las filas se editan en el Inspector, de arriba abajo. # bloquea movimiento y disparos.</summary>
public sealed class MapaTactico
{
    readonly string[] filas;
    readonly Queue<Vector2Int> pendientes = new Queue<Vector2Int>();
    readonly Vector2Int[,] primero;
    readonly bool[,] visitado;
    static readonly Vector2Int[] Pasos = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
    public int Ancho => filas[0].Length;
    public int Alto => filas.Length;
    public MapaTactico(string[] plano)
    {
        filas = plano;
        visitado = new bool[Ancho,Alto];
        primero = new Vector2Int[Ancho,Alto];
    }
    public char Celda(int x, int y) => filas[Alto-1-y][x];
    public float FactorMovimiento(Vector2 p) => Celda(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.y))=='~' ? .58f : 1f;
    bool Libre(int x, int y) => x>=0 && y>=0 && x<Ancho && y<Alto && Celda(x,y)!='#';
    bool Transitable(int x,int y) => Libre(x,y) && Celda(x,y)!='B';
    public bool Cabe(Vector2 p)
    {
        const float radio = .32f;
        int x0=Mathf.RoundToInt(p.x-radio), x1=Mathf.RoundToInt(p.x+radio);
        int y0=Mathf.RoundToInt(p.y-radio), y1=Mathf.RoundToInt(p.y+radio);
        return Transitable(x0,y0) && Transitable(x1,y0) && Transitable(x0,y1) && Transitable(x1,y1);
    }
    // Búsqueda en anchura: devuelve solo el próximo paso; reutiliza la memoria entre consultas.
    public Vector2Int Proximo(Vector2Int inicio, Vector2Int destino)
    {
        if (inicio==destino) return inicio;
        pendientes.Clear();
        System.Array.Clear(visitado,0,visitado.Length);
        pendientes.Enqueue(inicio);
        visitado[inicio.x,inicio.y]=true;
        while (pendientes.Count>0)
        {
            var actual=pendientes.Dequeue();
            foreach(var paso in Pasos)
            {
                var vecino=actual+paso;
                if (!Libre(vecino.x,vecino.y) || visitado[vecino.x,vecino.y]) continue;
                if(vecino!=destino && Celda(vecino.x,vecino.y)=='B') continue;
                primero[vecino.x,vecino.y]=actual==inicio ? vecino : primero[actual.x,actual.y];
                if (vecino==destino) return primero[vecino.x,vecino.y];
                visitado[vecino.x,vecino.y]=true;
                pendientes.Enqueue(vecino);
            }
        }
        return inicio;
    }
}
