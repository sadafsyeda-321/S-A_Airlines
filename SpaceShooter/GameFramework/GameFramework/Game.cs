using System;
using System.Collections.Generic;
using System.Text;

namespace GameFramework
{
    public class Game
    {
        int gravity = 10;
        List<GameObject> gameObjectList;
        Form container;
        public Game(int gravity, Form container)
        {
            this.gravity = gravity;
            gameObjectList = new List<GameObject>();
            this.container = container;
        }
        public void addGameObject(Image img, int left, int top, bool isFallUnderGravity)
        {
            GameObject gameObject = new GameObject(img, left, top, isFallUnderGravity);
            gameObjectList.Add(gameObject);
            container.Controls.Add(gameObject.Pb);
        }
        public void update()
        {
            foreach (GameObject go in gameObjectList)
            {
                go.update(this.gravity);
            }
        }
    }
}
