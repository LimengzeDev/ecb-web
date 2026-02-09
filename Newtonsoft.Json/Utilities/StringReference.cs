using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C1 RID: 193
	internal struct StringReference
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00022016 File Offset: 0x00020216
		public char[] Chars
		{
			get
			{
				return this._chars;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0002201E File Offset: 0x0002021E
		public int StartIndex
		{
			get
			{
				return this._startIndex;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00022026 File Offset: 0x00020226
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0002202E File Offset: 0x0002022E
		public StringReference(char[] chars, int startIndex, int length)
		{
			this._chars = chars;
			this._startIndex = startIndex;
			this._length = length;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00022045 File Offset: 0x00020245
		public override string ToString()
		{
			return new string(this._chars, this._startIndex, this._length);
		}

		// Token: 0x040002F2 RID: 754
		private readonly char[] _chars;

		// Token: 0x040002F3 RID: 755
		private readonly int _startIndex;

		// Token: 0x040002F4 RID: 756
		private readonly int _length;
	}
}
