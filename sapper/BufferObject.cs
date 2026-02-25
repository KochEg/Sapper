using Silk.NET.OpenGL;

namespace sapper
{
	internal class BufferObject<TDataType> : IDisposable where TDataType : unmanaged
	{
		private uint _handle;
		private BufferTargetARB _bufferType;
		private GL _gl;

		public unsafe BufferObject(GL gl, Span<TDataType> data, BufferTargetARB bufferType)
		{
			_gl = gl;
			_bufferType = bufferType;

			_handle = _gl.GenBuffer();
			Bind();
			fixed (void* d = data)
			{
				_gl.BufferData(bufferType, (nuint)(data.Length * sizeof(TDataType)), d, BufferUsageARB.StaticDraw);
			}
		}

		public void Bind()
		{
			_gl.BindBuffer(_bufferType, _handle);
		}

		public unsafe void UpdateBuffer(float[] vertices)
		{
			Bind();
			fixed (float* ptr = vertices)
			{
				_gl.BufferSubData(BufferTargetARB.ArrayBuffer, 0, (nuint)(vertices.Length * sizeof(float)), (void*)ptr);
			}
		}

		public void Dispose()
		{
			_gl.DeleteBuffer(_handle);
		}
	}
}
