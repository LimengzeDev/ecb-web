using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066A RID: 1642
	internal static class TypeDescriptorHelper
	{
		// Token: 0x06005050 RID: 20560 RVA: 0x00115376 File Offset: 0x00113576
		public static ICustomTypeDescriptor Get(Type type)
		{
			return new AssociatedMetadataTypeTypeDescriptionProvider(type).GetTypeDescriptor(type);
		}
	}
}
