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


        //Pregunta si esta libre
        public static bool CheckTile(TiledPos tile)
        {
            if (PlantMatrix[tile.r, tile.c] == null) return true;
            else return false;
        }

        //Añade sino hay una planta plantada
        public static void AddPlant(Plant plant)
        {
            if (plant != null)
            {
                PlantMatrix[plant.TiledPos.r, plant.TiledPos.c] = plant;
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