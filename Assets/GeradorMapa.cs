using UnityEngine;
using System.Collections.Generic;

public class GeradorMapa : MonoBehaviour
{
    public GameObject paredePrefab;
    public GameObject chaoPrefab;
    public Transform jogador; // Referência nova para puxar o astronauta

    public int largura = 80;
    public int altura = 40;
    public int numeroSalas = 15;
    public int limiteDePaciencia = 1000;

    private int[,] mapa;
    private List<RectInt> salas = new List<RectInt>();

    void Start()
    {
        mapa = new int[largura, altura];
        inicializarMapa();

        gerarDungeon(numeroSalas, limiteDePaciencia);

        MaterializarMapaNaTela();

        // Lógica que teleporta o jogador e a câmera para o miolo da primeira sala
        if (salas.Count > 0 && jogador != null)
        {
            RectInt primeiraSala = salas[0];
            float centroX = primeiraSala.x + (primeiraSala.width / 2f);
            float centroY = primeiraSala.y + (primeiraSala.height / 2f);

            jogador.position = new Vector3(centroX, centroY, 0);
        }
    }

    public void inicializarMapa()
    {
        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                mapa[x, y] = 1;
            }
        }
    }

    public RectInt salaAleatoria()
    {
        int minTamanho = 10;
        int maxTamanhoLargura = largura / 5;
        int maxTamanhoAltura = altura / 5;

        if (maxTamanhoLargura < minTamanho) maxTamanhoLargura = minTamanho;
        if (maxTamanhoAltura < minTamanho) maxTamanhoAltura = minTamanho;

        int width = Random.Range(minTamanho, maxTamanhoLargura + 1);
        int height = Random.Range(minTamanho, maxTamanhoAltura + 1);

        int x = Random.Range(1, largura - width);
        int y = Random.Range(1, altura - height);

        return new RectInt(x, y, width, height);
    }

    public void CriarSala(RectInt sala)
    {
        for (int x = sala.x; x < sala.x + sala.width; x++)
        {
            for (int y = sala.y; y < sala.y + sala.height; y++)
            {
                if (x >= 0 && x < largura && y >= 0 && y < altura)
                {
                    mapa[x, y] = 0;
                }
            }
        }
    }

    public void criarCorredor()
    {
        for (int i = 1; i < salas.Count; i++)
        {
            RectInt salaAnterior = salas[i - 1];
            RectInt salaAtual = salas[i];

            int xInicial = salaAnterior.x + salaAnterior.width / 2;
            int yInicial = salaAnterior.y + salaAnterior.height / 2;
            int xFinal = salaAtual.x + salaAtual.width / 2;
            int yFinal = salaAtual.y + salaAtual.height / 2;

            corredorH(xInicial, xFinal, yInicial);
            corredorV(yInicial, yFinal, xFinal);
        }
    }

    public void corredorH(int x1, int x2, int yInicial)
    {
        for (int x = Mathf.Min(x1, x2); x <= Mathf.Max(x1, x2); x++)
        {
            mapa[x, yInicial] = 0;

            if (yInicial + 1 < altura)
            {
                mapa[x, yInicial + 1] = 0;
            }
        }
    }

    public void corredorV(int y1, int y2, int xFinal)
    {
        for (int y = Mathf.Min(y1, y2); y <= Mathf.Max(y1, y2); y++)
        {
            mapa[xFinal, y] = 0;

            if (xFinal + 1 < largura)
            {
                mapa[xFinal + 1, y] = 0;
            }
        }
    }

    public void gerarDungeon(int numeroSalas, int limiteDePaciencia)
    {
        int tentativasTotais = 0;

        while (salas.Count < numeroSalas && tentativasTotais < limiteDePaciencia)
        {
            tentativasTotais++;
            RectInt candidata = salaAleatoria();

            bool colidiu = false;

            foreach (RectInt salaExistente in salas)
            {
                RectInt zonaSegura = new RectInt(
                        salaExistente.x - 2,
                        salaExistente.y - 2,
                        salaExistente.width + 3,
                        salaExistente.height + 3);

                if (candidata.Overlaps(zonaSegura))
                {
                    colidiu = true;
                    break;
                }
            }

            if (!colidiu)
            {
                salas.Add(candidata);
            }
        }

        foreach (RectInt salaParaConstruir in salas)
        {
            CriarSala(salaParaConstruir);
        }

        criarCorredor();
    }

    void MaterializarMapaNaTela()
    {
        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                Vector2 posicao = new Vector2(x, y);

                if (mapa[x, y] == 1)
                {
                    Instantiate(paredePrefab, posicao, Quaternion.identity, transform);
                }
                else
                {
                    Instantiate(chaoPrefab, posicao, Quaternion.identity, transform);
                }
            }
        }
    }
}