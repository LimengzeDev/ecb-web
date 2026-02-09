using System;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace System.ComponentModel.Design
{
	// Token: 0x0200019A RID: 410
	public class DateTimeEditor : UITypeEditor
	{
		// Token: 0x06000F23 RID: 3875 RVA: 0x0005759C File Offset: 0x0005579C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					using (DateTimeEditor.DateTimeUI dateTimeUI = new DateTimeEditor.DateTimeUI())
					{
						dateTimeUI.Start(windowsFormsEditorService, value);
						windowsFormsEditorService.DropDownControl(dateTimeUI);
						value = dateTimeUI.Value;
						dateTimeUI.End();
					}
				}
			}
			return value;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0003DFB6 File Offset: 0x0003C1B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x02000484 RID: 1156
		private class DateTimeUI : Control
		{
			// Token: 0x06002A9F RID: 10911 RVA: 0x001002EC File Offset: 0x000FE4EC
			public DateTimeUI()
			{
				this.InitializeComponent();
				base.Size = this.monthCalendar.SingleMonthSize;
				this.monthCalendar.Resize += this.MonthCalResize;
			}

			// Token: 0x17000903 RID: 2307
			// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x00100338 File Offset: 0x000FE538
			public object Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x06002AA1 RID: 10913 RVA: 0x00100340 File Offset: 0x000FE540
			public void End()
			{
				this.edSvc = null;
				this.value = null;
			}

			// Token: 0x06002AA2 RID: 10914 RVA: 0x00100350 File Offset: 0x000FE550
			private void MonthCalKeyDown(object sender, KeyEventArgs e)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode == Keys.Return)
				{
					this.OnDateSelected(sender, null);
				}
			}

			// Token: 0x06002AA3 RID: 10915 RVA: 0x00100374 File Offset: 0x000FE574
			private void InitializeComponent()
			{
				this.monthCalendar.DateSelected += this.OnDateSelected;
				this.monthCalendar.KeyDown += this.MonthCalKeyDown;
				base.Controls.Add(this.monthCalendar);
			}

			// Token: 0x06002AA4 RID: 10916 RVA: 0x001003C0 File Offset: 0x000FE5C0
			private void MonthCalResize(object sender, EventArgs e)
			{
				base.Size = this.monthCalendar.Size;
			}

			// Token: 0x06002AA5 RID: 10917 RVA: 0x001003D3 File Offset: 0x000FE5D3
			private void OnDateSelected(object sender, DateRangeEventArgs e)
			{
				this.value = this.monthCalendar.SelectionStart;
				this.edSvc.CloseDropDown();
			}

			// Token: 0x06002AA6 RID: 10918 RVA: 0x001003F6 File Offset: 0x000FE5F6
			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				this.monthCalendar.Focus();
			}

			// Token: 0x06002AA7 RID: 10919 RVA: 0x0010040C File Offset: 0x000FE60C
			public void Start(IWindowsFormsEditorService edSvc, object value)
			{
				this.edSvc = edSvc;
				this.value = value;
				if (value != null)
				{
					DateTime dateTime = (DateTime)value;
					this.monthCalendar.SetDate(dateTime.Equals(DateTime.MinValue) ? DateTime.Today : dateTime);
				}
			}

			// Token: 0x04001DD6 RID: 7638
			private MonthCalendar monthCalendar = new DateTimeEditor.DateTimeUI.DateTimeMonthCalendar();

			// Token: 0x04001DD7 RID: 7639
			private object value;

			// Token: 0x04001DD8 RID: 7640
			private IWindowsFormsEditorService edSvc;

			// Token: 0x020005D0 RID: 1488
			private class DateTimeMonthCalendar : MonthCalendar
			{
				// Token: 0x06003436 RID: 13366 RVA: 0x0011C64C File Offset: 0x0011A84C
				protected override bool IsInputKey(Keys keyData)
				{
					return keyData == Keys.Return || base.IsInputKey(keyData);
				}
			}
		}
	}
}
