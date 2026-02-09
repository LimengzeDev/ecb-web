using System;

namespace System.Windows.Forms
{
	// Token: 0x02000418 RID: 1048
	public class UICuesEventArgs : EventArgs
	{
		// Token: 0x06004772 RID: 18290 RVA: 0x0013114D File Offset: 0x0012F34D
		public UICuesEventArgs(UICues uicues)
		{
			this.uicues = uicues;
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06004773 RID: 18291 RVA: 0x0013115C File Offset: 0x0012F35C
		public bool ShowFocus
		{
			get
			{
				return (this.uicues & UICues.ShowFocus) > UICues.None;
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06004774 RID: 18292 RVA: 0x00131169 File Offset: 0x0012F369
		public bool ShowKeyboard
		{
			get
			{
				return (this.uicues & UICues.ShowKeyboard) > UICues.None;
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06004775 RID: 18293 RVA: 0x00131176 File Offset: 0x0012F376
		public bool ChangeFocus
		{
			get
			{
				return (this.uicues & UICues.ChangeFocus) > UICues.None;
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06004776 RID: 18294 RVA: 0x00131183 File Offset: 0x0012F383
		public bool ChangeKeyboard
		{
			get
			{
				return (this.uicues & UICues.ChangeKeyboard) > UICues.None;
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06004777 RID: 18295 RVA: 0x00131190 File Offset: 0x0012F390
		public UICues Changed
		{
			get
			{
				return this.uicues & UICues.Changed;
			}
		}

		// Token: 0x040026C7 RID: 9927
		private readonly UICues uicues;
	}
}
