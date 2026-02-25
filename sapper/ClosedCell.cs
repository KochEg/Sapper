using Silk.NET.OpenGL;
using System.Collections.Generic;

namespace sapper
{
	internal class ClosedCell : DrawedElement
	{
		private uint _indexCount;
		// Индексы для двух треугольников (образуют квадрат)
		private uint[] indices = new uint[]
		{
			0, 1, 2,  // первый треугольник
			2, 3, 0   // второй треугольник
		};

		public ClosedCell(GL gl)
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

		public override unsafe void Render()
		{
			_vao.Bind();
			_gl.DrawElements(PrimitiveType.Triangles, _indexCount, DrawElementsType.UnsignedInt, (void*)0);
		}

		protected override void InitializeVertices()
		{
			vertices = new float[]
			{
				// Левый нижний     цвет 0.6
				0.0f, 0.0f,         0.6f, 0.6f, 0.6f,
				// Правый нижний    цвет 0.6
				1.0f, 0.0f,         0.6f, 0.6f, 0.6f,
				// Правый верхний   цвет 0.7
				1.0f, 1.0f,         0.7f, 0.7f, 0.7f,
				// Левый верхний    цвет 0.8
				0.0f, 1.0f,         0.8f, 0.8f, 0.8f,
			};
		}

		public override void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
			_ebo?.Dispose();
		}
	}
}
