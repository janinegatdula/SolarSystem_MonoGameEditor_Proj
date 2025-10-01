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
                Models teapot = new(_content, "Sun", "SunDiffuse", "MyShader", Vector3.Zero, 2.0f);
                //teapot.SetShader(_content.Load<Effect>("MyShader"));
                AddModel(teapot);
            }
            
        }

        //ADD PLANET
        public void LoadPlanet(ContentManager _content) //load the content models into the level
        {
       
         //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
         Models teapot = new(_content, "World", "WorldDiffuse", "MyShader", Vector3.Zero, 2.0f);
         //teapot.SetShader(_content.Load<Effect>("MyShader"));
          AddModel(teapot);
     

        }

        public void AddModel(Models _model) //add model method
        {
            m_models.Add(_model);
        }

        public void Render() //render method
        {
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
            m_camera.Deserialize(_stream, _content);
        }
    }
}
