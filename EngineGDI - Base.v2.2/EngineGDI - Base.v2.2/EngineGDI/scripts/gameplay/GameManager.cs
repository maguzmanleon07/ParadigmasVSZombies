using EngineGDI;
using System;

namespace EngineGDI
{
	public class GameManager
	{
		private static readonly GameManager instance = new GameManager();
		public static Cursor cursor;

		public static GameManager Instance
		{
			get
			{
				return instance;
			}
		}

		private GameManager()
		{
			cursor = new Cursor();
		}

		//Un cursor nuevo, de vuelta en la casilla inicial
		public static void Reset()
		{
			cursor = new Cursor();
		}
	}
}