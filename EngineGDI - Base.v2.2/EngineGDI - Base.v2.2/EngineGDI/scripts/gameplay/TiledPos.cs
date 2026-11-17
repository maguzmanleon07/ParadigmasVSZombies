using System;

namespace EngineGDI
{
    public class TiledPos
    {
        public int r;
        public int c;
        private int rowMax = 5;
        private int columnMax = 9;
        public TiledPos(int column, int row)
        {
            this.r = row;
            this.c = column;
        }
        public Vector2 TiledTransform()
        {
            // (float): sin esto, 1024 / 9 se divide como enteros y da 113 en vez de 113,78,
            // y la grilla queda 7 px mas angosta que la ventana
            float columnWidth = (float)Program.SCREEN_WIDTH / columnMax;
            float rowHeight = (float)Program.SCREEN_HEIGHT / rowMax;
            Vector2 newPosition = new Vector2 (
                columnWidth / 2 + this.c * columnWidth, 
                rowHeight / 2 + this.r * rowHeight);
            return newPosition;
        }
        public bool MoveTile(int columnDelta, int rowDelta)
        {
            int newRow = this.r + rowDelta;
            int newColumn = this.c + columnDelta;

            if (newRow <= rowMax - 1 && newColumn <= columnMax - 1 &&
                newRow >= 0 && newColumn >= 0)
            {
                r = newRow; 
                c = newColumn;
                return true;
            }
            else return false;
        }
    }
}