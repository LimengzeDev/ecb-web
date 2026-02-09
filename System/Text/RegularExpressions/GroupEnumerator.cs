using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000698 RID: 1688
	internal class GroupEnumerator : IEnumerator
	{
		// Token: 0x06003EC8 RID: 16072 RVA: 0x00104DA4 File Offset: 0x00102FA4
		internal GroupEnumerator(GroupCollection rgc)
		{
			this._curindex = -1;
			this._rgc = rgc;
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x00104DBC File Offset: 0x00102FBC
		public bool MoveNext()
		{
			int count = this._rgc.Count;
			if (this._curindex >= count)
			{
				return false;
			}
			this._curindex++;
			return this._curindex < count;
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06003ECA RID: 16074 RVA: 0x00104DF7 File Offset: 0x00102FF7
		public object Current
		{
			get
			{
				return this.Capture;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x00104DFF File Offset: 0x00102FFF
		public Capture Capture
		{
			get
			{
				if (this._curindex < 0 || this._curindex >= this._rgc.Count)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._rgc[this._curindex];
			}
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x00104E3E File Offset: 0x0010303E
		public void Reset()
		{
			this._curindex = -1;
		}

		// Token: 0x04002DBF RID: 11711
		internal GroupCollection _rgc;

		// Token: 0x04002DC0 RID: 11712
		internal int _curindex;
	}
}
