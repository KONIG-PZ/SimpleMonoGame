using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace prac
{
    internal class Player : Sprite
    {
        public Player(Texture2D texture, Vector2 position) : base(texture, position) { }

        public void Update(GameTime gameTime, List<Sprite> collisionGroup)
        {

            float changeX = 0;

            if (Keyboard.GetState().IsKeyDown(Keys.Right))
            {
                changeX += 5;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Left))
            {
                changeX -= 5;
            }
            position.X += changeX;

            foreach(var spirte in collisionGroup)
            {
                if (spirte.Rect.Intersects(Rect))
                {
                    position.X -= changeX;
                }
            }


            float changeY = 0;

            if (Keyboard.GetState().IsKeyDown(Keys.Up))
            {
                changeY -= 5;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Down))
            {
                changeY += 5;
            }
            position.Y += changeY;

            foreach (var spirte in collisionGroup)
            {
                if (spirte.Rect.Intersects(Rect))
                {
                    position.Y -= changeY;
                }
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}
