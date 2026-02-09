using System;

namespace System.ComponentModel
{
	// Token: 0x0200059E RID: 1438
	[AttributeUsage(AttributeTargets.Property)]
	[Obsolete("Use System.ComponentModel.SettingsBindableAttribute instead to work with the new settings model.")]
	public class RecommendedAsConfigurableAttribute : Attribute
	{
		// Token: 0x06003583 RID: 13699 RVA: 0x000E8167 File Offset: 0x000E6367
		public RecommendedAsConfigurableAttribute(bool recommendedAsConfigurable)
		{
			this.recommendedAsConfigurable = recommendedAsConfigurable;
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003584 RID: 13700 RVA: 0x000E8176 File Offset: 0x000E6376
		public bool RecommendedAsConfigurable
		{
			get
			{
				return this.recommendedAsConfigurable;
			}
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x000E8180 File Offset: 0x000E6380
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RecommendedAsConfigurableAttribute recommendedAsConfigurableAttribute = obj as RecommendedAsConfigurableAttribute;
			return recommendedAsConfigurableAttribute != null && recommendedAsConfigurableAttribute.RecommendedAsConfigurable == this.recommendedAsConfigurable;
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x000E81AD File Offset: 0x000E63AD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x000E81B5 File Offset: 0x000E63B5
		public override bool IsDefaultAttribute()
		{
			return !this.recommendedAsConfigurable;
		}

		// Token: 0x04002A35 RID: 10805
		private bool recommendedAsConfigurable;

		// Token: 0x04002A36 RID: 10806
		public static readonly RecommendedAsConfigurableAttribute No = new RecommendedAsConfigurableAttribute(false);

		// Token: 0x04002A37 RID: 10807
		public static readonly RecommendedAsConfigurableAttribute Yes = new RecommendedAsConfigurableAttribute(true);

		// Token: 0x04002A38 RID: 10808
		public static readonly RecommendedAsConfigurableAttribute Default = RecommendedAsConfigurableAttribute.No;
	}
}
