using System;
using Editor;
using System.Threading;
using Editor.Editor;
//ASSIGNMENT 1 - GAME TOOLS

//set STA for openfiledialog to work
Thread.CurrentThread.SetApartmentState(ApartmentState.Unknown);
Thread.CurrentThread.SetApartmentState(ApartmentState.STA);


//CREATE EDITOR
FormEditor editor = new();
editor.Game = new GameEditor(editor); //Set editor as new game editor
editor.Show(); //make sure the form is visible 
editor.Game.Run(); //run the editor