using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E6 RID: 1510
	public interface IDesignerFilter
	{
		// Token: 0x060037EA RID: 14314
		void PostFilterAttributes(IDictionary attributes);

		// Token: 0x060037EB RID: 14315
		void PostFilterEvents(IDictionary events);

		// Token: 0x060037EC RID: 14316
		void PostFilterProperties(IDictionary properties);

		// Token: 0x060037ED RID: 14317
		void PreFilterAttributes(IDictionary attributes);

		// Token: 0x060037EE RID: 14318
		void PreFilterEvents(IDictionary events);

		// Token: 0x060037EF RID: 14319
		void PreFilterProperties(IDictionary properties);
	}
}
