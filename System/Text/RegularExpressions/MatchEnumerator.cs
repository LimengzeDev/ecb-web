using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069D RID: 1693
	[Serializable]
	internal class MatchEnumerator : IEnumerator
	{
		// Token: 0x06003F14 RID: 16148 RVA: 0x00106DF8 File Offset: 0x00104FF8
		internal MatchEnumerator(MatchCollection matchcoll)
		{
			this._matchcoll = matchcoll;
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00106E08 File Offset: 0x00105008
		public bool MoveNext()
		{
			if (this._done)
			{
				return false;
			}
			this._match = this._matchcoll.GetMatch(this._curindex);
			this._curindex++;
			if (this._match == null)
			{
				this._done = true;
				return false;
			}
			return true;
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x00106E56 File Offset: 0x00105056
		public object Current
		{
			get
			{
				if (this._match == null)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._match;
			}
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x00106E76 File Offset: 0x00105076
		public void Reset()
		{
			this._curindex = 0;
			this._done = false;
			this._match = null;
		}

		// Token: 0x04002DE2 RID: 11746
		internal MatchCollection _matchcoll;

		// Token: 0x04002DE3 RID: 11747
		internal Match _match;

		// Token: 0x04002DE4 RID: 11748
		internal int _curindex;

		// Token: 0x04002DE5 RID: 11749
		internal bool _done;
	}
}
