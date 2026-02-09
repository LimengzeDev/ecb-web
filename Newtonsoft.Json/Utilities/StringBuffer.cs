using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000D2 RID: 210
	internal class StringBuffer
	{
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00023ADC File Offset: 0x00021CDC
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x00023AE4 File Offset: 0x00021CE4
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

		// Token: 0x060009AE RID: 2478 RVA: 0x00023AED File Offset: 0x00021CED
		public StringBuffer()
		{
			this._buffer = StringBuffer.EmptyBuffer;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00023B00 File Offset: 0x00021D00
		public StringBuffer(int initalSize)
		{
			this._buffer = new char[initalSize];
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00023B14 File Offset: 0x00021D14
		public void Append(char value)
		{
			if (this._position == this._buffer.Length)
			{
				this.EnsureSize(1);
			}
			this._buffer[this._position++] = value;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00023B51 File Offset: 0x00021D51
		public void Append(char[] buffer, int startIndex, int count)
		{
			if (this._position + count >= this._buffer.Length)
			{
				this.EnsureSize(count);
			}
			Array.Copy(buffer, startIndex, this._buffer, this._position, count);
			this._position += count;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00023B8E File Offset: 0x00021D8E
		public void Clear()
		{
			this._buffer = StringBuffer.EmptyBuffer;
			this._position = 0;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00023BA4 File Offset: 0x00021DA4
		private void EnsureSize(int appendLength)
		{
			char[] array = new char[(this._position + appendLength) * 2];
			Array.Copy(this._buffer, array, this._position);
			this._buffer = array;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00023BDA File Offset: 0x00021DDA
		public override string ToString()
		{
			return this.ToString(0, this._position);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00023BE9 File Offset: 0x00021DE9
		public string ToString(int start, int length)
		{
			return new string(this._buffer, start, length);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00023BF8 File Offset: 0x00021DF8
		public char[] GetInternalBuffer()
		{
			return this._buffer;
		}

		// Token: 0x04000328 RID: 808
		private char[] _buffer;

		// Token: 0x04000329 RID: 809
		private int _position;

		// Token: 0x0400032A RID: 810
		private static readonly char[] EmptyBuffer = new char[0];
	}
}
