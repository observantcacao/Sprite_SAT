using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TestRotation
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Sprite _sprite;
        private Sprite _sprite2;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _sprite = new Sprite(new Vector2(_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2), new Vector2(100, 100), true);
            _sprite2 = new Sprite(new Vector2(_graphics.PreferredBackBufferWidth / 2 + 110, _graphics.PreferredBackBufferHeight / 2), new Vector2(100, 100), false);
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _sprite.LoadContent(GraphicsDevice, Color.Red);
            _sprite2.LoadContent(GraphicsDevice, Color.Green);
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _sprite.Update(gameTime);
            //_sprite2.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            if (Sprite.IsColliding(_sprite, _sprite2))
            {
                GraphicsDevice.Clear(Color.White);
            }
            else
            {
                GraphicsDevice.Clear(Color.CornflowerBlue);
            }

            _spriteBatch.Begin();

            _sprite.Draw(_spriteBatch);
            _sprite2.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
