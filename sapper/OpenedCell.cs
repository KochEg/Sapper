using Silk.NET.OpenGL;

namespace sapper
{
	internal class OpenedCell : DrawedElement
	{
		private uint _indexCount;
		// Индексы для двух треугольников (образуют квадрат)
		private uint[] indices = new uint[]
		{
				0, 1, 2,  // первый треугольник
				2, 3, 0   // второй треугольник
		};

		public OpenedCell(GL gl)
		{
			_gl = gl;
			InitializeGeometry();
		}

		protected override unsafe void InitializeGeometry()
		{
			InitializeVertices();
			_indexCount = (uint)indices.Length;

			// Создаем буферы
			_vbo = new BufferObject<float>(_gl, vertices, BufferTargetARB.ArrayBuffer);
			_ebo = new BufferObject<uint>(_gl, indices, BufferTargetARB.ElementArrayBuffer);
			_vao = new VertexArrayObject<float, uint>(_gl, _vbo, _ebo);
			SetVertexAttributes();
		}
		protected override void SetVertexAttributes()
		{
			// Настраиваем атрибуты вершин
			_vao.Bind();

			// Позиция (location = 0 в шейдере)
			_vao.VertexAttributePointer(
				index: 0,
				count: 2,
				type: VertexAttribPointerType.Float,
				vertexSize: 5,
				offSet: 0
			);

			// Позиция (location = 1 в шейдере)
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
				// Левый нижний     цвет 
				0.0f, 0.0f,         0.3f, 0.7f, 0.3f,
				// Правый нижний    цвет 
				1.0f, 0.0f,         0.3f, 0.7f, 0.3f,
				// Правый верхний   цвет 
				1.0f, 1.0f,         0.3f, 0.6f, 0.3f,
				// Левый верхний    цвет 
				0.0f, 1.0f,         0.3f, 0.5f, 0.3f,
			};
		}
		public override unsafe void Render()
		{
			_vao.Bind();
			_gl.DrawElements(PrimitiveType.Triangles, _indexCount, DrawElementsType.UnsignedInt, (void*)0);
		}

		public override void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
			_ebo?.Dispose();
		}
	}
}
