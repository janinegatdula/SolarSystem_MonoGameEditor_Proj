using System.Windows.Forms;
using Editor.Engine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Editor.Editor
{
    public class GameEditor : Game //REPONSIBLE FOR THE INITIALIZATION OF THE GAME EDITOR
    {
        internal Project Project { get; set; } //remove level line, add project

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private FormEditor m_parent; //reference to the windows form

        public GameEditor() //base constructor
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        public GameEditor(FormEditor _parent) : this() //override constructor
        {
            m_parent =_parent; //save argument to local var
            Form gameForm = Control.FromHandle(Window.Handle) as Form; //getting the window handle as a pointer and cast it as form object
            gameForm.TopLevel = false; //independent window
            gameForm.Dock = DockStyle.Fill; //occupies the available area
            gameForm.FormBorderStyle = FormBorderStyle.None; //removes default menuu bar
            m_parent.splitContainer.Panel1.Controls.Add(gameForm); //access the split container, access panel 1, then add the monogame window
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            RasterizerState state = new RasterizerState();
            state.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = state;

            base.Initialize();
        }

        protected override void LoadContent()
        {

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            if (Project != null) Project.Render();

            base.Draw(gameTime);
        }

        public void AdjustAspectRatio()
        {
            if (Project == null) return;
         
            Camera c = Project.CurrentLevel.GetCamera();
            c.Update(c.Position, _graphics.GraphicsDevice.Viewport.AspectRatio);
        }

        //In this class, the contents are not managed or edited here, it will only manage the very project
    }
}
