using Silk.NET.OpenGL;

namespace sapper
{
	internal class Count : DrawedElement
	{
		
		private int _lineCount; // счетчик реально нарисованных линий
		public int CountAround { get; set; }
		public Count(GL gl)
		{
			_gl = gl;
			InitializeGeometry();
		}

		protected override void InitializeGeometry()
		{
			InitializeVertices();
			_vbo = new BufferObject<float>(_gl, vertices, BufferTargetARB.ArrayBuffer);
			_vao = new VertexArrayObject<float, uint>(_gl, _vbo);
			SetVertexAttributes();
		}

		protected override void SetVertexAttributes()
		{
			_vao.Bind();

			// Позиция (location = 0)
			_vao.VertexAttributePointer(
				index: 0,
				count: 2,
				type: VertexAttribPointerType.Float,
				vertexSize: 5,
				offSet: 0
			);

			// Цвет (location = 1)
			_vao.VertexAttributePointer(
				index: 1,
				count: 3,
				type: VertexAttribPointerType.Float,
				vertexSize: 5,
				offSet: 2
			);
		}

		// Добавляем линию в буфер, а не перезаписываем
		private void AddLine(float x1, float y1, float x2, float y2)
		{
			if (_lineCount >= 7) return; // защита от переполнения

			int offset = _lineCount * 2 * 5; // смещение для текущей линии

			// Первая вершина
			vertices[offset] = x1;
			vertices[offset + 1] = y1;
			vertices[offset + 2] = 1.0f; // R
			vertices[offset + 3] = 1.0f; // G
			vertices[offset + 4] = 0.0f; // B

			// Вторая вершина
			vertices[offset + 5] = x2;
			vertices[offset + 6] = y2;
			vertices[offset + 7] = 1.0f; // R
			vertices[offset + 8] = 1.0f; // G
			vertices[offset + 9] = 0.0f; // B

			_lineCount++;
		}

		private void ShowCount(int count)
		{
			_lineCount = 0; // начинаем с нуля

			// Горизонтальные линии (3 линии)
			if ((count != 1) && (count != 4))
				AddLine(0.3f, 0.85f, 0.7f, 0.85f); // верхняя

			if ((count != 0) && (count != 1) && (count != 7))
				AddLine(0.3f, 0.5f, 0.7f, 0.5f);   // средняя

			if ((count != 1) && (count != 4) && (count != 7))
				AddLine(0.3f, 0.15f, 0.7f, 0.15f); // нижняя

			// Вертикальные линии (4 линии)
			if ((count != 5) && (count != 6))
				AddLine(0.7f, 0.5f, 0.7f, 0.85f);  // правая верхняя

			if ((count != 2))
				AddLine(0.7f, 0.5f, 0.7f, 0.15f);  // правая нижняя

			if ((count != 1) && (count != 2) && (count != 3) && (count != 7))
				AddLine(0.3f, 0.5f, 0.3f, 0.85f);  // левая верхняя

			if ((count == 0) || (count == 2) || (count == 6) || (count == 8))
				AddLine(0.3f, 0.5f, 0.3f, 0.15f);  // левая нижняя
		}

		protected override void InitializeVertices()
		{
			// Буфер для 7 линий (максимум для цифры)
			// 7 линий * 2 вершины * 5 компонентов = 70 float
			vertices = new float[7 * 2 * 5];
		}

		public override void Render()
		{
			ShowCount(CountAround);
			_vbo.UpdateBuffer(vertices);
			_vao.Bind();

			// Рисуем линию 
			for (int i = 0; i < _lineCount; i++)
			{
				// Каждая линия - 2 вершины, начинается с индекса i * 2
				_gl.DrawArrays(PrimitiveType.Lines, i * 2, 2);
			}
		}

		public override void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
		}
	}
}
