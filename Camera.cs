using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AndronacheD_tema08
{
    public class SimplePerspectiveCamera
    {
        private Vector3 position;
        private Vector3 target;
        private Vector3 up;

        private const float MOVE_SPEED = 1.0f;

        public SimplePerspectiveCamera()
        {
            position = new Vector3(15, 30, 45);
            target = new Vector3(0, 0, 0);
            up = new Vector3(0, 1, 0);
        }

        public SimplePerspectiveCamera(Vector3 pos, Vector3 lookAt, Vector3 upVector)
        {
            position = pos;
            target = lookAt;
            up = upVector;
        }

        public void SetCamera()
        {
            Matrix4 view = Matrix4.LookAt(position, target, up);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref view);
        }


        private Vector3 Forward => Vector3.Normalize(target - position);

        private Vector3 Right => Vector3.Normalize(Vector3.Cross(Forward, up));

        public void MoveForward()
        {
            Vector3 move = Forward * MOVE_SPEED;
            position += move;
            target += move;
            SetCamera();
        }

        public void MoveBackward()
        {
            Vector3 move = Forward * MOVE_SPEED;
            position -= move;
            target -= move;
            SetCamera();
        }

        public void MoveRight()
        {
            Vector3 move = Right * MOVE_SPEED;
            position += move;
            target += move;
            SetCamera();
        }

        public void MoveLeft()
        {
            Vector3 move = Right * MOVE_SPEED;
            position -= move;
            target -= move;
            SetCamera();
        }

        public void MoveUp()
        {
            Vector3 move = up * MOVE_SPEED;
            position += move;
            target += move;
            SetCamera();
        }

        public void MoveDown()
        {
            Vector3 move = up * MOVE_SPEED;
            position -= move;
            target -= move;
            SetCamera();
        }

        public void LookAt(Vector3 newTarget)
        {
            target = newTarget;
            SetCamera();
        }

        public void SetPosition(Vector3 newPosition)
        {
            position = newPosition;
            SetCamera();
        }

        public Vector3 GetPosition() => position;
        public Vector3 GetTarget() => target;
    }
}
