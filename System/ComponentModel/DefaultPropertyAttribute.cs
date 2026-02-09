using System;

namespace System.ComponentModel
{
	// Token: 0x0200053B RID: 1339
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultPropertyAttribute : Attribute
	{
		// Token: 0x06003276 RID: 12918 RVA: 0x000E192B File Offset: 0x000DFB2B
		public DefaultPropertyAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x000E193A File Offset: 0x000DFB3A
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000E1944 File Offset: 0x000DFB44
		public override bool Equals(object obj)
		{
			DefaultPropertyAttribute defaultPropertyAttribute = obj as DefaultPropertyAttribute;
			return defaultPropertyAttribute != null && defaultPropertyAttribute.Name == this.name;
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x000E196E File Offset: 0x000DFB6E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400295F RID: 10591
		private readonly string name;

		// Token: 0x04002960 RID: 10592
		public static readonly DefaultPropertyAttribute Default = new DefaultPropertyAttribute(null);
	}
}
