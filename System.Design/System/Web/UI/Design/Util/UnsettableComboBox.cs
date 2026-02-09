using System;
using System.Design;
using System.Security.Permissions;
using System.Windows.Forms;

namespace System.Web.UI.Design.Util
{
	// Token: 0x0200016A RID: 362
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal sealed class UnsettableComboBox : ComboBox
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x0005291A File Offset: 0x00050B1A
		public UnsettableComboBox()
		{
			this.notSetText = SR.GetString("UnsettableComboBox_NotSet");
			base.Items.Add(this.notSetText);
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00052944 File Offset: 0x00050B44
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0005294C File Offset: 0x00050B4C
		public string NotSetText
		{
			get
			{
				return this.notSetText;
			}
			set
			{
				this.notSetText = value;
				base.Items.RemoveAt(0);
				base.Items.Insert(0, this.notSetText);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00052973 File Offset: 0x00050B73
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x00052992 File Offset: 0x00050B92
		public override string Text
		{
			get
			{
				if (this.SelectedIndex == 0 || this.SelectedIndex == -1)
				{
					return string.Empty;
				}
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0005299B File Offset: 0x00050B9B
		public void AddItem(object item)
		{
			base.Items.Add(item);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x000529AA File Offset: 0x00050BAA
		public void EnsureNotSetItem()
		{
			if (base.Items.Count == 0)
			{
				base.Items.Add(this.notSetText);
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000529CB File Offset: 0x00050BCB
		public bool IsSet()
		{
			return this.SelectedIndex > 0;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000529D6 File Offset: 0x00050BD6
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (this.SelectedIndex == 0)
			{
				this.internalChange = true;
				this.SelectedIndex = -1;
				this.internalChange = false;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000529FC File Offset: 0x00050BFC
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			if (!this.internalChange)
			{
				base.OnSelectedIndexChanged(e);
			}
		}

		// Token: 0x040007D1 RID: 2001
		private string notSetText;

		// Token: 0x040007D2 RID: 2002
		private bool internalChange;
	}
}
