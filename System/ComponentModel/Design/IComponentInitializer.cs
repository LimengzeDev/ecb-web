using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E3 RID: 1507
	public interface IComponentInitializer
	{
		// Token: 0x060037DA RID: 14298
		void InitializeExistingComponent(IDictionary defaultValues);

		// Token: 0x060037DB RID: 14299
		void InitializeNewComponent(IDictionary defaultValues);
	}
}
