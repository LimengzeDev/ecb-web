using System;

namespace System.Windows.Forms
{
	// Token: 0x0200021F RID: 543
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DockingAttribute : Attribute
	{
		// Token: 0x06002121 RID: 8481 RVA: 0x000A412C File Offset: 0x000A232C
		public DockingAttribute()
		{
			this.dockingBehavior = DockingBehavior.Never;
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x000A413B File Offset: 0x000A233B
		public DockingAttribute(DockingBehavior dockingBehavior)
		{
			this.dockingBehavior = dockingBehavior;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x000A414A File Offset: 0x000A234A
		public DockingBehavior DockingBehavior
		{
			get
			{
				return this.dockingBehavior;
			}
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000A4154 File Offset: 0x000A2354
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DockingAttribute dockingAttribute = obj as DockingAttribute;
			return dockingAttribute != null && dockingAttribute.DockingBehavior == this.dockingBehavior;
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000A4181 File Offset: 0x000A2381
		public override int GetHashCode()
		{
			return this.dockingBehavior.GetHashCode();
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000A4194 File Offset: 0x000A2394
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DockingAttribute.Default);
		}

		// Token: 0x04000E44 RID: 3652
		private DockingBehavior dockingBehavior;

		// Token: 0x04000E45 RID: 3653
		public static readonly DockingAttribute Default = new DockingAttribute();
	}
}
