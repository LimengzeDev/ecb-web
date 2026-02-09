using System;

namespace System.ComponentModel
{
	// Token: 0x02000579 RID: 1401
	public interface ITypedList
	{
		// Token: 0x060033E4 RID: 13284
		string GetListName(PropertyDescriptor[] listAccessors);

		// Token: 0x060033E5 RID: 13285
		PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors);
	}
}
