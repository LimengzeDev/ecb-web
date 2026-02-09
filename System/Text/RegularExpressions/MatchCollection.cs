using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069C RID: 1692
	[__DynamicallyInvokable]
	[Serializable]
	public class MatchCollection : ICollection, IEnumerable
	{
		// Token: 0x06003F0A RID: 16138 RVA: 0x00106C00 File Offset: 0x00104E00
		internal MatchCollection(Regex regex, string input, int beginning, int length, int startat)
		{
			if (startat < 0 || startat > input.Length)
			{
				throw new ArgumentOutOfRangeException("startat", SR.GetString("BeginIndexNotNegative"));
			}
			this._regex = regex;
			this._input = input;
			this._beginning = beginning;
			this._length = length;
			this._startat = startat;
			this._prevlen = -1;
			this._matches = new ArrayList();
			this._done = false;
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x00106C78 File Offset: 0x00104E78
		internal Match GetMatch(int i)
		{
			if (i < 0)
			{
				return null;
			}
			if (this._matches.Count > i)
			{
				return (Match)this._matches[i];
			}
			if (this._done)
			{
				return null;
			}
			for (;;)
			{
				Match match = this._regex.Run(false, this._prevlen, this._input, this._beginning, this._length, this._startat);
				if (!match.Success)
				{
					break;
				}
				this._matches.Add(match);
				this._prevlen = match._length;
				this._startat = match._textpos;
				if (this._matches.Count > i)
				{
					return match;
				}
			}
			this._done = true;
			return null;
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x00106D25 File Offset: 0x00104F25
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._done)
				{
					return this._matches.Count;
				}
				this.GetMatch(MatchCollection.infinite);
				return this._matches.Count;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x00106D52 File Offset: 0x00104F52
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x00106D55 File Offset: 0x00104F55
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x00106D58 File Offset: 0x00104F58
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000ECA RID: 3786
		[__DynamicallyInvokable]
		public virtual Match this[int i]
		{
			[__DynamicallyInvokable]
			get
			{
				Match match = this.GetMatch(i);
				if (match == null)
				{
					throw new ArgumentOutOfRangeException("i");
				}
				return match;
			}
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x00106D80 File Offset: 0x00104F80
		public void CopyTo(Array array, int arrayIndex)
		{
			if (array != null && array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_RankMultiDimNotSupported"));
			}
			int count = this.Count;
			try
			{
				this._matches.CopyTo(array, arrayIndex);
			}
			catch (ArrayTypeMismatchException innerException)
			{
				throw new ArgumentException(SR.GetString("Arg_InvalidArrayType"), innerException);
			}
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x00106DE4 File Offset: 0x00104FE4
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new MatchEnumerator(this);
		}

		// Token: 0x04002DD9 RID: 11737
		internal Regex _regex;

		// Token: 0x04002DDA RID: 11738
		internal ArrayList _matches;

		// Token: 0x04002DDB RID: 11739
		internal bool _done;

		// Token: 0x04002DDC RID: 11740
		internal string _input;

		// Token: 0x04002DDD RID: 11741
		internal int _beginning;

		// Token: 0x04002DDE RID: 11742
		internal int _length;

		// Token: 0x04002DDF RID: 11743
		internal int _startat;

		// Token: 0x04002DE0 RID: 11744
		internal int _prevlen;

		// Token: 0x04002DE1 RID: 11745
		private static int infinite = int.MaxValue;
	}
}
