using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200068A RID: 1674
	[__DynamicallyInvokable]
	[Serializable]
	public class Capture
	{
		// Token: 0x06003DDB RID: 15835 RVA: 0x000FD104 File Offset: 0x000FB304
		internal Capture(string text, int i, int l)
		{
			this._text = text;
			this._index = i;
			this._length = l;
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x000FD121 File Offset: 0x000FB321
		[__DynamicallyInvokable]
		public int Index
		{
			[__DynamicallyInvokable]
			get
			{
				return this._index;
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003DDD RID: 15837 RVA: 0x000FD129 File Offset: 0x000FB329
		[__DynamicallyInvokable]
		public int Length
		{
			[__DynamicallyInvokable]
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x000FD131 File Offset: 0x000FB331
		[__DynamicallyInvokable]
		public string Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._text.Substring(this._index, this._length);
			}
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x000FD14A File Offset: 0x000FB34A
		[__DynamicallyInvokable]
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x000FD152 File Offset: 0x000FB352
		internal string GetOriginalString()
		{
			return this._text;
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x000FD15A File Offset: 0x000FB35A
		internal string GetLeftSubstring()
		{
			return this._text.Substring(0, this._index);
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x000FD16E File Offset: 0x000FB36E
		internal string GetRightSubstring()
		{
			return this._text.Substring(this._index + this._length, this._text.Length - this._index - this._length);
		}

		// Token: 0x04002CDB RID: 11483
		internal string _text;

		// Token: 0x04002CDC RID: 11484
		internal int _index;

		// Token: 0x04002CDD RID: 11485
		internal int _length;
	}
}
