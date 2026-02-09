using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200020E RID: 526
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class DataGridViewTextBoxEditingControl : TextBox, IDataGridViewEditingControl
	{
		// Token: 0x06001FFD RID: 8189 RVA: 0x000A02DA File Offset: 0x0009E4DA
		public DataGridViewTextBoxEditingControl()
		{
			base.TabStop = false;
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000A02E9 File Offset: 0x0009E4E9
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new DataGridViewTextBoxEditingControlAccessibleObject(this);
			}
			if (AccessibilityImprovements.Level2)
			{
				return new DataGridViewEditingControlAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x000A030D File Offset: 0x0009E50D
		// (set) Token: 0x06002000 RID: 8192 RVA: 0x000A0315 File Offset: 0x0009E515
		public virtual DataGridView EditingControlDataGridView
		{
			get
			{
				return this.dataGridView;
			}
			set
			{
				this.dataGridView = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x000A031E File Offset: 0x0009E51E
		// (set) Token: 0x06002002 RID: 8194 RVA: 0x000A0327 File Offset: 0x0009E527
		public virtual object EditingControlFormattedValue
		{
			get
			{
				return this.GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
			}
			set
			{
				this.Text = (string)value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x000A0335 File Offset: 0x0009E535
		// (set) Token: 0x06002004 RID: 8196 RVA: 0x000A033D File Offset: 0x0009E53D
		public virtual int EditingControlRowIndex
		{
			get
			{
				return this.rowIndex;
			}
			set
			{
				this.rowIndex = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x000A0346 File Offset: 0x0009E546
		// (set) Token: 0x06002006 RID: 8198 RVA: 0x000A034E File Offset: 0x0009E54E
		public virtual bool EditingControlValueChanged
		{
			get
			{
				return this.valueChanged;
			}
			set
			{
				this.valueChanged = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x000286AE File Offset: 0x000268AE
		public virtual Cursor EditingPanelCursor
		{
			get
			{
				return Cursors.Default;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x000A0357 File Offset: 0x0009E557
		public virtual bool RepositionEditingControlOnValueChange
		{
			get
			{
				return this.repositionOnValueChange;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000A035F File Offset: 0x0009E55F
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3;
			}
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000A0368 File Offset: 0x0009E568
		public virtual void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
		{
			this.Font = dataGridViewCellStyle.Font;
			if (dataGridViewCellStyle.BackColor.A < 255)
			{
				Color backColor = Color.FromArgb(255, dataGridViewCellStyle.BackColor);
				this.BackColor = backColor;
				this.dataGridView.EditingPanel.BackColor = backColor;
			}
			else
			{
				this.BackColor = dataGridViewCellStyle.BackColor;
			}
			this.ForeColor = dataGridViewCellStyle.ForeColor;
			if (dataGridViewCellStyle.WrapMode == DataGridViewTriState.True)
			{
				base.WordWrap = true;
			}
			base.TextAlign = DataGridViewTextBoxEditingControl.TranslateAlignment(dataGridViewCellStyle.Alignment);
			this.repositionOnValueChange = (dataGridViewCellStyle.WrapMode == DataGridViewTriState.True && (dataGridViewCellStyle.Alignment & DataGridViewTextBoxEditingControl.anyTop) == DataGridViewContentAlignment.NotSet);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000A041C File Offset: 0x0009E61C
		public virtual bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
		{
			Keys keys = keyData & Keys.KeyCode;
			if (keys != Keys.Return)
			{
				switch (keys)
				{
				case Keys.Prior:
				case Keys.Next:
					if (this.valueChanged)
					{
						return true;
					}
					break;
				case Keys.End:
				case Keys.Home:
					if (this.SelectionLength != this.Text.Length)
					{
						return true;
					}
					break;
				case Keys.Left:
					if ((this.RightToLeft == RightToLeft.No && (this.SelectionLength != 0 || base.SelectionStart != 0)) || (this.RightToLeft == RightToLeft.Yes && (this.SelectionLength != 0 || base.SelectionStart != this.Text.Length)))
					{
						return true;
					}
					break;
				case Keys.Up:
					if (this.Text.IndexOf("\r\n") >= 0 && base.SelectionStart + this.SelectionLength >= this.Text.IndexOf("\r\n"))
					{
						return true;
					}
					break;
				case Keys.Right:
					if ((this.RightToLeft == RightToLeft.No && (this.SelectionLength != 0 || base.SelectionStart != this.Text.Length)) || (this.RightToLeft == RightToLeft.Yes && (this.SelectionLength != 0 || base.SelectionStart != 0)))
					{
						return true;
					}
					break;
				case Keys.Down:
				{
					int startIndex = base.SelectionStart + this.SelectionLength;
					if (this.Text.IndexOf("\r\n", startIndex) != -1)
					{
						return true;
					}
					break;
				}
				case Keys.Delete:
					if (this.SelectionLength > 0 || base.SelectionStart < this.Text.Length)
					{
						return true;
					}
					break;
				}
			}
			else if ((keyData & (Keys.Shift | Keys.Control | Keys.Alt)) == Keys.Shift && this.Multiline && base.AcceptsReturn)
			{
				return true;
			}
			return !dataGridViewWantsInputKey;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x00093655 File Offset: 0x00091855
		public virtual object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
		{
			return this.Text;
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000A05C3 File Offset: 0x0009E7C3
		public virtual void PrepareEditingControlForEdit(bool selectAll)
		{
			if (selectAll)
			{
				base.SelectAll();
				return;
			}
			base.SelectionStart = this.Text.Length;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000A05E0 File Offset: 0x0009E7E0
		private void NotifyDataGridViewOfValueChange()
		{
			this.valueChanged = true;
			this.dataGridView.NotifyCurrentCellDirty(true);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000A05F5 File Offset: 0x0009E7F5
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (AccessibilityImprovements.Level3)
			{
				base.AccessibilityObject.RaiseAutomationEvent(20005);
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000A0616 File Offset: 0x0009E816
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			this.dataGridView.OnMouseWheelInternal(e);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000A0624 File Offset: 0x0009E824
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.NotifyDataGridViewOfValueChange();
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000A0634 File Offset: 0x0009E834
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessKeyEventArgs(ref Message m)
		{
			Keys keys = (Keys)((int)m.WParam);
			if (keys != Keys.LineFeed)
			{
				if (keys != Keys.Return)
				{
					if (keys == Keys.A)
					{
						if (m.Msg == 256 && Control.ModifierKeys == Keys.Control)
						{
							base.SelectAll();
							return true;
						}
					}
				}
				else if (m.Msg == 258 && (Control.ModifierKeys != Keys.Shift || !this.Multiline || !base.AcceptsReturn))
				{
					return true;
				}
			}
			else if (m.Msg == 258 && Control.ModifierKeys == Keys.Control && this.Multiline && base.AcceptsReturn)
			{
				return true;
			}
			return base.ProcessKeyEventArgs(ref m);
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000A06DC File Offset: 0x0009E8DC
		private static HorizontalAlignment TranslateAlignment(DataGridViewContentAlignment align)
		{
			if ((align & DataGridViewTextBoxEditingControl.anyRight) != DataGridViewContentAlignment.NotSet)
			{
				return HorizontalAlignment.Right;
			}
			if ((align & DataGridViewTextBoxEditingControl.anyCenter) != DataGridViewContentAlignment.NotSet)
			{
				return HorizontalAlignment.Center;
			}
			return HorizontalAlignment.Left;
		}

		// Token: 0x04000DD2 RID: 3538
		private static readonly DataGridViewContentAlignment anyTop = (DataGridViewContentAlignment)7;

		// Token: 0x04000DD3 RID: 3539
		private static readonly DataGridViewContentAlignment anyRight = (DataGridViewContentAlignment)1092;

		// Token: 0x04000DD4 RID: 3540
		private static readonly DataGridViewContentAlignment anyCenter = (DataGridViewContentAlignment)546;

		// Token: 0x04000DD5 RID: 3541
		private DataGridView dataGridView;

		// Token: 0x04000DD6 RID: 3542
		private bool valueChanged;

		// Token: 0x04000DD7 RID: 3543
		private bool repositionOnValueChange;

		// Token: 0x04000DD8 RID: 3544
		private int rowIndex;
	}
}
