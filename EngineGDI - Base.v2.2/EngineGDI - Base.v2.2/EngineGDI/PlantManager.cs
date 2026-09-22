using System.Collections.Generic;

namespace EngineGDI
{
    public class PlantManager
    {
        private static readonly PlantManager instance = new PlantManager();

        public static Plant[,] PlantMatrix = {
            {null,null,null,null,null,null,null,null,null},
            {null,null,null,null,null,null,null,null,null},
            {null,null,null,null,null,null,null,null,null},
            {null,null,null,null,null,null,null,null,null},
            {null,null,null,null,null,null,null,null,null}
        };

        public static PlantManager Instance
        {
            get
            {
                return instance;
            }
        }

        public static bool CheckTile(TiledPos tile)
        {
            if (PlantMatrix[tile.c, tile.r] == null) return true;
            else return false;
        }
        public static void AddPlant(Plant plant)
        {
            if (plant != null)
            {
                PlantMatrix[plant.TiledPos.c, plant.TiledPos.r] = plant;
            }
        }
        public static void UpdateAll()
        {
            foreach (Plant plant in PlantMatrix)
                if (plant != null)
                {
                    plant.Update();
                }
        }
        public static void RenderAll()
        {
            foreach (Plant plant in PlantMatrix)
                if(plant != null)
                {
                    plant.Render();
                }
        }
    }
}