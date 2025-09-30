using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Editor.Engine;
using Editor.Engine.Interfaces;
using Microsoft.Xna.Framework.Content;

namespace Editor.Editor
{
    internal class Project: ISerializable //RESPONSIBLE FOR INITIALIZING THE CONTENT OF THE PROJECT
    {
        public Level CurrentLevel { get; set; } = null; //Project has its levels
        public List<Level> Levels { get; set; } =  new(); //project has its list of levels
        public string Folder { get; set; } = string.Empty; //project is under a folder
        public string Name { get; set; } = string.Empty ; //project has a name

        public Project() { }

        public Project(ContentManager _content, string _name) //project needs its content and name
        {
            Folder = Path.GetDirectoryName(_name); //path of the project is set
            Name = Path.GetFileName(_name); //name of the project is set
            if (!Name.ToLower().EndsWith(".oce")) //project must be named with .oce
            {
                Name += ".oce";
            }

            //add a default level
            AddLevel(_content); //level is created with the made contents
        }

        public void AddLevel(ContentManager _content) //add level method needs its contents
        {
            CurrentLevel = new();
            //CurrentLevel.LoadContent(_content); //under level class, the contents are loaded 
            Levels.Add(CurrentLevel); // the level is added to the list under project
        }

        public void Render() //render method
        {
            CurrentLevel.Render(); //level is called to render
        }

        public void Serialize(BinaryWriter _stream) //save method
        {
            //every member variable is serialized
            _stream.Write(Levels.Count);
            int clIndex = Levels.IndexOf(CurrentLevel);
            foreach (var level in Levels) 
            { 
                level.Serialize(_stream);
            }
            _stream.Write(clIndex);
            _stream.Write(Folder);
            _stream.Write(Name);
        }

        public void Deserialize(BinaryReader _stream, ContentManager _content) //load method
        {
            //every member variable is deserialized
            int levelCount = _stream.ReadInt32();
            for (int count = 0; count < levelCount; count++) 
            {
                Level l = new();
                l.Deserialize(_stream, _content);
                Levels.Add(l);
            }
            int clIndex = _stream.ReadInt32();
            CurrentLevel = Levels[clIndex];
            Folder = _stream.ReadString();
            Name = _stream.ReadString();

        }
    }
}
