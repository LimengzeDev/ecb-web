using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200068C RID: 1676
	[Serializable]
	internal class CaptureEnumerator : IEnumerator
	{
		// Token: 0x06003DEC RID: 15852 RVA: 0x000FD2CF File Offset: 0x000FB4CF
		internal CaptureEnumerator(CaptureCollection rcc)
		{
			this._curindex = -1;
			this._rcc = rcc;
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x000FD2E8 File Offset: 0x000FB4E8
		public bool MoveNext()
		{
			int count = this._rcc.Count;
			if (this._curindex >= count)
			{
				return false;
			}
			this._curindex++;
			return this._curindex < count;
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06003DEE RID: 15854 RVA: 0x000FD323 File Offset: 0x000FB523
		public object Current
		{
			get
			{
				return this.Capture;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003DEF RID: 15855 RVA: 0x000FD32B File Offset: 0x000FB52B
		public Capture Capture
		{
			get
			{
				if (this._curindex < 0 || this._curindex >= this._rcc.Count)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._rcc[this._curindex];
			}
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x000FD36A File Offset: 0x000FB56A
		public void Reset()
		{
			this._curindex = -1;
		}

		// Token: 0x04002CE1 RID: 11489
		internal CaptureCollection _rcc;

		// Token: 0x04002CE2 RID: 11490
		internal int _curindex;
	}
}
