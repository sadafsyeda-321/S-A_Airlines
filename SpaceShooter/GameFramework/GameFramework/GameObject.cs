using System;
using System.Collections.Generic;
using System.Text;

namespace GameFramework
{
    public class GameObject
    {
        public PictureBox Pb;
        bool isFallUnderGravity = false;
        public GameObject(Image img, int left, int top, bool isFallUnderGravity)
        {
            Pb =new PictureBox();
            Pb.Image = img;
            Pb.Width = img.Width;
            Pb.Height = img.Height;
            Pb.BackColor = Color.Transparent;
            Pb.Left = left;
            Pb.Top = top;
            this.isFallUnderGravity = isFallUnderGravity;
        }
        public void update(int gravity)
        {
            if (isFallUnderGravity)
            {
                Pb.Top = Pb.Top + gravity;
            }
        }
    }
}
