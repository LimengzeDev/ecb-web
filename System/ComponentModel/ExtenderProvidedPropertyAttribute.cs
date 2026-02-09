using System;

namespace System.ComponentModel
{
	// Token: 0x02000552 RID: 1362
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ExtenderProvidedPropertyAttribute : Attribute
	{
		// Token: 0x0600333D RID: 13117 RVA: 0x000E32D0 File Offset: 0x000E14D0
		internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider)
		{
			return new ExtenderProvidedPropertyAttribute
			{
				extenderProperty = extenderProperty,
				receiverType = receiverType,
				provider = provider
			};
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x000E3301 File Offset: 0x000E1501
		public PropertyDescriptor ExtenderProperty
		{
			get
			{
				return this.extenderProperty;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x000E3309 File Offset: 0x000E1509
		public IExtenderProvider Provider
		{
			get
			{
				return this.provider;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x000E3311 File Offset: 0x000E1511
		public Type ReceiverType
		{
			get
			{
				return this.receiverType;
			}
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x000E331C File Offset: 0x000E151C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ExtenderProvidedPropertyAttribute extenderProvidedPropertyAttribute = obj as ExtenderProvidedPropertyAttribute;
			return extenderProvidedPropertyAttribute != null && extenderProvidedPropertyAttribute.extenderProperty.Equals(this.extenderProperty) && extenderProvidedPropertyAttribute.provider.Equals(this.provider) && extenderProvidedPropertyAttribute.receiverType.Equals(this.receiverType);
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x000E3372 File Offset: 0x000E1572
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x000E337A File Offset: 0x000E157A
		public override bool IsDefaultAttribute()
		{
			return this.receiverType == null;
		}

		// Token: 0x04002999 RID: 10649
		private PropertyDescriptor extenderProperty;

		// Token: 0x0400299A RID: 10650
		private IExtenderProvider provider;

		// Token: 0x0400299B RID: 10651
		private Type receiverType;
	}
}
