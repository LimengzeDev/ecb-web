using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200041D RID: 1053
	public class GridViewEditEventArgs : CancelEventArgs
	{
		// Token: 0x06003385 RID: 13189 RVA: 0x000A8DE6 File Offset: 0x000A6FE6
		public GridViewEditEventArgs(int newEditIndex)
		{
			this._newEditIndex = newEditIndex;
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x000A8DF5 File Offset: 0x000A6FF5
		// (set) Token: 0x06003387 RID: 13191 RVA: 0x000A8DFD File Offset: 0x000A6FFD
		public int NewEditIndex
		{
			get
			{
				return this._newEditIndex;
			}
			set
			{
				this._newEditIndex = value;
			}
		}

		// Token: 0x04002168 RID: 8552
		private int _newEditIndex;
	}
}
