using EngineGDI;
using System;

namespace EngineGDI
{
	public class GameManager
	{
		private static readonly GameManager instance = new GameManager();

		public static Board board;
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
			board = new Board(Program.SCREEN_WIDTH, Program.SCREEN_HEIGHT, Program.BG1_IMG);
			cursor = new Cursor();
		}
	}
}