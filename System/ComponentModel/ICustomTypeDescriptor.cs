using System;

namespace System.ComponentModel
{
	// Token: 0x0200055D RID: 1373
	public interface ICustomTypeDescriptor
	{
		// Token: 0x06003382 RID: 13186
		AttributeCollection GetAttributes();

		// Token: 0x06003383 RID: 13187
		string GetClassName();

		// Token: 0x06003384 RID: 13188
		string GetComponentName();

		// Token: 0x06003385 RID: 13189
		TypeConverter GetConverter();

		// Token: 0x06003386 RID: 13190
		EventDescriptor GetDefaultEvent();

		// Token: 0x06003387 RID: 13191
		PropertyDescriptor GetDefaultProperty();

		// Token: 0x06003388 RID: 13192
		object GetEditor(Type editorBaseType);

		// Token: 0x06003389 RID: 13193
		EventDescriptorCollection GetEvents();

		// Token: 0x0600338A RID: 13194
		EventDescriptorCollection GetEvents(Attribute[] attributes);

		// Token: 0x0600338B RID: 13195
		PropertyDescriptorCollection GetProperties();

		// Token: 0x0600338C RID: 13196
		PropertyDescriptorCollection GetProperties(Attribute[] attributes);

		// Token: 0x0600338D RID: 13197
		object GetPropertyOwner(PropertyDescriptor pd);
	}
}
