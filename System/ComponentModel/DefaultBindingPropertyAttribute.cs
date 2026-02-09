using System;

namespace System.ComponentModel
{
	// Token: 0x02000539 RID: 1337
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DefaultBindingPropertyAttribute : Attribute
	{
		// Token: 0x0600326B RID: 12907 RVA: 0x000E186D File Offset: 0x000DFA6D
		public DefaultBindingPropertyAttribute()
		{
			this.name = null;
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x000E187C File Offset: 0x000DFA7C
		public DefaultBindingPropertyAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000E188B File Offset: 0x000DFA8B
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x000E1894 File Offset: 0x000DFA94
		public override bool Equals(object obj)
		{
			DefaultBindingPropertyAttribute defaultBindingPropertyAttribute = obj as DefaultBindingPropertyAttribute;
			return defaultBindingPropertyAttribute != null && defaultBindingPropertyAttribute.Name == this.name;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x000E18BE File Offset: 0x000DFABE
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400295B RID: 10587
		private readonly string name;

		// Token: 0x0400295C RID: 10588
		public static readonly DefaultBindingPropertyAttribute Default = new DefaultBindingPropertyAttribute();
	}
}
