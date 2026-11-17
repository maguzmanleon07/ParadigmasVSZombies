using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EngineGDI
{
    public class ShootCommand : ICommand
    {
        private PlantObject plant;

        public ShootCommand(PlantObject plant)
        {
            this.plant = plant;
        }

        public void Execute()
        {
            ProjectileManager.Fire(
                plant.Transform.Position,
                plant.ShotDamage
            );
        }
    }
}