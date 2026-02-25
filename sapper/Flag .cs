using Silk.NET.OpenGL;

namespace sapper
{
	internal class Flag : DrawedElement
	{
		private uint _triangleCount;
		private uint _lineCount;

		public Flag(GL gl)
		{
			_gl = gl;
			InitializeGeometry();
		}

		protected override unsafe void InitializeGeometry()
		{
			InitializeVertices();

			_triangleCount = 3;
			_lineCount = 2;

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

		protected override void InitializeVertices()
		{
			vertices = new float[]
			{
				// Треугольник (3 вершины)
				0.25f, 0.75f,     1.0f, 0.0f, 0.0f,
				0.85f, 0.50f,     1.0f, 0.0f, 0.0f,
				0.25f, 0.25f,     1.0f, 0.0f, 0.0f,
            
				// Линия (2 вершины)
				0.25f, 0.75f,     0.0f, 0.0f, 0.0f,
				0.25f, 0.00f,     0.0f, 0.0f, 0.0f
			};
		}

		public override void Render()
		{
			_vao.Bind();

			// Рисуем треугольник (первые 3 вершины)
			_gl.DrawArrays(PrimitiveType.Triangles, 0, _triangleCount);

			// Рисуем линию (следующие 2 вершины, начиная с индекса 3)
			_gl.DrawArrays(PrimitiveType.Lines, (int)_triangleCount, _lineCount);
		}

		public override void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
		}
	}
}
