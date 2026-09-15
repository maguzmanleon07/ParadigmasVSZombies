using System;





namespace EngineGDI
{
    public class TiledPos
    {
        public int r;
        public int c;
        private int rowMax;
        private int columnMax;
        public TiledPos(int row, int column)
        {
            this.r = row;
            this.c = column;
        }
        public Transform TiledTransform(Transform baseTransform)
        {
            baseTransform.Position =
                new Vector2 (this.r, this.c);
            return baseTransform;
        }
        public bool MoveTile(int rowDelta, int columnDelta)
        {
            int newRow = this.r + rowDelta;
            int newColumn = this.c + columnDelta;

            if (newRow <= rowMax && newColumn <= columnMax &&
                newRow >= 0 && newColumn >= 0)
            {
                return true;
            }
            else return false;
        }
    }
}