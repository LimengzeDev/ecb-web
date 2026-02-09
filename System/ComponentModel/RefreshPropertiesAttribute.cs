using System;

namespace System.ComponentModel
{
	// Token: 0x020005C2 RID: 1474
	[AttributeUsage(AttributeTargets.All)]
	public sealed class RefreshPropertiesAttribute : Attribute
	{
		// Token: 0x06003728 RID: 14120 RVA: 0x000EF465 File Offset: 0x000ED665
		public RefreshPropertiesAttribute(RefreshProperties refresh)
		{
			this.refresh = refresh;
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003729 RID: 14121 RVA: 0x000EF474 File Offset: 0x000ED674
		public RefreshProperties RefreshProperties
		{
			get
			{
				return this.refresh;
			}
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000EF47C File Offset: 0x000ED67C
		public override bool Equals(object value)
		{
			return value is RefreshPropertiesAttribute && ((RefreshPropertiesAttribute)value).RefreshProperties == this.refresh;
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000EF49B File Offset: 0x000ED69B
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x000EF4A3 File Offset: 0x000ED6A3
		public override bool IsDefaultAttribute()
		{
			return this.Equals(RefreshPropertiesAttribute.Default);
		}

		// Token: 0x04002ABB RID: 10939
		public static readonly RefreshPropertiesAttribute All = new RefreshPropertiesAttribute(RefreshProperties.All);

		// Token: 0x04002ABC RID: 10940
		public static readonly RefreshPropertiesAttribute Repaint = new RefreshPropertiesAttribute(RefreshProperties.Repaint);

		// Token: 0x04002ABD RID: 10941
		public static readonly RefreshPropertiesAttribute Default = new RefreshPropertiesAttribute(RefreshProperties.None);

		// Token: 0x04002ABE RID: 10942
		private RefreshProperties refresh;
	}
}
