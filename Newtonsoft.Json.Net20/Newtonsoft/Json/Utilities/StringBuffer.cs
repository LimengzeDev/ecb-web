using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000082 RID: 130
	internal class StringBuffer
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00018890 File Offset: 0x00016A90
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x00018898 File Offset: 0x00016A98
		public int Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x000188A4 File Offset: 0x00016AA4
		public StringBuffer()
		{
			this._buffer = StringBuffer._emptyBuffer;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000188B8 File Offset: 0x00016AB8
		public StringBuffer(int initalSize)
		{
			this._buffer = new char[initalSize];
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000188CC File Offset: 0x00016ACC
		public void Append(char value)
		{
			if (this._position == this._buffer.Length)
			{
				this.EnsureSize(1);
			}
			this._buffer[this._position++] = value;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00018910 File Offset: 0x00016B10
		public void Clear()
		{
			this._buffer = StringBuffer._emptyBuffer;
			this._position = 0;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00018924 File Offset: 0x00016B24
		private void EnsureSize(int appendLength)
		{
			char[] array = new char[(this._position + appendLength) * 2];
			Array.Copy(this._buffer, array, this._position);
			this._buffer = array;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00018960 File Offset: 0x00016B60
		public override string ToString()
		{
			return this.ToString(0, this._position);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00018970 File Offset: 0x00016B70
		public string ToString(int start, int length)
		{
			return new string(this._buffer, start, length);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00018980 File Offset: 0x00016B80
		public char[] GetInternalBuffer()
		{
			return this._buffer;
		}

		// Token: 0x040001F8 RID: 504
		private char[] _buffer;

		// Token: 0x040001F9 RID: 505
		private int _position;

		// Token: 0x040001FA RID: 506
		private static readonly char[] _emptyBuffer = new char[0];
	}
}
