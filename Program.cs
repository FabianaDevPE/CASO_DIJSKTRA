using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALGORITMO_DIJKSTRA_CASO
{
	internal class FibraOptica 
	{
		static readonly int INF = 9999;

		static void Main()
		{
			string[] distritos = { "Lima", "Callao", "Huacho", "Cañete", "Chosica" };

			int[,] costo = {
			{ 0,   5,   INF, 8,   3 },
			{ 5,   0,   7,   INF, INF },
			{ INF, 7,   0,   6,   INF },
			{ 8,   INF, 6,   0,   4 },
			{ 3,   INF, INF, 4,   0 }
		};

			int n = distritos.Length;
			int[,] dist = new int[n, n];

			
			for (int i = 0; i < n; i++)
				for (int j = 0; j < n; j++)
					dist[i, j] = costo[i, j];

			
			for (int k = 0; k < n; k++)
				for (int i = 0; i < n; i++)
					for (int j = 0; j < n; j++)
						if (dist[i, k] + dist[k, j] < dist[i, j])
							dist[i, j] = dist[i, k] + dist[k, j];

			
			Console.WriteLine("\nMatriz de costos mínimos:\n");
			Console.Write("       ");

			foreach (var d in distritos)
				Console.Write(d.PadRight(11));

			Console.WriteLine();

			for (int i = 0; i < n; i++)
			{
				Console.Write(distritos[i].PadRight(8));
				for (int j = 0; j < n; j++)
				{
					string val = dist[i, j] == INF ? "INF" : dist[i, j].ToString();
					Console.Write(val.PadRight(11));
				}
				Console.WriteLine();
			}
		}
	}
}
