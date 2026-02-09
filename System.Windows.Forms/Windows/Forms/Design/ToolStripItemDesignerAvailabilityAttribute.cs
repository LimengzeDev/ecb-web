using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200049D RID: 1181
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ToolStripItemDesignerAvailabilityAttribute : Attribute
	{
		// Token: 0x0600502D RID: 20525 RVA: 0x0014C8BB File Offset: 0x0014AABB
		public ToolStripItemDesignerAvailabilityAttribute()
		{
			this.visibility = ToolStripItemDesignerAvailability.None;
		}

		// Token: 0x0600502E RID: 20526 RVA: 0x0014C8CA File Offset: 0x0014AACA
		public ToolStripItemDesignerAvailabilityAttribute(ToolStripItemDesignerAvailability visibility)
		{
			this.visibility = visibility;
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x0014C8D9 File Offset: 0x0014AAD9
		public ToolStripItemDesignerAvailability ItemAdditionVisibility
		{
			get
			{
				return this.visibility;
			}
		}

		// Token: 0x06005030 RID: 20528 RVA: 0x0014C8E4 File Offset: 0x0014AAE4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolStripItemDesignerAvailabilityAttribute toolStripItemDesignerAvailabilityAttribute = obj as ToolStripItemDesignerAvailabilityAttribute;
			return toolStripItemDesignerAvailabilityAttribute != null && toolStripItemDesignerAvailabilityAttribute.ItemAdditionVisibility == this.visibility;
		}

		// Token: 0x06005031 RID: 20529 RVA: 0x0014C911 File Offset: 0x0014AB11
		public override int GetHashCode()
		{
			return this.visibility.GetHashCode();
		}

		// Token: 0x06005032 RID: 20530 RVA: 0x0014C924 File Offset: 0x0014AB24
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ToolStripItemDesignerAvailabilityAttribute.Default);
		}

		// Token: 0x04003408 RID: 13320
		private ToolStripItemDesignerAvailability visibility;

		// Token: 0x04003409 RID: 13321
		public static readonly ToolStripItemDesignerAvailabilityAttribute Default = new ToolStripItemDesignerAvailabilityAttribute();
	}
}
