using System;
using System.Collections.Generic;
using System.Text;

namespace GameFramework
{
    public class GameObject
    {
        public PictureBox Pb;
        IMovement controller;
        public GameObject(Image img, int left, int top, IMovement controller)
        {
            Pb =new PictureBox();
            Pb.Image = img;
            Pb.Width = img.Width;
            Pb.Height = img.Height;
            Pb.BackColor = Color.Transparent;
            Pb.Left = left;
            Pb.Top = top;
            this.controller = controller;
        }
        public void update()
        {
            this.Pb.Location = controller.move(this.Pb.Location);
            }
        }
    }

