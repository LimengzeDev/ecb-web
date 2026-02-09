using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200048A RID: 1162
	public class ObjectDataSourceMethodEventArgs : CancelEventArgs
	{
		// Token: 0x060039A7 RID: 14759 RVA: 0x000BABDA File Offset: 0x000B8DDA
		public ObjectDataSourceMethodEventArgs(IOrderedDictionary inputParameters)
		{
			this._inputParameters = inputParameters;
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x000BABE9 File Offset: 0x000B8DE9
		public IOrderedDictionary InputParameters
		{
			get
			{
				return this._inputParameters;
			}
		}

		// Token: 0x040022B9 RID: 8889
		private IOrderedDictionary _inputParameters;
	}
}
