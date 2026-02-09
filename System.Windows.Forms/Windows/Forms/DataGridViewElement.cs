using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020001C4 RID: 452
	public class DataGridViewElement
	{
		// Token: 0x06001D2E RID: 7470 RVA: 0x000938DF File Offset: 0x00091ADF
		public DataGridViewElement()
		{
			this.state = DataGridViewElementStates.Visible;
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000938EF File Offset: 0x00091AEF
		internal DataGridViewElement(DataGridViewElement dgveTemplate)
		{
			this.state = (dgveTemplate.State & (DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.ResizableSet | DataGridViewElementStates.Visible));
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x00093906 File Offset: 0x00091B06
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual DataGridViewElementStates State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (set) Token: 0x06001D31 RID: 7473 RVA: 0x0009390E File Offset: 0x00091B0E
		internal DataGridViewElementStates StateInternal
		{
			set
			{
				this.state = value;
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00093917 File Offset: 0x00091B17
		internal bool StateIncludes(DataGridViewElementStates elementState)
		{
			return (this.State & elementState) == elementState;
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00093924 File Offset: 0x00091B24
		internal bool StateExcludes(DataGridViewElementStates elementState)
		{
			return (this.State & elementState) == DataGridViewElementStates.None;
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x00093931 File Offset: 0x00091B31
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataGridView DataGridView
		{
			get
			{
				return this.dataGridView;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x00093939 File Offset: 0x00091B39
		internal DataGridView DataGridViewInternal
		{
			set
			{
				if (this.DataGridView != value)
				{
					this.dataGridView = value;
					this.OnDataGridViewChanged();
				}
			}
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void OnDataGridViewChanged()
		{
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00093951 File Offset: 0x00091B51
		protected void RaiseCellClick(DataGridViewCellEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnCellClickInternal(e);
			}
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00093967 File Offset: 0x00091B67
		protected void RaiseCellContentClick(DataGridViewCellEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnCellContentClickInternal(e);
			}
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0009397D File Offset: 0x00091B7D
		protected void RaiseCellContentDoubleClick(DataGridViewCellEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnCellContentDoubleClickInternal(e);
			}
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00093993 File Offset: 0x00091B93
		protected void RaiseCellValueChanged(DataGridViewCellEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnCellValueChangedInternal(e);
			}
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000939A9 File Offset: 0x00091BA9
		protected void RaiseDataError(DataGridViewDataErrorEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnDataErrorInternal(e);
			}
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000939BF File Offset: 0x00091BBF
		protected void RaiseMouseWheel(MouseEventArgs e)
		{
			if (this.dataGridView != null)
			{
				this.dataGridView.OnMouseWheelInternal(e);
			}
		}

		// Token: 0x04000D03 RID: 3331
		private DataGridViewElementStates state;

		// Token: 0x04000D04 RID: 3332
		private DataGridView dataGridView;
	}
}
