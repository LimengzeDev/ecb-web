using System;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000025 RID: 37
	public class PageViewCollection : ControlCollection
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0000B0C0 File Offset: 0x0000A0C0
		public PageViewCollection(MultiPage owner) : base(owner)
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000B0D4 File Offset: 0x0000A0D4
		private void VerifyChild(Control child)
		{
			if (child is PageView)
			{
				((PageView)child).ParentMultiPage = (MultiPage)base.Owner;
				return;
			}
			throw new Exception(string.Format(Util.GetStringResource("InvalidChildType"), new object[]
			{
				child.GetType().FullName,
				typeof(PageView).FullName
			}));
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000B13C File Offset: 0x0000A13C
		public override void Add(Control child)
		{
			this.VerifyChild(child);
			base.Add(child);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000B158 File Offset: 0x0000A158
		public override void AddAt(int index, Control child)
		{
			this.VerifyChild(child);
			base.AddAt(index, child);
			MultiPage multiPage = (MultiPage)base.Owner;
			int num = multiPage.SelectedIndex;
			if (index <= num)
			{
				num++;
				if (num < base.Count)
				{
					multiPage.SelectedIndex = num;
				}
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000B1A0 File Offset: 0x0000A1A0
		private void RemovedIndex(int index)
		{
			MultiPage multiPage = (MultiPage)base.Owner;
			int selectedIndex = multiPage.SelectedIndex;
			if (index >= 0 && index < selectedIndex)
			{
				multiPage.SelectedIndex = selectedIndex - 1;
				return;
			}
			if (index == selectedIndex && selectedIndex > 0 && base.Count <= selectedIndex)
			{
				multiPage.SelectedIndex = base.Count - 1;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000B1F4 File Offset: 0x0000A1F4
		public override void Remove(Control value)
		{
			int index = this.IndexOf(value);
			base.Remove(value);
			this.RemovedIndex(index);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000B218 File Offset: 0x0000A218
		public override void RemoveAt(int index)
		{
			base.RemoveAt(index);
			this.RemovedIndex(index);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000B234 File Offset: 0x0000A234
		public override void Clear()
		{
			if (base.Count > 0)
			{
				MultiPage multiPage = (MultiPage)base.Owner;
				multiPage.SelectedIndex = 0;
			}
			base.Clear();
		}
	}
}
