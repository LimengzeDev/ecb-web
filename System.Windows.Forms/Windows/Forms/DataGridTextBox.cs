using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200017C RID: 380
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("GridEditName")]
	public class DataGridTextBox : TextBox
	{
		// Token: 0x060014F5 RID: 5365 RVA: 0x0004EF12 File Offset: 0x0004D112
		public DataGridTextBox()
		{
			base.TabStop = false;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x0004EF28 File Offset: 0x0004D128
		public void SetDataGrid(DataGrid parentGrid)
		{
			this.dataGrid = parentGrid;
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x0004EF34 File Offset: 0x0004D134
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 770 || m.Msg == 768 || m.Msg == 771)
			{
				this.IsInEditOrNavigateMode = false;
				this.dataGrid.ColumnStartedEditing(base.Bounds);
			}
			base.WndProc(ref m);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0004EF87 File Offset: 0x0004D187
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			this.dataGrid.TextBoxOnMouseWheel(e);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0004EF98 File Offset: 0x0004D198
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (e.KeyChar == ' ' && (Control.ModifierKeys & Keys.Shift) == Keys.Shift)
			{
				return;
			}
			if (base.ReadOnly)
			{
				return;
			}
			if ((Control.ModifierKeys & Keys.Control) == Keys.Control && (Control.ModifierKeys & Keys.Alt) == Keys.None)
			{
				return;
			}
			this.IsInEditOrNavigateMode = false;
			this.dataGrid.ColumnStartedEditing(base.Bounds);
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0004F00C File Offset: 0x0004D20C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal override bool ProcessKeyMessage(ref Message m)
		{
			Keys keys = (Keys)((long)m.WParam);
			Keys modifierKeys = Control.ModifierKeys;
			if ((keys | modifierKeys) == Keys.Return || (keys | modifierKeys) == Keys.Escape || (keys | modifierKeys) == (Keys.LButton | Keys.MButton | Keys.Back | Keys.Control))
			{
				return m.Msg == 258 || this.ProcessKeyPreview(ref m);
			}
			if (m.Msg == 258)
			{
				return keys == Keys.LineFeed || this.ProcessKeyEventArgs(ref m);
			}
			if (m.Msg == 257)
			{
				return true;
			}
			Keys keys2 = keys & Keys.KeyCode;
			if (keys2 <= Keys.Add)
			{
				if (keys2 <= Keys.Delete)
				{
					if (keys2 != Keys.Tab)
					{
						switch (keys2)
						{
						case Keys.Space:
							if (this.IsInEditOrNavigateMode && (Control.ModifierKeys & Keys.Shift) == Keys.Shift)
							{
								return m.Msg == 258 || this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						case Keys.Prior:
						case Keys.Next:
							break;
						case Keys.End:
						case Keys.Home:
							if (this.SelectionLength == this.Text.Length)
							{
								return this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						case Keys.Left:
							if (base.SelectionStart + this.SelectionLength == 0 || (this.IsInEditOrNavigateMode && this.SelectionLength == this.Text.Length))
							{
								return this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						case Keys.Up:
							if (this.Text.IndexOf("\r\n") < 0 || base.SelectionStart + this.SelectionLength < this.Text.IndexOf("\r\n"))
							{
								return this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						case Keys.Right:
							if (base.SelectionStart + this.SelectionLength == this.Text.Length)
							{
								return this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						case Keys.Down:
						{
							int startIndex = base.SelectionStart + this.SelectionLength;
							if (this.Text.IndexOf("\r\n", startIndex) == -1)
							{
								return this.ProcessKeyPreview(ref m);
							}
							return this.ProcessKeyEventArgs(ref m);
						}
						case Keys.Select:
						case Keys.Print:
						case Keys.Execute:
						case Keys.Snapshot:
						case Keys.Insert:
							goto IL_317;
						case Keys.Delete:
							if (!this.IsInEditOrNavigateMode)
							{
								return this.ProcessKeyEventArgs(ref m);
							}
							if (this.ProcessKeyPreview(ref m))
							{
								return true;
							}
							this.IsInEditOrNavigateMode = false;
							this.dataGrid.ColumnStartedEditing(base.Bounds);
							return this.ProcessKeyEventArgs(ref m);
						default:
							goto IL_317;
						}
					}
					else
					{
						if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
						{
							return this.ProcessKeyPreview(ref m);
						}
						return this.ProcessKeyEventArgs(ref m);
					}
				}
				else if (keys2 != Keys.A)
				{
					if (keys2 != Keys.Add)
					{
						goto IL_317;
					}
				}
				else
				{
					if (this.IsInEditOrNavigateMode && (Control.ModifierKeys & Keys.Control) == Keys.Control)
					{
						return m.Msg == 258 || this.ProcessKeyPreview(ref m);
					}
					return this.ProcessKeyEventArgs(ref m);
				}
			}
			else if (keys2 <= Keys.F2)
			{
				if (keys2 != Keys.Subtract)
				{
					if (keys2 != Keys.F2)
					{
						goto IL_317;
					}
					this.IsInEditOrNavigateMode = false;
					base.SelectionStart = this.Text.Length;
					return true;
				}
			}
			else if (keys2 != Keys.Oemplus && keys2 != Keys.OemMinus)
			{
				goto IL_317;
			}
			if (this.IsInEditOrNavigateMode)
			{
				return this.ProcessKeyPreview(ref m);
			}
			return this.ProcessKeyEventArgs(ref m);
			IL_317:
			return this.ProcessKeyEventArgs(ref m);
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x0004F337 File Offset: 0x0004D537
		// (set) Token: 0x060014FC RID: 5372 RVA: 0x0004F33F File Offset: 0x0004D53F
		public bool IsInEditOrNavigateMode
		{
			get
			{
				return this.isInEditOrNavigateMode;
			}
			set
			{
				this.isInEditOrNavigateMode = value;
				if (value)
				{
					base.SelectAll();
				}
			}
		}

		// Token: 0x04000A18 RID: 2584
		private bool isInEditOrNavigateMode = true;

		// Token: 0x04000A19 RID: 2585
		private DataGrid dataGrid;
	}
}
