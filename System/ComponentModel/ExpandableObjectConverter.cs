using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000550 RID: 1360
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ExpandableObjectConverter : TypeConverter
	{
		// Token: 0x06003330 RID: 13104 RVA: 0x000E30E2 File Offset: 0x000E12E2
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(value, attributes);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000E30EB File Offset: 0x000E12EB
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
