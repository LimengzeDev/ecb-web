using System;

namespace System.ComponentModel
{
	// Token: 0x0200053A RID: 1338
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultEventAttribute : Attribute
	{
		// Token: 0x06003271 RID: 12913 RVA: 0x000E18D2 File Offset: 0x000DFAD2
		public DefaultEventAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x000E18E1 File Offset: 0x000DFAE1
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x000E18EC File Offset: 0x000DFAEC
		public override bool Equals(object obj)
		{
			DefaultEventAttribute defaultEventAttribute = obj as DefaultEventAttribute;
			return defaultEventAttribute != null && defaultEventAttribute.Name == this.name;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x000E1916 File Offset: 0x000DFB16
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400295D RID: 10589
		private readonly string name;

		// Token: 0x0400295E RID: 10590
		public static readonly DefaultEventAttribute Default = new DefaultEventAttribute(null);
	}
}
