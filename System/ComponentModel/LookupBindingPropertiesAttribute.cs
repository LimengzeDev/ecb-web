using System;

namespace System.ComponentModel
{
	// Token: 0x0200058A RID: 1418
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class LookupBindingPropertiesAttribute : Attribute
	{
		// Token: 0x0600344A RID: 13386 RVA: 0x000E4331 File Offset: 0x000E2531
		public LookupBindingPropertiesAttribute()
		{
			this.dataSource = null;
			this.displayMember = null;
			this.valueMember = null;
			this.lookupMember = null;
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x000E4355 File Offset: 0x000E2555
		public LookupBindingPropertiesAttribute(string dataSource, string displayMember, string valueMember, string lookupMember)
		{
			this.dataSource = dataSource;
			this.displayMember = displayMember;
			this.valueMember = valueMember;
			this.lookupMember = lookupMember;
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x0600344C RID: 13388 RVA: 0x000E437A File Offset: 0x000E257A
		public string DataSource
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x000E4382 File Offset: 0x000E2582
		public string DisplayMember
		{
			get
			{
				return this.displayMember;
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x0600344E RID: 13390 RVA: 0x000E438A File Offset: 0x000E258A
		public string ValueMember
		{
			get
			{
				return this.valueMember;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600344F RID: 13391 RVA: 0x000E4392 File Offset: 0x000E2592
		public string LookupMember
		{
			get
			{
				return this.lookupMember;
			}
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x000E439C File Offset: 0x000E259C
		public override bool Equals(object obj)
		{
			LookupBindingPropertiesAttribute lookupBindingPropertiesAttribute = obj as LookupBindingPropertiesAttribute;
			return lookupBindingPropertiesAttribute != null && lookupBindingPropertiesAttribute.DataSource == this.dataSource && lookupBindingPropertiesAttribute.displayMember == this.displayMember && lookupBindingPropertiesAttribute.valueMember == this.valueMember && lookupBindingPropertiesAttribute.lookupMember == this.lookupMember;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x000E43FF File Offset: 0x000E25FF
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040029CF RID: 10703
		private readonly string dataSource;

		// Token: 0x040029D0 RID: 10704
		private readonly string displayMember;

		// Token: 0x040029D1 RID: 10705
		private readonly string valueMember;

		// Token: 0x040029D2 RID: 10706
		private readonly string lookupMember;

		// Token: 0x040029D3 RID: 10707
		public static readonly LookupBindingPropertiesAttribute Default = new LookupBindingPropertiesAttribute();
	}
}
