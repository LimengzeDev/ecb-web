using System;

namespace System.ComponentModel
{
	// Token: 0x020005BB RID: 1467
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public sealed class InheritanceAttribute : Attribute
	{
		// Token: 0x06003705 RID: 14085 RVA: 0x000EEF2C File Offset: 0x000ED12C
		public InheritanceAttribute()
		{
			this.inheritanceLevel = InheritanceAttribute.Default.inheritanceLevel;
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x000EEF44 File Offset: 0x000ED144
		public InheritanceAttribute(InheritanceLevel inheritanceLevel)
		{
			this.inheritanceLevel = inheritanceLevel;
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06003707 RID: 14087 RVA: 0x000EEF53 File Offset: 0x000ED153
		public InheritanceLevel InheritanceLevel
		{
			get
			{
				return this.inheritanceLevel;
			}
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x000EEF5C File Offset: 0x000ED15C
		public override bool Equals(object value)
		{
			if (value == this)
			{
				return true;
			}
			if (!(value is InheritanceAttribute))
			{
				return false;
			}
			InheritanceLevel inheritanceLevel = ((InheritanceAttribute)value).InheritanceLevel;
			return inheritanceLevel == this.inheritanceLevel;
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x000EEF8E File Offset: 0x000ED18E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x000EEF96 File Offset: 0x000ED196
		public override bool IsDefaultAttribute()
		{
			return this.Equals(InheritanceAttribute.Default);
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x000EEFA3 File Offset: 0x000ED1A3
		public override string ToString()
		{
			return TypeDescriptor.GetConverter(typeof(InheritanceLevel)).ConvertToString(this.InheritanceLevel);
		}

		// Token: 0x04002AA0 RID: 10912
		private readonly InheritanceLevel inheritanceLevel;

		// Token: 0x04002AA1 RID: 10913
		public static readonly InheritanceAttribute Inherited = new InheritanceAttribute(InheritanceLevel.Inherited);

		// Token: 0x04002AA2 RID: 10914
		public static readonly InheritanceAttribute InheritedReadOnly = new InheritanceAttribute(InheritanceLevel.InheritedReadOnly);

		// Token: 0x04002AA3 RID: 10915
		public static readonly InheritanceAttribute NotInherited = new InheritanceAttribute(InheritanceLevel.NotInherited);

		// Token: 0x04002AA4 RID: 10916
		public static readonly InheritanceAttribute Default = InheritanceAttribute.NotInherited;
	}
}
