using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063F RID: 1599
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	public sealed class ExtensibleModelBinderAttribute : Attribute
	{
		// Token: 0x06004F32 RID: 20274 RVA: 0x001130B4 File Offset: 0x001112B4
		public ExtensibleModelBinderAttribute(Type binderType)
		{
			this.BinderType = binderType;
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06004F33 RID: 20275 RVA: 0x001130C3 File Offset: 0x001112C3
		// (set) Token: 0x06004F34 RID: 20276 RVA: 0x001130CB File Offset: 0x001112CB
		public Type BinderType { get; private set; }

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06004F35 RID: 20277 RVA: 0x001130D4 File Offset: 0x001112D4
		// (set) Token: 0x06004F36 RID: 20278 RVA: 0x001130DC File Offset: 0x001112DC
		public bool SuppressPrefixCheck { get; set; }
	}
}
