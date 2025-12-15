using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace pacman
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D pacTexture;
        Rectangle pacLocation;
        Vector2 pacSpeed;
        KeyboardState keyboardstate;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            pacLocation = new Rectangle(10, 10, 75, 75);
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            pacTexture = Content.Load<Texture2D>("PacRight");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            pacSpeed = new Vector2();
            keyboardstate = Keyboard.GetState();

            pacSpeed = Vector2.Zero;
            if (keyboardstate.IsKeyDown(Keys.Up))
            {
                pacSpeed.Y -= 2;
            }
            if (keyboardstate.IsKeyDown(Keys.Right))
            {
                pacSpeed.X -= 2;
            }
            if (keyboardstate.IsKeyDown(Keys.Left))
            {
                pacSpeed.X -= 2;
            }

            pacLocation.Offset(pacSpeed);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here


            base.Draw(gameTime);
        }
    }
}
