using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class BoxBoy
    {
        float x;
        float speed = 150;
        public void Setup()
        {
            x = 400;
        }

        public void Update()
        {
            DrawBoxBoy();

            if (Input.IsKeyboardKeyDown(KeyboardKey.Right))
            {
                x += speed * Time.DeltaTime;
            }

            if (Input.IsKeyboardKeyDown(KeyboardKey.Left))
            {
                x -= speed * Time.DeltaTime;
            }
        }

        public void DrawBoxBoy()
        {
            Draw.SetLineSize(3);
            ///Draws BoxBoy's body
            Draw.Rectangle(x + 370, 490, 50, 50);
            Draw.SetFillColor(Color.White);
            Draw.SetLineColor(Color.Black);

            ///Draws BoxBoy's left eye
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right))
            {
                Draw.Rectangle(x + 390, 510, 5, 5);
            }
            else if (Input.IsKeyboardKeyDown(KeyboardKey.Left))
            {
                Draw.Rectangle(x + 380, 510, 5, 5);
            }
            else
            {
                Draw.Rectangle(x + 385, 510, 5, 5);
            }

            ///Draws BoxBoy's right eye
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right))
            {
                Draw.Rectangle(x + 405, 510, 5, 5);
            }
            else if (Input.IsKeyboardKeyDown(KeyboardKey.Left))
            {
                Draw.Rectangle(x + 395, 510, 5, 5);
            }
            else
            {
                Draw.Rectangle(x + 400, 510, 5, 5);
            }

            ///Draws left leg
            Draw.Rectangle(x + 385, 540, 5, 10);
            ///Draws right leg
            Draw.Rectangle(x + 400, 540, 5, 10);
            
        }
    }
}
