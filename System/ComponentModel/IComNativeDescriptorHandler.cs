using System;

namespace System.ComponentModel
{
	// Token: 0x0200055A RID: 1370
	[Obsolete("This interface has been deprecated. Add a TypeDescriptionProvider to handle type TypeDescriptor.ComObjectType instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IComNativeDescriptorHandler
	{
		// Token: 0x0600336E RID: 13166
		AttributeCollection GetAttributes(object component);

		// Token: 0x0600336F RID: 13167
		string GetClassName(object component);

		// Token: 0x06003370 RID: 13168
		TypeConverter GetConverter(object component);

		// Token: 0x06003371 RID: 13169
		EventDescriptor GetDefaultEvent(object component);

		// Token: 0x06003372 RID: 13170
		PropertyDescriptor GetDefaultProperty(object component);

		// Token: 0x06003373 RID: 13171
		object GetEditor(object component, Type baseEditorType);

		// Token: 0x06003374 RID: 13172
		string GetName(object component);

		// Token: 0x06003375 RID: 13173
		EventDescriptorCollection GetEvents(object component);

		// Token: 0x06003376 RID: 13174
		EventDescriptorCollection GetEvents(object component, Attribute[] attributes);

		// Token: 0x06003377 RID: 13175
		PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes);

		// Token: 0x06003378 RID: 13176
		object GetPropertyValue(object component, string propertyName, ref bool success);

		// Token: 0x06003379 RID: 13177
		object GetPropertyValue(object component, int dispid, ref bool success);
	}
}
