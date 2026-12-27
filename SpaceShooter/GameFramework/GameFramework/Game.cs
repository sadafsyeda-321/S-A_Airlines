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
        public Game(Form container)
        {
            gameObjectList = new List<GameObject>();
            this.container = container;
        }
        public void addGameObject(Image img, int left, int top, IMovement controller)
        {
            GameObject gameObject = new GameObject(img, left, top, controller);
            gameObjectList.Add(gameObject);
            container.Controls.Add(gameObject.Pb);
        }
        public void update()
        {
            foreach (GameObject go in gameObjectList)
            {
                go.update();
            }
        }
    }
}
