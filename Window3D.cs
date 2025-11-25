using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using AndronacheD_tema08;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AndronacheD_tema08
{
    public class Window3D : GameWindow
    {
        private Cub cub;
        private SimplePerspectiveCamera _camera = new SimplePerspectiveCamera();
        private Light light1 = new Light(0);
        private Light light2 = new Light(1);

        public Window3D() : base(1280, 768, new GraphicsMode(32, 24, 0, 8))
        {
            cub = new Cub();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            DisplayHelp();

            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.Nicest);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.ClearColor(Color4.Black);

            GL.Viewport(0, 0, this.Width, this.Height);

            Matrix4 perspectiva = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)this.Width / (float)this.Height, 1, 500);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspectiva);

            _camera.SetCamera();
        }

        KeyboardState previousKeyboardState;
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Key.Escape))
            {
                this.Close();
            }

            if (keyboardState.IsKeyDown(Key.L) && !previousKeyboardState.IsKeyDown(Key.L))
            {
                light1.Toogle();
            }
            if (keyboardState.IsKeyDown(Key.K) && !previousKeyboardState.IsKeyDown(Key.K))
            {
                light2.Toogle();
            }

            if (keyboardState.IsKeyDown(Key.Up))
            {
                _camera.MoveForward();
            }
            if (keyboardState.IsKeyDown(Key.Down))
            {
                _camera.MoveBackward();
            }
            if (keyboardState.IsKeyDown(Key.Left))
            {
                _camera.MoveLeft();
            }
            if (keyboardState.IsKeyDown(Key.Right))
            {
                _camera.MoveRight();
            }
            if (keyboardState.IsKeyDown(Key.W))
            {
                light1.MoveUp(1);
            }
            if (keyboardState.IsKeyDown(Key.S))
            {
                light1.MoveDown(1);
            }
            if (keyboardState.IsKeyDown(Key.A))
            {
                light1.MoveLeft(1);
            }
            if (keyboardState.IsKeyDown(Key.D))
            {
                light1.MoveRight(1);
            }
            if (keyboardState.IsKeyDown(Key.Q))
            {
                light1.MoveForward(1);
            }
            if (keyboardState.IsKeyDown(Key.E))
            {
                light1.MoveBackward(1);
            }
            if (keyboardState.IsKeyDown(Key.T))
            {
                light2.MoveUp(1);
            }
            if (keyboardState.IsKeyDown(Key.G))
            {
                light2.MoveDown(1);
            }
            if (keyboardState.IsKeyDown(Key.F))
            {
                light2.MoveLeft(1);
            }
            if (keyboardState.IsKeyDown(Key.H))
            {
                light2.MoveRight(1);
            }
            if (keyboardState.IsKeyDown(Key.R))
            {
                light2.MoveForward(1);
            }
            if (keyboardState.IsKeyDown(Key.Y))
            {
                light2.MoveBackward(1);
            }


            previousKeyboardState = keyboardState;
        }
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            _camera.SetCamera();
            light1.ApplyLight();
            light2.ApplyLight();

            cub.Draw();

            this.SwapBuffers();
        }

        protected void DisplayHelp()
        {
            Console.WriteLine("Controls:");
            Console.WriteLine("L: Toggle light 1");
            Console.WriteLine("K: Toggle light 2");
            Console.WriteLine("W/S - Up/Down light 1");
            Console.WriteLine("A/D - Left/Right light 1");
            Console.WriteLine("Q/E - Forward/Backward light 1");
            Console.WriteLine("T/G - Up/Down light 2");
            Console.WriteLine("F/H - Left/Right light 2");
            Console.WriteLine("R/Y - Forward/Backward light 2");
            Console.WriteLine("Arrow Keys: Move camera forward/backward/left/right");
        }
    }
}
