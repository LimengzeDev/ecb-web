using System;
using System.Collections.ObjectModel;

namespace System.Web.ModelBinding
{
	// Token: 0x02000658 RID: 1624
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		// Token: 0x06004FC7 RID: 20423 RVA: 0x00114846 File Offset: 0x00112A46
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		// Token: 0x06004FC8 RID: 20424 RVA: 0x00114854 File Offset: 0x00112A54
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
