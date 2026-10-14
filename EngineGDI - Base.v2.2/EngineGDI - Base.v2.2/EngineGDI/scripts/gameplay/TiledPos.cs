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
            float columnWidth = GameManager.board.Transform.Size.x / columnMax;
            float rowHeight = GameManager.board.Transform.Size.y / rowMax;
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