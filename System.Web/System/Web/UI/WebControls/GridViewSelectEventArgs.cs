using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000425 RID: 1061
	public class GridViewSelectEventArgs : CancelEventArgs
	{
		// Token: 0x060033AF RID: 13231 RVA: 0x000A8F6C File Offset: 0x000A716C
		public GridViewSelectEventArgs(int newSelectedIndex)
		{
			this._newSelectedIndex = newSelectedIndex;
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060033B0 RID: 13232 RVA: 0x000A8F7B File Offset: 0x000A717B
		// (set) Token: 0x060033B1 RID: 13233 RVA: 0x000A8F83 File Offset: 0x000A7183
		public int NewSelectedIndex
		{
			get
			{
				return this._newSelectedIndex;
			}
			set
			{
				this._newSelectedIndex = value;
			}
		}

		// Token: 0x04002171 RID: 8561
		private int _newSelectedIndex;
	}
}
