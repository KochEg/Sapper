using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System;
using System.Numerics;

namespace sapper
{
    internal class Program
    {
		private static IWindow _window;
		private static GL _gl;
		private static Game _game;
		private static float delta;

		//private const int SIZE_WINDOW = 800;
		//private const int WIDTH = 25;
		//private const int HEIGHT = 25;
		//private static int _mine_count = 100;

		//private const int SIZE_WINDOW = 500;
		//private const int WIDTH = 10;
		//private const int HEIGHT = 10;
		//private static int _mine_count = 15;


		private const int SIZE_WINDOW = 600;
		private const int WIDTH = 15;
		private const int HEIGHT = 15;
		private static int _mine_count = 35;


		static unsafe void Main(string[] args)
        {
			var options = WindowOptions.Default;
			options.Size = new Vector2D<int>(SIZE_WINDOW, SIZE_WINDOW);
			options.Title = "Sapper";
			_window = Window.Create(options);
			delta = (float)SIZE_WINDOW / (WIDTH * HEIGHT);
			_window.Load += OnLoad;
			_window.Update += OnUpdate;
			_window.Render += OnRender;
			_window.Closing += OnClose;

			_window.Run();

			_window.Dispose();
		}

		private static void OnLoad()
		{
			IInputContext input = _window.CreateInput();
			for (int i = 0; i < input.Mice.Count; i++)
			{
				input.Mice[i].MouseDown += MouseDown;
				input.Mice[i].MouseMove += OnMouseMove;
			}
			_gl = _window.CreateOpenGL();
			_gl.ClearColor(0.0f, 0.0f, 0.0f, 0.0f);

			_game = new Game(_gl);
			_game.StartNewGame(WIDTH, HEIGHT, _mine_count);
		}

		private static unsafe void OnUpdate(double deltaTime)
		{

		}

		private static unsafe void OnRender(double deltaTime)
		{
			_gl.Clear(ClearBufferMask.ColorBufferBit);
			if (_game.Mines == _game.ClosedCells) //если кол-во мин станет равно кол-ву закрытых клеток, то победа, начинаем заново
				_game.StartNewGame(WIDTH, HEIGHT, _mine_count);

			_game.ShowGame(_gl, WIDTH, HEIGHT);

		}

		private static void OnClose()
		{
			_game.Dispose();
		}

		private static unsafe void MouseDown(IMouse mouse, MouseButton mouseButton)
		{
			if (mouseButton == MouseButton.Left)
			{
				if (_game.IsFailed)
				{
					_game.StartNewGame(WIDTH, HEIGHT, _mine_count);
					_game.IsFailed = false;
				}
				else
				{
					int x = (int)(mouse.Position.X / (WIDTH * delta));//помним что начало координат перенесли в нижний левый угол
					int y = (int)(HEIGHT - mouse.Position.Y / (HEIGHT * delta));//помним что ось У смотрит снизу вверх в openGL преобразовываем иначе

					if (_game.IsCellInField(x, y , WIDTH , HEIGHT) && !_game.Field[x,y].IsFlag) //открыть поле можно только если там нет флага
						_game.OpenFields(x, y, WIDTH, HEIGHT);
				}

			}
			else if(mouseButton == MouseButton.Right)
			{
				int x = (int)(mouse.Position.X / (WIDTH * delta));//помним что начало координат перенесли в нижний левый угол
				int y = (int)(HEIGHT - mouse.Position.Y / (HEIGHT * delta));//помним что ось У смотрит снизу вверх в openGL преобразовываем иначе

				if (_game.IsCellInField(x, y, WIDTH, HEIGHT))
					_game.Field[x, y].IsFlag = !_game.Field[x, y].IsFlag; //ПКМ устанавливаем флажок на поле

			}
		}	

		private static unsafe void OnMouseMove(IMouse mouse, Vector2 position)
		{
				
		}
	}
}
