using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AndronacheD_tema08
{
    public class Cub
    {

        private Vector3 _vertex1 = new Vector3(1, 0, -1);
        private Vector3 _vertex2 = new Vector3(1, 2, -1);
        private Vector3 _vertex3 = new Vector3(-1, 0, -1);
        private Vector3 _vertex4 = new Vector3(-1, 2, -1);
        private Vector3 _vertex5 = new Vector3(-1, 0, 1);
        private Vector3 _vertex6 = new Vector3(-1, 2, 1);
        private Vector3 _vertex7 = new Vector3(1, 0, 1);
        private Vector3 _vertex8 = new Vector3(1, 2, 1);
        private Color _color1 = Color.Blue;
        private Color _color2 = Color.Orange;
        private Color _color3 = Color.Red;

        private int _scaleFactor = 7;
       
        public void ScaleBy(int s)
        {
            _scaleFactor = s;
        }

        public void MoveUp(int delta)
        {
            _vertex1.Y += delta;
            _vertex2.Y += delta;
            _vertex3.Y += delta;
            _vertex4.Y += delta;
            _vertex5.Y += delta;
            _vertex6.Y += delta;
            _vertex7.Y += delta;
            _vertex8.Y += delta;
        }

        public void MoveForward(int delta)
        {
            _vertex1.Z -= delta;
            _vertex2.Z -= delta;
            _vertex3.Z -= delta;
            _vertex4.Z -= delta;
            _vertex5.Z -= delta;
            _vertex6.Z -= delta;
            _vertex7.Z -= delta;
            _vertex8.Z -= delta;
        }

        public void MoveBackward(int delta)
        {
            _vertex1.Z += delta;
            _vertex2.Z += delta;
            _vertex3.Z += delta;
            _vertex4.Z += delta;
            _vertex5.Z += delta;
            _vertex6.Z += delta;
            _vertex7.Z += delta;
            _vertex8.Z += delta;
        }

        public int GetBottomY()
        {
            return (int)Math.Min(Math.Min(_vertex1.Y, _vertex3.Y), Math.Min(_vertex5.Y, _vertex7.Y));
        }
        public int GetTopY()
        {
            return (int)Math.Max(Math.Max(_vertex2.Y, _vertex4.Y), Math.Max(_vertex6.Y, _vertex8.Y));
        }
        public int GetLeftX()
        {
            return (int)Math.Min(Math.Min(_vertex3.X, _vertex4.X), Math.Min(_vertex5.X, _vertex6.X));
        }
        public int GetRightX()
        {
            return (int)Math.Max(Math.Max(_vertex1.X, _vertex2.X), Math.Max(_vertex7.X, _vertex8.X));
        }
        public int GetFrontZ()
        {
            return (int)Math.Min(Math.Min(_vertex1.Z, _vertex2.Z), Math.Min(_vertex3.Z, _vertex4.Z));
        }

        public int GetBackZ()
        {
            return (int)Math.Max(Math.Max(_vertex5.Z, _vertex6.Z), Math.Max(_vertex7.Z, _vertex8.Z));
        }


        public void MoveDown(int delta)
        {
            _vertex1.Y -= delta;
            _vertex2.Y -= delta;
            _vertex3.Y -= delta;
            _vertex4.Y -= delta;
            _vertex5.Y -= delta;
            _vertex6.Y -= delta;
            _vertex7.Y -= delta;
            _vertex8.Y -= delta;
        }

        public void MoveLeft(int delta)
        {
            _vertex1.X -= delta;
            _vertex2.X -= delta;
            _vertex3.X -= delta;
            _vertex4.X -= delta;
            _vertex5.X -= delta;
            _vertex6.X -= delta;
            _vertex7.X -= delta;
            _vertex8.X -= delta;
        }

        public void MoveRight(int delta)
        {
            _vertex1.X += delta;
            _vertex2.X += delta;
            _vertex3.X += delta;
            _vertex4.X += delta;
            _vertex5.X += delta;
            _vertex6.X += delta;
            _vertex7.X += delta;
            _vertex8.X += delta;
        }

        private void ResetY()
        {
            _vertex1.Y = 0;
            _vertex3.Y = 0;
            _vertex5.Y = 0;
            _vertex7.Y = 0;
            _vertex2.Y = 2;
            _vertex4.Y = 2;
            _vertex6.Y = 2;
            _vertex8.Y = 2;

        }

        public void SetColor(Color c1, Color c2)
        {
            _color1 = c1;
            _color2 = c2;
        }

        public void Draw()
        {
            GL.Begin(PrimitiveType.QuadStrip);
            GL.Color3(_color1);
            GL.Vertex3(_vertex1 * _scaleFactor);
            GL.Vertex3(_vertex2 * _scaleFactor);

            GL.Vertex3(_vertex3 * _scaleFactor);
            GL.Vertex3(_vertex4 * _scaleFactor);
            GL.Vertex3(_vertex5 * _scaleFactor);
            GL.Vertex3(_vertex6 * _scaleFactor);
            GL.Color3(_color2);
            GL.Vertex3(_vertex7 * _scaleFactor);
            GL.Vertex3(_vertex8 * _scaleFactor);
            GL.Vertex3(_vertex1 * _scaleFactor);
            GL.Vertex3(_vertex2 * _scaleFactor);
            GL.End();
            GL.Begin(PrimitiveType.TriangleStrip);
            GL.Color3(_color3);
            GL.Vertex3(_vertex2 * _scaleFactor);

            GL.Vertex3(_vertex4 * _scaleFactor);
            GL.Color3(_color1);
            GL.Vertex3(_vertex8 * _scaleFactor);
            GL.Vertex3(_vertex6 * _scaleFactor);
            GL.End();
            GL.Begin(PrimitiveType.TriangleStrip);
            GL.Color3(_color3);
            GL.Vertex3(_vertex1 * _scaleFactor);
            GL.Vertex3(_vertex3 * _scaleFactor);
            GL.Vertex3(_vertex7 * _scaleFactor);
            GL.Vertex3(_vertex5 * _scaleFactor);
            GL.End();
        }
    }
}
