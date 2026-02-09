using System;

namespace System.ComponentModel
{
	// Token: 0x0200057F RID: 1407
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class LicenseProviderAttribute : Attribute
	{
		// Token: 0x0600340C RID: 13324 RVA: 0x000E3DF6 File Offset: 0x000E1FF6
		public LicenseProviderAttribute() : this(null)
		{
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x000E3DFF File Offset: 0x000E1FFF
		public LicenseProviderAttribute(string typeName)
		{
			this.licenseProviderName = typeName;
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x000E3E0E File Offset: 0x000E200E
		public LicenseProviderAttribute(Type type)
		{
			this.licenseProviderType = type;
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x000E3E1D File Offset: 0x000E201D
		public Type LicenseProvider
		{
			get
			{
				if (this.licenseProviderType == null && this.licenseProviderName != null)
				{
					this.licenseProviderType = Type.GetType(this.licenseProviderName);
				}
				return this.licenseProviderType;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x000E3E4C File Offset: 0x000E204C
		public override object TypeId
		{
			get
			{
				string fullName = this.licenseProviderName;
				if (fullName == null && this.licenseProviderType != null)
				{
					fullName = this.licenseProviderType.FullName;
				}
				return base.GetType().FullName + fullName;
			}
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000E3E90 File Offset: 0x000E2090
		public override bool Equals(object value)
		{
			if (value is LicenseProviderAttribute && value != null)
			{
				Type licenseProvider = ((LicenseProviderAttribute)value).LicenseProvider;
				if (licenseProvider == this.LicenseProvider)
				{
					return true;
				}
				if (licenseProvider != null && licenseProvider.Equals(this.LicenseProvider))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x000E3EDE File Offset: 0x000E20DE
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040029AD RID: 10669
		public static readonly LicenseProviderAttribute Default = new LicenseProviderAttribute();

		// Token: 0x040029AE RID: 10670
		private Type licenseProviderType;

		// Token: 0x040029AF RID: 10671
		private string licenseProviderName;
	}
}
