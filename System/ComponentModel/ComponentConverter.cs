using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200052B RID: 1323
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ComponentConverter : ReferenceConverter
	{
		// Token: 0x0600320E RID: 12814 RVA: 0x000E00FA File Offset: 0x000DE2FA
		public ComponentConverter(Type type) : base(type)
		{
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x000E0103 File Offset: 0x000DE303
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(value, attributes);
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x000E010C File Offset: 0x000DE30C
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
