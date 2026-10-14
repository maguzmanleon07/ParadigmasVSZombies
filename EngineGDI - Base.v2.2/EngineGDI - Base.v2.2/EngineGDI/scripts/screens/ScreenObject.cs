using EngineGDI;
using System;
using System.Windows.Forms;
namespace EngineGDI
{
	public abstract class ScreenObject
	{
		public ScreenObject()
		{
		}
		public abstract void Update();
		public abstract void Render();
	}
}
