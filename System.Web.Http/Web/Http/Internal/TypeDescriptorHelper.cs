using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security;

namespace System.Web.Http.Internal
{
	// Token: 0x020000A1 RID: 161
	[SecuritySafeCritical]
	internal static class TypeDescriptorHelper
	{
		// Token: 0x0600039B RID: 923 RVA: 0x0000E9DE File Offset: 0x0000CBDE
		internal static ICustomTypeDescriptor Get(Type type)
		{
			return new AssociatedMetadataTypeTypeDescriptionProvider(type).GetTypeDescriptor(type);
		}
	}
}
