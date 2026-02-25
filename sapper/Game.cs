using Silk.NET.OpenGL;
using System.Numerics;

namespace sapper
{
	internal class Game : IDisposable
	{
		private Cell[,] _field;
		private int _mines;
		private int _closedCells;
		private bool _isFailed;
		private Random _random = new Random();
		private Shader _shader;
		private ClosedCell _closedCell;
		private OpenedCell _openedCell;
		private Mine _mine;
		private Flag _flag;
		private Count _count;

		public Cell[,] Field => _field;
		public bool IsFailed
		{
			get => _isFailed;
			set => _isFailed = value;
		}
		public int ClosedCells => _closedCells;
		public int Mines => _mines;

		public Game(GL gl)
		{
			_shader = new Shader(gl, "shaderCell.vert", "shaderCell.frag");
			_closedCell = new ClosedCell(gl);
			_openedCell = new OpenedCell(gl);
			_mine = new Mine(gl);
			_flag = new Flag(gl);
			_count = new Count(gl);
		}

		public void StartNewGame(int widthField, int heightField, int mines)
		{
			_field = new Cell[widthField, heightField];
			for (int i = 0; i < widthField; i++)
			{
				for (int j = 0; j < heightField; j++)
				{
					_field[i, j] = new Cell();
				}
			}
			_mines = mines;
			_closedCells = widthField * heightField; //кол-во закрытых клеток
			for (int i = 0; i < mines; i++) 
			{
				int x = _random.Next(widthField);
				int y = _random.Next(heightField);
				if (_field[x,y].IsMine) //если в этом месте уже есть мина необходимо найти новые координаты
					i--;
				else
				{
					_field[x, y].IsMine = true; //если мины еще нет в клетке то ставим её туда

					for (int width = -1; width < 2; width++) //при установке мины увеличиваем значение счётчика мин для всех соседних полей
					{
						for (int height = -1; height < 2; height++)
						{
							if (IsCellInField(x + width, y + height, widthField, heightField))
							{
								_field[x + width, y + height].CountAround += 1;
							}
						}
					}
				}
			}

		}

		public void ShowGame(GL gl, int widthField, int heightField)
		{
			_shader.Use();

			Matrix4x4 transform = Matrix4x4.Identity;
			transform = Matrix4x4.CreateScale(2.0f / widthField, 2.0f / heightField, 1.0f) * transform;
			transform = Matrix4x4.CreateTranslation(-widthField * 0.5f, -heightField * 0.5f, 0) * transform;
			_shader.SetUniform("uTransform", transform);

			for (int j = 0; j < heightField; j++)
			{
				for (int i = 0; i < widthField; i++)
				{
					Matrix4x4 modelMatrix = Matrix4x4.Identity;
					modelMatrix *= Matrix4x4.CreateTranslation(i, j, 0);
					_shader.SetUniform("uOffset", new Vector2(i, j));			

					if (_field[i, j].IsOpen) // если клетка открыта
					{
						_openedCell.Render();
						if (_field[i, j].IsMine)  //если мина на этой клетке 
						{
							_mine.Render();      //отрисовываем мину
						}
						else if (_field[i, j].CountAround > 0) //отрисовываем цифры сообщающие о кол-ве мин
						{
							_count.CountAround = _field[i, j].CountAround;
							_count.Render();
						}
					}
					else //если клетка закрыта
					{
						_closedCell.Render();
						if (_field[i, j].IsFlag)
						{
							_flag.Render();
						}
					}
				}
			}


		}

		public bool IsCellInField(int x, int y, int widthField, int heightField)
		{
			return (x >= 0) && (y >= 0) && (x < widthField) && (y < heightField);
		}

		/// <summary>
		/// Открывает клетки начиная с указанной позиции.
		/// Если клетка пустая (CountAround == 0), рекурсивно открывает соседние клетки через очередь.
		/// </summary>
		/// <param name="startX">Координата X стартовой клетки</param>
		/// <param name="startY">Координата Y стартовой клетки</param>
		/// <param name="width">Ширина игрового поля</param>
		/// <param name="height">Высота игрового поля</param>
		public void OpenFields(int startX, int startY, int width, int height)
		{
			// Проверка: если клетка за пределами поля или уже открыта - ничего не делаем
			if (!IsCellInField(startX, startY, width, height) || _field[startX, startY].IsOpen)
				return;

			// Создаем очередь для хранения координат клеток, которые нужно обработать
			// Используем кортежи (x, y) для удобства хранения координат
			Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
			queue.Enqueue((startX, startY));// Добавляем стартовую клетку в очередь

			// Пока очередь не пуста, обрабатываем клетки	
			while (queue.Count > 0)
			{
				// Извлекаем следующую клетку из очереди
				var (x, y) = queue.Dequeue();

				// Проверка: если клетка за пределами поля или уже открыта - пропускаем её
				if (!IsCellInField(x, y, width, height) || _field[x, y].IsOpen)
					continue;

				// Открываем текущую клетку
				_field[x, y].IsOpen = true;
				_closedCells--;// Уменьшаем счетчик закрытых клеток

				// Проверка: если текущая клетка содержит мину
				if (_field[x, y].IsMine)
				{
					_isFailed = true;
					OpenAllCells(width, height);// Открываем все клетки поля
					return;
				}

				// Если вокруг текущей клетки нет мин (CountAround == 0)
				// нужно открыть все соседние клетки
				if (_field[x, y].CountAround == 0)
				{
					// Перебираем все соседние клетки по горизонтали и вертикали
					// dx и dy изменяются от -1 до 1, что дает 8 направлений + центр
					for (int dx = -1; dx <= 1; dx++)
					{
						for (int dy = -1; dy <= 1; dy++)
						{
							// Пропускаем центральную клетку (текущую), так как она уже открыта
							if (dx == 0 && dy == 0) continue;

							// Вычисляем координаты соседней клетки
							int newX = x + dx;
							int newY = y + dy;

							// Если соседняя клетка находится в пределах поля и еще не открыта
							if (IsCellInField(newX, newY, width, height) && !_field[newX, newY].IsOpen)
							{
								// Добавляем её в очередь для последующего открытия
								queue.Enqueue((newX, newY));
							}
						}
					}
				}
			}
		}

		private void OpenAllCells(int width, int height)
		{
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					_field[i, j].IsOpen = true;
				}
			}
		}

		public void Dispose()
		{
			_shader?.Dispose();
			_closedCell?.Dispose();
			_openedCell?.Dispose();
			_mine?.Dispose();
			_flag?.Dispose();
			_count?.Dispose();
		}
	}
}
