using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALGORITMO_DIJKSTRA_CASO
{
	internal class AlgoritmoDijkstra
	{ 
		private int cantidadVertices;
		private List<int>[] listaDeAdyacencia;
		private int[,] pesos;

		public AlgoritmoDijkstra(int cantidadVertices)
		{
			this.cantidadVertices = cantidadVertices;
			listaDeAdyacencia = new List<int>[cantidadVertices];
			pesos = new int[cantidadVertices, cantidadVertices];

			for (int i = 0; i < cantidadVertices; i++)
				listaDeAdyacencia[i] = new List<int>();
		}

		public void AgregarAristaa(int origen, int destino, int peso)
		{
			listaDeAdyacencia[origen].Add(destino);
			pesos[origen, destino] = peso;
		}

		public void Dijkstra(int origen)
		{
			int[] dist = new int[cantidadVertices];
			bool[] visitado = new bool[cantidadVertices];
			int[] padre = new int[cantidadVertices];

			for (int i = 0; i < cantidadVertices; i++)
			{
				dist[i] = int.MaxValue;
				visitado[i] = false;
			}

			dist[origen] = 0;
			padre[origen] = -1;

			for (int count = 0; count < cantidadVertices - 1; count++)
			{
				int u = MinimaDistancia(dist, visitado);
				visitado[u] = true;

				for (int v = 0; v < cantidadVertices; v++)
				{
					if (!visitado[v] && pesos[u, v ] != 0 && dist[u] + pesos[u, v] < dist[v])
					{
						dist[v] = dist[u] + pesos[u, v];
						padre[v] = u;
					}
				}
			}
			ImprimirSolucion(dist, padre);
		}

		private int MinimaDistancia(int[] dist, bool[] visitado)
		{
			int min = int.MaxValue, index = -1;

			for (int i = 0; i < cantidadVertices; i++)
			{
				if (!visitado[i] && dist[i] <= min)
				{
					min = dist[i];
					index = i;
				}
			}

			return index;
		}

		private void ImprimirSolucion(int[] dist, int[] padre)
		{
			Console.WriteLine("Vértice\tDistancia\tCamino");

			for (int i = 0; i < cantidadVertices; i++)
			{
				Console.Write($"{i}\t{dist[i]}\t\t");
				ImprimirCamino(padre, i);
				Console.WriteLine();
			}
		}
		private void ImprimirCamino(int[] padre, int v)
		{
			if (v == -1) return;
			ImprimirCamino(padre, padre[v]);
			Console.Write($" -> {v}");
		}

	}
}
