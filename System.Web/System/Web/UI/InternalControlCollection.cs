using System;

namespace System.Web.UI
{
	// Token: 0x020002AE RID: 686
	internal class InternalControlCollection : ControlCollection
	{
		// Token: 0x06001FA9 RID: 8105 RVA: 0x00061BA0 File Offset: 0x0005FDA0
		internal InternalControlCollection(Control owner) : base(owner)
		{
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x00061BA9 File Offset: 0x0005FDA9
		private void ThrowNotSupportedException()
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[]
			{
				base.Owner.GetType().ToString()
			}));
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000655A1 File Offset: 0x000637A1
		public override void Add(Control child)
		{
			this.ThrowNotSupportedException();
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000655A1 File Offset: 0x000637A1
		public override void AddAt(int index, Control child)
		{
			this.ThrowNotSupportedException();
		}
	}
}
