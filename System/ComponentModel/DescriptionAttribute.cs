using System;

namespace System.ComponentModel
{
	// Token: 0x0200053E RID: 1342
	[AttributeUsage(AttributeTargets.All)]
	public class DescriptionAttribute : Attribute
	{
		// Token: 0x06003295 RID: 12949 RVA: 0x000E1B7B File Offset: 0x000DFD7B
		public DescriptionAttribute() : this(string.Empty)
		{
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x000E1B88 File Offset: 0x000DFD88
		public DescriptionAttribute(string description)
		{
			this.description = description;
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003297 RID: 12951 RVA: 0x000E1B97 File Offset: 0x000DFD97
		public virtual string Description
		{
			get
			{
				return this.DescriptionValue;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x000E1B9F File Offset: 0x000DFD9F
		// (set) Token: 0x06003299 RID: 12953 RVA: 0x000E1BA7 File Offset: 0x000DFDA7
		protected string DescriptionValue
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x000E1BB0 File Offset: 0x000DFDB0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DescriptionAttribute descriptionAttribute = obj as DescriptionAttribute;
			return descriptionAttribute != null && descriptionAttribute.Description == this.Description;
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x000E1BE0 File Offset: 0x000DFDE0
		public override int GetHashCode()
		{
			return this.Description.GetHashCode();
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x000E1BED File Offset: 0x000DFDED
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DescriptionAttribute.Default);
		}

		// Token: 0x04002963 RID: 10595
		public static readonly DescriptionAttribute Default = new DescriptionAttribute();

		// Token: 0x04002964 RID: 10596
		private string description;
	}
}
