using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005C5 RID: 1477
	public abstract class TypeDescriptionProviderService
	{
		// Token: 0x0600373D RID: 14141
		public abstract TypeDescriptionProvider GetProvider(object instance);

		// Token: 0x0600373E RID: 14142
		public abstract TypeDescriptionProvider GetProvider(Type type);
	}
}
