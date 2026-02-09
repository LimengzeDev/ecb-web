using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00010767 File Offset: 0x0000E967
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00010775 File Offset: 0x0000E975
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
