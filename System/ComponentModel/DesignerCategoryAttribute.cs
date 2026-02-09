using System;

namespace System.ComponentModel
{
	// Token: 0x02000540 RID: 1344
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class DesignerCategoryAttribute : Attribute
	{
		// Token: 0x060032A8 RID: 12968 RVA: 0x000E1DAC File Offset: 0x000DFFAC
		public DesignerCategoryAttribute()
		{
			this.category = string.Empty;
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x000E1DBF File Offset: 0x000DFFBF
		public DesignerCategoryAttribute(string category)
		{
			this.category = category;
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x000E1DCE File Offset: 0x000DFFCE
		public string Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x000E1DD6 File Offset: 0x000DFFD6
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					this.typeId = base.GetType().FullName + this.Category;
				}
				return this.typeId;
			}
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x000E1E04 File Offset: 0x000E0004
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignerCategoryAttribute designerCategoryAttribute = obj as DesignerCategoryAttribute;
			return designerCategoryAttribute != null && designerCategoryAttribute.category == this.category;
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x000E1E34 File Offset: 0x000E0034
		public override int GetHashCode()
		{
			return this.category.GetHashCode();
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x000E1E41 File Offset: 0x000E0041
		public override bool IsDefaultAttribute()
		{
			return this.category.Equals(DesignerCategoryAttribute.Default.Category);
		}

		// Token: 0x04002968 RID: 10600
		private string category;

		// Token: 0x04002969 RID: 10601
		private string typeId;

		// Token: 0x0400296A RID: 10602
		public static readonly DesignerCategoryAttribute Component = new DesignerCategoryAttribute("Component");

		// Token: 0x0400296B RID: 10603
		public static readonly DesignerCategoryAttribute Default = new DesignerCategoryAttribute();

		// Token: 0x0400296C RID: 10604
		public static readonly DesignerCategoryAttribute Form = new DesignerCategoryAttribute("Form");

		// Token: 0x0400296D RID: 10605
		public static readonly DesignerCategoryAttribute Generic = new DesignerCategoryAttribute("Designer");
	}
}
