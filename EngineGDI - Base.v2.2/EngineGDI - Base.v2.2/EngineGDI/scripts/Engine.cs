using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Media;
using System.Windows.Forms;


namespace EngineGDI
{
    public static class Engine
    {

        // Motor 2D básico propio con GDI+, con:
        // Soporte de imágenes(texturas)
        // Sonido con SoundPlayer
        // Captura de teclado continua(IsKeyDown)
        // Captura de teclado puntual(IsKeyPressed)
        // Estructura lista para escalar(game loop separado, render con doble buffer, etc.)

        // struct: agregar un dibujo a la cola no crea basura para el recolector
        private struct DrawCommand
        {
            public Image Img;              // la imagen ya resuelta (original o pre-escalada)
            public float X, Y, Width, Height;
            public float Angle, OffsetX, OffsetY;
        }

        // Cache de texturas: cada archivo se lee del disco UNA sola vez
        private static Dictionary<string, Bitmap> textures = new Dictionary<string, Bitmap>();
        // Cache de texturas ya escaladas al tamano en que se dibujan (ruta, ancho, alto).
        // Dibujar una imagen a su tamano real es mucho mas rapido que escalarla en cada frame.
        private static Dictionary<(string, int, int), Bitmap> scaledTextures = new Dictionary<(string, int, int), Bitmap>();
        // Tope para que un objeto que cambie de tamano todo el tiempo no llene la memoria
        private const int MAX_SCALED_TEXTURES = 512;
        private static Dictionary<string, SoundPlayer> sounds = new Dictionary<string, SoundPlayer>();
        private static List<DrawCommand> drawQueue = new List<DrawCommand>();

        // Un pedido de texto (para la UI: contadores, mensajes). Se dibuja encima de las imagenes.
        private struct TextCommand
        {
            public string Text;
            public float X, Y;
            public Font Font;
            public Color Color;
            public bool Centered;          // true: X es el centro del texto; false: X es su borde izquierdo
            public Color? Background;      // si tiene valor, se dibuja un recuadro detras del texto
        }
        private static List<TextCommand> textQueue = new List<TextCommand>();
        // Una fuente por tamano: crear una Font en cada frame es lento y gasta memoria de Windows
        private static Dictionary<float, Font> uiFonts = new Dictionary<float, Font>();

        private static GameForm window;

        public static bool IsWindowOpen { get; private set; } = false;
        public static Form Window => window;

        private static HashSet<Keys> pressedKeys = new HashSet<Keys>();
        private static HashSet<Keys> handledKeys = new HashSet<Keys>();
        private static bool rightClickPressed = false;

        private static List<string> debugMessages = new List<string>();
        private static Font debugFont = new Font("Consolas", 10);
        private static Brush debugBrush = Brushes.White;


        public static void Initialize(string title = "Game", int width = 800, int height = 600, bool fullscreen = false)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            window = new GameForm
            {
                Text = title,
                ClientSize = new Size(width, height),
                StartPosition = FormStartPosition.CenterScreen
            };

            if (fullscreen)
                window.WindowState = FormWindowState.Maximized;

            window.FormClosed += (s, e) => IsWindowOpen = false;

            window.KeyDown += (s, e) =>
            {
                if (!pressedKeys.Contains(e.KeyCode))
                {
                    pressedKeys.Add(e.KeyCode);
                    handledKeys.Remove(e.KeyCode);
                }
            };

            window.KeyUp += (s, e) =>
            {
                pressedKeys.Remove(e.KeyCode);
                handledKeys.Remove(e.KeyCode);
            };

