using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AndronacheD_tema08
{
    public class Light
    {
        private float[] position = new float[4] { 12.0f, 18.0f, 8.0f, 0.0f };
        private float[] ambient = new float[4] { 0.3f, 0.3f, 0.3f, 1.0f };
        private float[] diffuse = new float[4] { 0.4f, 0.5f, 0.6f, 1.0f };
        private float[] specular = new float[4] { 0.7f, 0.8f, 0.4f, 1.0f };
        private LightName lightName;

        private bool enabled = false;

        public void Toogle()
        {
            enabled = !enabled;
            if (!enabled)
            {
                GL.Disable((EnableCap)lightName);
            }
            else
            {
                GL.Enable((EnableCap)lightName);
            }

        }
        public Light(int index)
        {
            if (index == 0)
            {
                lightName = LightName.Light0;
            }
            else
            {
                lightName = LightName.Light1;
                position = new float[4] { -15.0f, 7.0f, 10.0f, 1.0f };
                ambient = new float[4] { 0.25f, 0.35f, 0.4f, 1.0f };
                diffuse = new float[4] { 0.35f, 0.45f, 0.9f, 1.0f };
                specular = new float[4] { 0.27f, 0.17f, 1.0f, 1.0f };
            }
        }


        public void MoveBackward(float delta)
        {
            if (!enabled)
            {
                return;
            }
            position[2] += delta;
        }

        public void MoveForward(float delta)
        {
            if (!enabled)
            {
                return;
            }
            position[2] -= delta;
        }
        public void MoveLeft(float delta)
        {
            if (!enabled)
            {
                return;
            }

            position[0] -= delta;
        }
        public void MoveRight(float delta)
        {
            if (!enabled)
            {
                return;
            }

            position[0] += delta;
        }
        public void MoveUp(float delta)
        {
            if (!enabled)
            {
                return;
            }
            position[1] += delta;
        }
        public void MoveDown(float delta)
        {
            if (!enabled)
            {
                return;
            }
            position[1] -= delta;
        }
        public void ApplyLight()
        {
            if (!enabled)
            {
                return;
            }
            GL.Light(lightName, LightParameter.Position, position);
            GL.Light(lightName, LightParameter.Ambient, ambient);
            GL.Light(lightName, LightParameter.Diffuse, diffuse);
            GL.Light(lightName, LightParameter.Specular, specular);
            GL.Enable(EnableCap.Lighting);
            GL.Enable((EnableCap)lightName);
        }

    }
}
