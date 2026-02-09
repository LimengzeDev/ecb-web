using System;

namespace System.ComponentModel
{
	// Token: 0x02000542 RID: 1346
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public sealed class DesignerSerializationVisibilityAttribute : Attribute
	{
		// Token: 0x060032B0 RID: 12976 RVA: 0x000E1E91 File Offset: 0x000E0091
		public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility)
		{
			this.visibility = visibility;
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x000E1EA0 File Offset: 0x000E00A0
		public DesignerSerializationVisibility Visibility
		{
			get
			{
				return this.visibility;
			}
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x000E1EA8 File Offset: 0x000E00A8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignerSerializationVisibilityAttribute designerSerializationVisibilityAttribute = obj as DesignerSerializationVisibilityAttribute;
			return designerSerializationVisibilityAttribute != null && designerSerializationVisibilityAttribute.Visibility == this.visibility;
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x000E1ED5 File Offset: 0x000E00D5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x000E1EDD File Offset: 0x000E00DD
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DesignerSerializationVisibilityAttribute.Default);
		}

		// Token: 0x04002972 RID: 10610
		public static readonly DesignerSerializationVisibilityAttribute Content = new DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Content);

		// Token: 0x04002973 RID: 10611
		public static readonly DesignerSerializationVisibilityAttribute Hidden = new DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Hidden);

		// Token: 0x04002974 RID: 10612
		public static readonly DesignerSerializationVisibilityAttribute Visible = new DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility.Visible);

		// Token: 0x04002975 RID: 10613
		public static readonly DesignerSerializationVisibilityAttribute Default = DesignerSerializationVisibilityAttribute.Visible;

		// Token: 0x04002976 RID: 10614
		private DesignerSerializationVisibility visibility;
	}
}