            window.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    rightClickPressed = true;
                }
            };

            window.Show();
            window.Focus();
            window.KeyPreview = true;
            IsWindowOpen = true;
        }

        public static void UpdateWindow()
        {
            if (window != null && window.Created)
                Application.DoEvents();
        }


        public static void PlaySound(string path)
        {
            if (!sounds.ContainsKey(path))
                sounds[path] = new SoundPlayer(path);

            sounds[path].Play();
        }

        public static void Draw(string path, float x, float y, float scaleX = 1f, float scaleY = 1f, float angle = 0f, float offsetX = 0f, float offsetY = 0f)
        {
            Bitmap texture = GetTexture(path);
            float width = texture.Width * scaleX;
            float height = texture.Height * scaleY;

            drawQueue.Add(new DrawCommand
            {
                Img = GetScaled(path, texture, width, height),
                X = x,
                Y = y,
                Width = width,
                Height = height,
                Angle = angle,
                OffsetX = offsetX,
                OffsetY = offsetY
            });
        }

        // Empieza un frame nuevo: descarta los dibujos del anterior.
        // Se llama una vez por vuelta del game loop, antes de los Render().
        public static void BeginFrame()
        {
            drawQueue.Clear();
            textQueue.Clear();
        }

        // Escribe texto en pantalla, en negrita y con sombra para que se lea sobre el pasto.
        // size: tamano en puntos. centered: si es true, x es el centro del texto.
        // background: color del recuadro de atras (con transparencia, por ejemplo Color.FromArgb(160, 0, 0, 0)), o null para no dibujarlo.
        public static void DrawText(string text, float x, float y, float size, Color color, bool centered = false, Color? background = null)
        {
            Font font;
            if (!uiFonts.TryGetValue(size, out font))
            {
                font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Point);
                uiFonts[size] = font;
            }

            textQueue.Add(new TextCommand
            {
                Text = text,
                X = x,
                Y = y,
                Font = font,
                Color = color,
                Centered = centered,
                Background = background
            });
        }

        // La textura desde la cache; si es la primera vez, la lee del disco
        public static Bitmap GetTexture(string path)
        {
            Bitmap texture;
            if (!textures.TryGetValue(path, out texture))
            {
                texture = LoadTexture(path);
                textures[path] = texture;
            }
            return texture;
        }

        // El tamano original de una textura, sin volver a abrir el archivo
        public static Size GetTextureSize(string path)
        {
            return GetTexture(path).Size;
        }

        private static Bitmap LoadTexture(string path)
        {
            // using: el archivo se suelta apenas se copia (Image.FromFile lo deja bloqueado)
            using (Image source = Image.FromFile(path))
            {
                // 32bppPArgb es el formato que GDI+ dibuja mas rapido
                Bitmap texture = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(texture))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height));
                }
                return texture;
            }
        }

        // Devuelve la textura ya escalada a width x height, creandola la primera vez.
        // Si no se puede (tamano invalido o cache llena) devuelve la original y se escala al dibujar.
        private static Image GetScaled(string path, Bitmap texture, float width, float height)
        {
            int w = (int)Math.Round(width);
            int h = (int)Math.Round(height);
            if (w <= 0 || h <= 0) return texture;
            if (w == texture.Width && h == texture.Height) return texture;

            var key = (path, w, h);
            Bitmap scaled;
            if (scaledTextures.TryGetValue(key, out scaled)) return scaled;
            if (scaledTextures.Count >= MAX_SCALED_TEXTURES) return texture;

            scaled = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(scaled))
            {
                // Como se escala una sola vez, se puede usar la mejor calidad
                g.CompositingMode = CompositingMode.SourceCopy;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (ImageAttributes noBorders = new ImageAttributes())
                {
                    noBorders.SetWrapMode(WrapMode.TileFlipXY);   // evita un borde transparente
                    g.DrawImage(texture, new Rectangle(0, 0, w, h), 0, 0, texture.Width, texture.Height, GraphicsUnit.Pixel, noBorders);
                }
            }
            scaledTextures[key] = scaled;
            return scaled;
        }

        public static void Clear(Color color)
        {
            window.ClearColor = color;
        }

        public static void OnKeyDown(KeyEventHandler handler)
        {
            window.KeyDown += handler;
        }

        public static void OnKeyUp(KeyEventHandler handler)
        {
            window.KeyUp += handler;
        }

        public static bool IsKeyDown(Keys key)
        {
            return pressedKeys.Contains(key);
        }

        public static bool IsKeyPressed(Keys key)
        {
            if (pressedKeys.Contains(key) && !handledKeys.Contains(key))
            {
                handledKeys.Add(key);
                return true;
            }

            return false;
        }

        public static void DebugLog(string message)
        {
            debugMessages.Add(message);
        }

        public static void ClearDebug()
        {
            debugMessages.Clear();
        }

        private class GameForm : Form
        {
            public Color ClearColor = Color.Black;

            public GameForm()
            {
                this.DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.CompositingQuality = CompositingQuality.HighSpeed;
                g.Clear(ClearColor);

                foreach (var cmd in drawQueue)
                {
                    if (cmd.Angle == 0f)
                    {
                        // Caso comun, sin rotacion: se dibuja directo, sin transformaciones
                        float dx = cmd.X - cmd.OffsetX * cmd.Width;
                        float dy = cmd.Y - cmd.OffsetY * cmd.Height;
                        if (cmd.Img.Width == (int)Math.Round(cmd.Width) && cmd.Img.Height == (int)Math.Round(cmd.Height))
                        {
                            // Ya esta pre-escalada: copia 1 a 1, lo mas rapido que tiene GDI+
                            g.DrawImage(cmd.Img, (int)Math.Round(dx), (int)Math.Round(dy), cmd.Img.Width, cmd.Img.Height);
                        }
                        else
                        {
                            g.DrawImage(cmd.Img, dx, dy, cmd.Width, cmd.Height);
                        }
                    }
                    else
                    {
                        g.TranslateTransform(cmd.X, cmd.Y);
                        g.RotateTransform(cmd.Angle);
                        g.DrawImage(cmd.Img, -cmd.OffsetX * cmd.Width, -cmd.OffsetY * cmd.Height, cmd.Width, cmd.Height);
                        g.ResetTransform();
                    }
                }

                // La UI va despues de todas las imagenes, asi queda siempre encima
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                foreach (var t in textQueue)
                {
                    SizeF size = g.MeasureString(t.Text, t.Font);
                    float left = t.Centered ? t.X - size.Width / 2 : t.X;

                    if (t.Background.HasValue)
                    {
                        using (SolidBrush back = new SolidBrush(t.Background.Value))
                            g.FillRectangle(back, left - 12, t.Y - 4, size.Width + 24, size.Height + 8);
                    }

                    using (SolidBrush shadow = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                        g.DrawString(t.Text, t.Font, shadow, left + 2, t.Y + 2);
                    using (SolidBrush brush = new SolidBrush(t.Color))
                        g.DrawString(t.Text, t.Font, brush, left, t.Y);
                }

                float debugY = 10;
                foreach (var msg in debugMessages)
                {
                    g.DrawString(msg, debugFont, debugBrush, 10, debugY);
                    debugY += debugFont.Height + 2;
                }

                // La cola NO se vacia aca: la vacia BeginFrame() al empezar el proximo frame.
                // Asi, si Windows pide repintar (por ejemplo al mover la ventana) se vuelve a
                // dibujar el ultimo frame, y si la ventana esta minimizada la cola no crece sin fin.
            }
        }

        public static bool IsRightClickPressed()
        {
            if (rightClickPressed)
            {
                rightClickPressed = false;
                return true;
            }

            return false;
        }
    }


}
