using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Editor.Engine.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
namespace Editor.Engine
{

    internal class Level : ISerializable //RESPONSIBLE FOR INITIALIZING THE CONTENTS OF THE LEVEL
    {
        //accessors
        public Camera GetCamera() { return m_camera; } //Level has its camera

        //members
        private List<Models> m_models = new(); //level has its list of models
        private List<(Models planet, float spinSpeed, float orbitSpeed)> m_planets = new(); //level has a list of planets
        private List<(Models moon, Models parent, float spinSpeed, float orbitSpeed)> m_moons = new(); //level has a list of moons

        private Camera m_camera = new(new Vector3(0, 0, 300), 16 / 9);

        public Level() { }

        public void LoadContent(ContentManager _content) //load the content models into the level
        {
            //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
            Models teapot = new(_content, "Sun", "SunDiffuse", "MyShader", Vector3.Zero, 2.0f);
            //teapot.SetShader(_content.Load<Effect>("MyShader"));
            AddModel(teapot);
        }

        //ADD SUN METHOD
        public void LoadSun(ContentManager _content) //load the content models into the level
        {
            bool sunExists = m_models.Any(m => m.Texture.Tag != null && m.Texture.Tag.ToString() == "SunDiffuse");

            if (!sunExists)
            {
                //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
                Models sun = new(_content, "Sun", "SunDiffuse", "MyShader", Vector3.Zero, 2.0f);
                //teapot.SetShader(_content.Load<Effect>("MyShader"));
                AddModel(sun);
            }
            
        }

        //ADD PLANET
        public void LoadPlanet(ContentManager _content) //load the content models into the level
        {
            if (m_planets.Count >= 5) return; //If more than 5 planets, return

            Random r = new Random();

            float x = r.Next(-150, 150); //RANDOM X POSITION
            float y = r.Next(-90, 90);  //RANDOM Y POSITION

            //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
            Models planet = new(_content, "World", "WorldDiffuse", "MyShader", new Vector3(x, y, 0), 0.75f);
            //teapot.SetShader(_content.Load<Effect>("MyShader"));
            float spnSpeed = (float)(0.02 + r.NextDouble() * 0.01); //SPIN SPEED AT Y AXIS
            float orbSpeed = (float)(0.001 + r.NextDouble() * 0.001); //ORBIT SPEED AT Y AXIS

            m_planets.Add((planet, spnSpeed, orbSpeed));

            AddModel(planet);
        }

        //ADD MOON
        public void LoadMoon(ContentManager _content) //load the content models into the level
        {

            Random r = new Random();


            foreach (var (planet, a, b) in m_planets){ //for each planet, we add a moon
                //IN THE PLANET'S POSITION BUT + 20 ALONGSIDE THE X AXIS
                Vector3 pos = new Vector3(planet.Position.X + 20, planet.Position.Y, planet.Position.Z);

                float size = (float)(0.2 + r.NextDouble() * 0.2); //random scale 0.2 to 0.4

                float spnSpeed = (float)(0.005 + r.NextDouble() * 0.005); //SPIN SPEED AT Y AXIS
                float orbSpeed = (float)(0.01 + r.NextDouble() * 0.01); //ORBIT SPEED AT Y AXIS

                //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
                Models moon = new(_content, "Moon", "MoonDiffuse", "MyShader", pos, size);

                m_moons.Add((moon, planet, spnSpeed, orbSpeed));

                AddModel(moon);
            }

            

            
        }

        public void AddModel(Models _model) //add model method
        {
            m_models.Add(_model);
        }

        public void Render() //render method
        {
            foreach(var (moon, parent, spinSpd, orbSpd) in m_moons)
            {
                //spin around its own y axis
                moon.Rotation = new Vector3(moon.Rotation.X, moon.Rotation.Y + spinSpd, moon.Rotation.Z);

                //get the parent position
                Vector2 parentpos = new Vector2(parent.Position.X, parent.Position.Y);

                //get the current moon 2d position relative to the parent
                Vector2 moonpos = new Vector2(moon.Position.X, moon.Position.Y) - parentpos;

                //rotation around the parent 
                moonpos = Vector2.Transform(moonpos, Matrix.CreateRotationZ(orbSpd));

                //update the 3d position
                moon.Position = new Vector3(moonpos.X + parentpos.X, moonpos.Y + parentpos.Y, moon.Position.Z);
            }

            foreach (var (planet, spinSpeed, orbitSpeed) in m_planets) 
            {
                //spin around its own y axis
                planet.Rotation = new Vector3(planet.Rotation.X, planet.Rotation.Y + spinSpeed, planet.Rotation.Z);

                Vector2 pos = new Vector2(planet.Position.X, planet.Position.Y); //get the current 2d positions
                pos = Vector2.Transform(pos, Matrix.CreateRotationZ(orbitSpeed)); //rotation around the sun - origin

                //update the 3d position
                planet.Position = new Vector3(pos.X, pos.Y, planet.Position.Z);
            }

            foreach (Models m in m_models) //for each models
            {
                m.Render(m_camera.View, m_camera.Projection);
            }
        }

        public void Serialize(BinaryWriter _stream) //save method
        {
            _stream.Write(m_models.Count);
            foreach (var model in m_models)
            {
                model.Serialize(_stream);
            }

            _stream.Write(m_planets.Count);
            foreach(var (planet, spinSpeed, orbitSpeed) in m_planets)
            {
                int index = m_models.IndexOf(planet);
                _stream.Write(index);
                _stream.Write(spinSpeed);
                _stream.Write(orbitSpeed);
            }

            _stream.Write(m_moons.Count);
            foreach (var (moon, parent, spinSpeed, orbitSpeed) in m_moons)
            {
                int index = m_models.IndexOf(moon);
                int parentInd = m_models.IndexOf(parent);

                _stream.Write(index);
                _stream.Write(parentInd);
                _stream.Write(spinSpeed);
                _stream.Write(orbitSpeed);
            }

            m_camera.Serialize(_stream);


        }

        public void Deserialize(BinaryReader _stream, ContentManager _content) //load method
        {
            int modelCount = _stream.ReadInt32();
            for (int count = 0; count < modelCount; count++) 
            {
                Models m = new();
                m.Deserialize(_stream, _content);
                m_models.Add(m);
            }

            int planetCount = _stream.ReadInt32();
            //m_planets.Clear();
            for (int count = 0; count < planetCount; count++)
            {
                int index = _stream.ReadInt32();
                float spinSpeed = _stream.ReadSingle();
                float orbitSpeed = _stream.ReadSingle();

                Models planet = m_models[index];
                m_planets.Add((planet, spinSpeed, orbitSpeed));
            }

            int moonCount = _stream.ReadInt32();
            //m_moons.Clear();
            for (int count = 0; count < moonCount; count++) 
            {
                int index = _stream.ReadInt32();
                int parentInd = _stream.ReadInt32();
                float spinSpeed = _stream.ReadSingle();
                float orbitSpeed = _stream.ReadSingle();

                Models moon = m_models[index];
                Models parent = m_models[parentInd];

                m_moons.Add((moon, parent, spinSpeed, orbitSpeed));
            }

            m_camera.Deserialize(_stream, _content);
        }
    }
}
