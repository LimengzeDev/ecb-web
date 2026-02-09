using System;

namespace NPOI.Util
{
	// Token: 0x02000307 RID: 775
	public class ByteBuffer
	{
		// Token: 0x06001D20 RID: 7456 RVA: 0x000666AC File Offset: 0x000648AC
		private ByteBuffer(int mark, int pos, int lim, int cap, byte[] buffer, int offset)
		{
			if (cap < 0)
			{
				throw new ArgumentException();
			}
			this.capacity = cap;
			this.Limit = lim;
			this.Position = pos;
			if (mark >= 0)
			{
				if (mark > pos)
				{
					throw new ArgumentException();
				}
				this.mark = mark;
			}
			this.buffer = buffer;
			this.offset = offset;
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x0006670C File Offset: 0x0006490C
		public ByteBuffer(byte[] buffer, int off, int len) : this(-1, off, off + len, buffer.Length, buffer, 0)
		{
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0006671E File Offset: 0x0006491E
		public ByteBuffer(int capacity, int limit) : this(-1, 0, limit, capacity, new byte[capacity], 0)
		{
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00066731 File Offset: 0x00064931
		protected ByteBuffer(byte[] buffer, int mark, int pos, int lim, int cap, int off) : this(mark, pos, lim, cap, buffer, off)
		{
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x00066742 File Offset: 0x00064942
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x0006674A File Offset: 0x0006494A
		public int Position
		{
			get
			{
				return this.position;
			}
			set
			{
				if (value < 0 || value > this.limit)
				{
					throw new ArgumentException();
				}
				this.position = value;
				if (this.mark > this.position)
				{
					this.mark = -1;
				}
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0006677B File Offset: 0x0006497B
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x00066784 File Offset: 0x00064984
		public int Limit
		{
			get
			{
				return this.limit;
			}
			set
			{
				if (value > this.capacity || value < 0)
				{
					throw new ArgumentException();
				}
				this.limit = value;
				if (this.position > this.limit)
				{
					this.position = this.limit;
				}
				if (this.mark > this.limit)
				{
					this.mark = -1;
				}
			}
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x000667DA File Offset: 0x000649DA
		public int Remaining()
		{
			return this.limit - this.position;
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x000667E9 File Offset: 0x000649E9
		public bool HasRemaining()
		{
			return this.position < this.limit;
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x000667F9 File Offset: 0x000649F9
		public static ByteBuffer CreateBuffer(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentException();
			}
			return new ByteBuffer(capacity, capacity);
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x0006680C File Offset: 0x00064A0C
		public static ByteBuffer CreateBuffer(byte[] buffer, int offset, int length)
		{
			ByteBuffer result;
			try
			{
				result = new ByteBuffer(buffer, offset, length);
			}
			catch (ArgumentException)
			{
				throw new IndexOutOfRangeException();
			}
			return result;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0006683C File Offset: 0x00064A3C
		public static ByteBuffer CreateBuffer(byte[] buffer)
		{
			return ByteBuffer.CreateBuffer(buffer, 0, buffer.Length);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00066848 File Offset: 0x00064A48
		public ByteBuffer Slice()
		{
			return new ByteBuffer(this.buffer, -1, 0, this.Remain, this.Remain, this.Position + this.offset);
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x00066870 File Offset: 0x00064A70
		public ByteBuffer Duplicate()
		{
			return null;
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x00066874 File Offset: 0x00064A74
		protected int NextGetIndex()
		{
			if (this.position >= this.limit)
			{
				throw new IndexOutOfRangeException();
			}
			return this.position++;
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000668A8 File Offset: 0x00064AA8
		protected int NextGetIndex(int nb)
		{
			if (this.limit - this.position < nb)
			{
				throw new IndexOutOfRangeException();
			}
			int result = this.position;
			this.position += nb;
			return result;
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000668E1 File Offset: 0x00064AE1
		protected int NextPutIndex()
		{
			return this.NextGetIndex();
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x000668E9 File Offset: 0x00064AE9
		protected int NextPutIndex(int nb)
		{
			return this.NextGetIndex(nb);
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x000668F2 File Offset: 0x00064AF2
		protected int Index(int i)
		{
			return i + this.offset;
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x000668FC File Offset: 0x00064AFC
		protected int CheckIndex(int i)
		{
			if (i < 0 || i >= this.limit)
			{
				throw new IndexOutOfRangeException();
			}
			return i;
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x00066912 File Offset: 0x00064B12
		protected int CheckIndex(int i, int nb)
		{
			if (i < 0 || nb > this.limit - i)
			{
				throw new IndexOutOfRangeException();
			}
			return i;
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0006692A File Offset: 0x00064B2A
		public byte Read()
		{
			return this.buffer[this.Index(this.NextGetIndex())];
		}

		// Token: 0x17000877 RID: 2167
		public byte this[int index]
		{
			get
			{
				return this.buffer[this.Index(this.CheckIndex(index))];
			}
			set
			{
				if (index < 0 || index >= this.limit)
				{
					throw new IndexOutOfRangeException();
				}
				this.buffer[this.Index(index)] = value;
			}
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00066979 File Offset: 0x00064B79
		protected void CheckBounds(int off, int len, int size)
		{
			if ((off | len | off + len | size - (off + len)) < 0)
			{
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00066991 File Offset: 0x00064B91
		public ByteBuffer Read(byte[] buf)
		{
			return this.Read(buf, 0, buf.Length);
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000669A0 File Offset: 0x00064BA0
		public ByteBuffer Read(byte[] dst, int offset, int length)
		{
			this.CheckBounds(offset, length, dst.Length);
			if (length > this.Remain)
			{
				throw new ArgumentException();
			}
			Array.Copy(this.buffer, this.Index(this.position), dst, offset, length);
			this.Position += length;
			return this;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000669F0 File Offset: 0x00064BF0
		public ByteBuffer Write(byte x)
		{
			this.buffer[this.Index(this.NextPutIndex())] = x;
			return this;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00066A08 File Offset: 0x00064C08
		public ByteBuffer Write(byte[] src, int offset, int length)
		{
			this.CheckBounds(offset, length, src.Length);
			if (length > this.Remain)
			{
				throw new IndexOutOfRangeException();
			}
			Array.Copy(src, offset, this.buffer, this.Index(this.Position), length);
			this.Position += length;
			return this;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00066A58 File Offset: 0x00064C58
		public ByteBuffer Write(ByteBuffer src)
		{
			if (src == this)
			{
				throw new ArgumentException();
			}
			int remain = src.Remain;
			if (remain > this.Remain)
			{
				throw new IndexOutOfRangeException();
			}
			for (int i = 0; i < remain; i++)
			{
				this.Write(src.Read());
			}
			return this;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00066A9F File Offset: 0x00064C9F
		public ByteBuffer Write(byte[] data)
		{
			return this.Write(data, 0, data.Length);
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x00066AAC File Offset: 0x00064CAC
		public int Remain
		{
			get
			{
				return this.limit - this.position;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x00066ABB File Offset: 0x00064CBB
		public byte[] Buffer
		{
			get
			{
				return this.buffer;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x00066AC3 File Offset: 0x00064CC3
		public int Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x00066ACB File Offset: 0x00064CCB
		public bool HasBuffer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x00066ACE File Offset: 0x00064CCE
		public int Length
		{
			get
			{
				return this.capacity;
			}
		}

		// Token: 0x0400108B RID: 4235
		private byte[] buffer;

		// Token: 0x0400108C RID: 4236
		private int mark = -1;

		// Token: 0x0400108D RID: 4237
		private int position;

		// Token: 0x0400108E RID: 4238
		private int limit;

		// Token: 0x0400108F RID: 4239
		private int capacity;

		// Token: 0x04001090 RID: 4240
		private int offset;
	}
}
