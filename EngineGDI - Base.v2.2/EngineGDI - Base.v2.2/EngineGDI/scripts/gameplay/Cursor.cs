using EngineGDI;
using System;
using System.Windows.Forms;

namespace EngineGDI
{
    public class Cursor
    {
        private string name;

        private float MovementCooldown = 0.125f;
        private float movementTimer;
        public TiledPos TiledPos { get; set; }
        public Transform Transform { get; set; }
        public Vector2 Velocity;
        private float speed;
        private PlantObject newPlant;
        private PlantType selectedPlant = PlantType.Normal;
        private Transform previewTransform;
        private TextureHandler previewTextureHandler;
        private float previewSize = 35f;
        public float Speed
        {
            get
            {
                return speed;
            }
            set
            {
                speed = value;
            }
        }
        public TextureHandler textureHandler { get; set; }

        private bool is_active = true;

        public Cursor()
        {
            Transform = new Transform();
            Velocity = new Vector2(0, 0);
            Transform.Position = Program.CURSOR_START_POS;
            TiledPos = new TiledPos(0, 0);
            movementTimer = MovementCooldown;
            Transform.Position = TiledPos.TiledTransform();
            Transform.Size = Program.CURSOR_SIZE;
            speed = 300;
            textureHandler = new TextureHandler(this.Transform, Program.CURSOR_IMG);
            previewTransform = new Transform();

            previewTransform.Size = new Vector2(
                previewSize,
                previewSize
            );

            previewTransform.Position = Transform.Position;

            previewTextureHandler = new TextureHandler(
                previewTransform,
                Program.PLANT_IMG
            );

            UpdatePreview();
        }
        public void Update()
        {
            if (!is_active)
                return;
            if (InputManager.changePlant)
            {
                if (selectedPlant == PlantType.Normal)
                {
                    selectedPlant = PlantType.Heavy;

                    previewTextureHandler.UpdateTexture(
                        Program.PLANT2_IMG,
                        previewTransform
                    );
                }
                else
                {
                    selectedPlant = PlantType.Normal;

                    previewTextureHandler.UpdateTexture(
                        Program.PLANT_IMG,
                        previewTransform
                    );
                }
            }
            movementTimer -= Program.deltaTime;
            if (movementTimer < 0) movementTimer = 0;

            if (movementTimer == 0)
            {
                Transform.Position.x += Velocity.x * Program.deltaTime;
                Transform.Position.y += Velocity.y * Program.deltaTime;
                if (Engine.IsKeyDown(Keys.A) || Engine.IsKeyDown(Keys.Left))
                {
                    if (TiledPos.MoveTile(-1, 0))
                    {
                        Transform.Position = TiledPos.TiledTransform();
                        movementTimer = MovementCooldown;
                    }


                }
                if (Engine.IsKeyDown(Keys.D) || Engine.IsKeyDown(Keys.Right))
                {
                    if (TiledPos.MoveTile(1, 0))
                    {
                        Transform.Position = TiledPos.TiledTransform();
                        movementTimer = MovementCooldown;
                    }

                }
                if (Engine.IsKeyDown(Keys.W) || Engine.IsKeyDown(Keys.Up))
                {
                    if (TiledPos.MoveTile(0, -1))
                    {
                        Transform.Position = TiledPos.TiledTransform();
                        movementTimer = MovementCooldown;
                    }

                }
                if (Engine.IsKeyDown(Keys.S) || Engine.IsKeyDown(Keys.Down))
                {
                    if (TiledPos.MoveTile(0, 1))
                    {
                        Transform.Position = TiledPos.TiledTransform();
                        movementTimer = MovementCooldown;
                    }

                }
            }

            // InputManager.enter es una pulsacion por accion: asi el Espacio que
            // elige "Jugar" en un menu no planta tambien en la casilla inicial
            if (InputManager.enter)
            {
                if (PlantManager.CheckTile(TiledPos))
                {
                    newPlant = new PlantObject(
                     TiledPos.c,
                     TiledPos.r,
                     selectedPlant
                     );
                    PlantManager.AddPlant(newPlant);
                }
            }

            textureHandler.UpdateDimensions(Transform);
            UpdatePreview();
        }
        public void Render()
        {
            if (!is_active)
                return;

            textureHandler.Draw();
            previewTextureHandler.Draw();
        }

        private void UpdatePreview()
        {
            previewTransform.Position = new Vector2(
                Transform.Position.x + Transform.Size.x / 2
                - previewSize / 2,

                Transform.Position.y + Transform.Size.y / 2
                - previewSize / 2
            );

            previewTextureHandler.UpdateDimensions(previewTransform);
        }
    }

}
