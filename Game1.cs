using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_DuClasser;

namespace Skolprojekt;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D texture;
    private SpriteFont Font;
    private Camera2D camera2D;
    private KeyboardState kstate;
    private Du du = new Du(500,500,30,30);

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }
    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        camera2D = new Camera2D(GraphicsDevice);
        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Font = Content.Load<SpriteFont>("Font1");
        texture = new Texture2D(GraphicsDevice, 1, 1);
        texture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }
    protected override void Update(GameTime gameTime)
    {
        kstate = Keyboard.GetState();
        du.Update();
        




        //camera2D.Pos=du.centrum;
        if (kstate.IsKeyDown(Keys.Escape)){
            Exit();
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(transformMatrix: camera2D.get_transformation());

            _spriteBatch.Draw(texture,du.rec,Color.Blue);


        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
