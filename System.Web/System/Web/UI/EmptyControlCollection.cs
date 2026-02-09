using System;

namespace System.Web.UI
{
	// Token: 0x02000283 RID: 643
	public class EmptyControlCollection : ControlCollection
	{
		// Token: 0x06001E67 RID: 7783 RVA: 0x00061BA0 File Offset: 0x0005FDA0
		public EmptyControlCollection(Control owner) : base(owner)
		{
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x00061BA9 File Offset: 0x0005FDA9
		private void ThrowNotSupportedException()
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[]
			{
				base.Owner.GetType().ToString()
			}));
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x00061BD3 File Offset: 0x0005FDD3
		public override void Add(Control child)
		{
			this.ThrowNotSupportedException();
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x00061BD3 File Offset: 0x0005FDD3
		public override void AddAt(int index, Control child)
		{
			this.ThrowNotSupportedException();
		}
	}
}
