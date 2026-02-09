using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000482 RID: 1154
	public class ViewCollection : ControlCollection
	{
		// Token: 0x06003936 RID: 14646 RVA: 0x00061BA0 File Offset: 0x0005FDA0
		public ViewCollection(Control owner) : base(owner)
		{
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000BA216 File Offset: 0x000B8416
		public override void Add(Control v)
		{
			if (!(v is View))
			{
				throw new ArgumentException(SR.GetString("ViewCollection_must_contain_view"));
			}
			base.Add(v);
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x000BA237 File Offset: 0x000B8437
		public override void AddAt(int index, Control v)
		{
			if (!(v is View))
			{
				throw new ArgumentException(SR.GetString("ViewCollection_must_contain_view"));
			}
			base.AddAt(index, v);
		}

		// Token: 0x170010AB RID: 4267
		public View this[int i]
		{
			get
			{
				return (View)base[i];
			}
		}
	}
}
