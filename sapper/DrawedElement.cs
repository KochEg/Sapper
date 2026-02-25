using Silk.NET.OpenGL;

namespace sapper
{
	internal abstract class DrawedElement : IDisposable
	{
		protected GL _gl;
		protected BufferObject<float> _vbo;
		protected BufferObject<uint> _ebo;
		protected VertexArrayObject<float, uint> _vao;
		protected float[] vertices;

		protected abstract void InitializeVertices();
		protected abstract unsafe void InitializeGeometry();
		public abstract void Render();
		protected abstract void SetVertexAttributes();
		public abstract void Dispose();
	}
}
