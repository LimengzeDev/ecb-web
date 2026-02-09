using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000625 RID: 1573
	public interface IUnvalidatedValueProviderSource : IValueProviderSource
	{
		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06004ECE RID: 20174
		// (set) Token: 0x06004ECF RID: 20175
		bool ValidateInput { get; set; }
	}
}
