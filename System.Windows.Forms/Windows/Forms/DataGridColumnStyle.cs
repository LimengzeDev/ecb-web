using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000170 RID: 368
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("Header")]
	public abstract class DataGridColumnStyle : Component, IDataGridColumnStyleEditingNotificationService
	{
		// Token: 0x0600130B RID: 4875 RVA: 0x000487DC File Offset: 0x000469DC
		public DataGridColumnStyle()
		{
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00048818 File Offset: 0x00046A18
		public DataGridColumnStyle(PropertyDescriptor prop) : this()
		{
			this.PropertyDescriptor = prop;
			if (prop != null)
			{
				this.readOnly = prop.IsReadOnly;
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00048836 File Offset: 0x00046A36
		internal DataGridColumnStyle(PropertyDescriptor prop, bool isDefault) : this(prop)
		{
			this.isDefault = isDefault;
			if (isDefault)
			{
				this.headerName = prop.Name;
				this.mappingName = prop.Name;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x00048861 File Offset: 0x00046A61
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x0004886C File Offset: 0x00046A6C
		[SRCategory("CatDisplay")]
		[Localizable(true)]
		[DefaultValue(HorizontalAlignment.Left)]
		public virtual HorizontalAlignment Alignment
		{
			get
			{
				return this.alignment;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridLineStyle));
				}
				if (this.alignment != value)
				{
					this.alignment = value;
					this.OnAlignmentChanged(EventArgs.Empty);
					this.Invalidate();
				}
			}
		}

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x06001310 RID: 4880 RVA: 0x000488C0 File Offset: 0x00046AC0
		// (remove) Token: 0x06001311 RID: 4881 RVA: 0x000488D3 File Offset: 0x00046AD3
		public event EventHandler AlignmentChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventAlignment, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventAlignment, value);
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0000704A File Offset: 0x0000524A
		protected internal virtual void UpdateUI(CurrencyManager source, int rowNum, string displayText)
		{
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x000488E6 File Offset: 0x00046AE6
		[Browsable(false)]
		public AccessibleObject HeaderAccessibleObject
		{
			get
			{
				if (this.headerAccessibleObject == null)
				{
					this.headerAccessibleObject = this.CreateHeaderAccessibleObject();
				}
				return this.headerAccessibleObject;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x00048902 File Offset: 0x00046B02
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x0004890A File Offset: 0x00046B0A
		[DefaultValue(null)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return this.propertyDescriptor;
			}
			set
			{
				if (this.propertyDescriptor != value)
				{
					this.propertyDescriptor = value;
					this.OnPropertyDescriptorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000CD RID: 205
		// (add) Token: 0x06001316 RID: 4886 RVA: 0x00048927 File Offset: 0x00046B27
		// (remove) Token: 0x06001317 RID: 4887 RVA: 0x0004893A File Offset: 0x00046B3A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler PropertyDescriptorChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventPropertyDescriptor, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventPropertyDescriptor, value);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0004894D File Offset: 0x00046B4D
		protected virtual AccessibleObject CreateHeaderAccessibleObject()
		{
			return new DataGridColumnStyle.DataGridColumnHeaderAccessibleObject(this);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00048955 File Offset: 0x00046B55
		protected virtual void SetDataGrid(DataGrid value)
		{
			this.SetDataGridInColumn(value);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00048960 File Offset: 0x00046B60
		protected virtual void SetDataGridInColumn(DataGrid value)
		{
			if (this.PropertyDescriptor == null && value != null)
			{
				CurrencyManager listManager = value.ListManager;
				if (listManager == null)
				{
					return;
				}
				PropertyDescriptorCollection itemProperties = listManager.GetItemProperties();
				int count = itemProperties.Count;
				for (int i = 0; i < itemProperties.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = itemProperties[i];
					if (!typeof(IList).IsAssignableFrom(propertyDescriptor.PropertyType) && propertyDescriptor.Name.Equals(this.HeaderText))
					{
						this.PropertyDescriptor = propertyDescriptor;
						return;
					}
				}
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000489E0 File Offset: 0x00046BE0
		internal void SetDataGridInternalInColumn(DataGrid value)
		{
			if (value == null || value.Initializing)
			{
				return;
			}
			this.SetDataGridInColumn(value);
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x000489F5 File Offset: 0x00046BF5
		[Browsable(false)]
		public virtual DataGridTableStyle DataGridTableStyle
		{
			get
			{
				return this.dataGridTableStyle;
			}
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00048A00 File Offset: 0x00046C00
		internal void SetDataGridTableInColumn(DataGridTableStyle value, bool force)
		{
			if (this.dataGridTableStyle != null && this.dataGridTableStyle.Equals(value) && !force)
			{
				return;
			}
			if (value != null && value.DataGrid != null && !value.DataGrid.Initializing)
			{
				this.SetDataGridInColumn(value.DataGrid);
			}
			this.dataGridTableStyle = value;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00048A52 File Offset: 0x00046C52
		protected int FontHeight
		{
			get
			{
				if (this.fontHeight != -1)
				{
					return this.fontHeight;
				}
				if (this.DataGridTableStyle != null)
				{
					return this.DataGridTableStyle.DataGrid.FontHeight;
				}
				return DataGridTableStyle.defaultFontHeight;
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00048A82 File Offset: 0x00046C82
		private bool ShouldSerializeFont()
		{
			return this.font != null;
		}

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x06001320 RID: 4896 RVA: 0x0000704A File Offset: 0x0000524A
		// (remove) Token: 0x06001321 RID: 4897 RVA: 0x0000704A File Offset: 0x0000524A
		public event EventHandler FontChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00048A8D File Offset: 0x00046C8D
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x00048A95 File Offset: 0x00046C95
		[Localizable(true)]
		[SRCategory("CatDisplay")]
		public virtual string HeaderText
		{
			get
			{
				return this.headerName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.headerName.Equals(value))
				{
					return;
				}
				this.headerName = value;
				this.OnHeaderTextChanged(EventArgs.Empty);
				if (this.PropertyDescriptor != null)
				{
					this.Invalidate();
				}
			}
		}

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x06001324 RID: 4900 RVA: 0x00048AD0 File Offset: 0x00046CD0
		// (remove) Token: 0x06001325 RID: 4901 RVA: 0x00048AE3 File Offset: 0x00046CE3
		public event EventHandler HeaderTextChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventHeaderText, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventHeaderText, value);
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00048AF6 File Offset: 0x00046CF6
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x00048B00 File Offset: 0x00046D00
		[Editor("System.Windows.Forms.Design.DataGridColumnStyleMappingNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[DefaultValue("")]
		public string MappingName
		{
			get
			{
				return this.mappingName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.mappingName.Equals(value))
				{
					return;
				}
				string text = this.mappingName;
				this.mappingName = value;
				try
				{
					if (this.dataGridTableStyle != null)
					{
						this.dataGridTableStyle.GridColumnStyles.CheckForMappingNameDuplicates(this);
					}
				}
				catch
				{
					this.mappingName = text;
					throw;
				}
				this.OnMappingNameChanged(EventArgs.Empty);
			}
		}

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x06001328 RID: 4904 RVA: 0x00048B74 File Offset: 0x00046D74
		// (remove) Token: 0x06001329 RID: 4905 RVA: 0x00048B87 File Offset: 0x00046D87
		public event EventHandler MappingNameChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventMappingName, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventMappingName, value);
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x00048B9A File Offset: 0x00046D9A
		private bool ShouldSerializeHeaderText()
		{
			return this.headerName.Length != 0;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x00048BAA File Offset: 0x00046DAA
		public void ResetHeaderText()
		{
			this.HeaderText = "";
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x00048BB7 File Offset: 0x00046DB7
		// (set) Token: 0x0600132D RID: 4909 RVA: 0x00048BBF File Offset: 0x00046DBF
		[Localizable(true)]
		[SRCategory("CatDisplay")]
		public virtual string NullText
		{
			get
			{
				return this.nullText;
			}
			set
			{
				if (this.nullText != null && this.nullText.Equals(value))
				{
					return;
				}
				this.nullText = value;
				this.OnNullTextChanged(EventArgs.Empty);
				this.Invalidate();
			}
		}

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x0600132E RID: 4910 RVA: 0x00048BF0 File Offset: 0x00046DF0
		// (remove) Token: 0x0600132F RID: 4911 RVA: 0x00048C03 File Offset: 0x00046E03
		public event EventHandler NullTextChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventNullText, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventNullText, value);
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x00048C16 File Offset: 0x00046E16
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x00048C1E File Offset: 0x00046E1E
		[DefaultValue(false)]
		public virtual bool ReadOnly
		{
			get
			{
				return this.readOnly;
			}
			set
			{
				if (this.readOnly != value)
				{
					this.readOnly = value;
					this.OnReadOnlyChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x06001332 RID: 4914 RVA: 0x00048C3B File Offset: 0x00046E3B
		// (remove) Token: 0x06001333 RID: 4915 RVA: 0x00048C4E File Offset: 0x00046E4E
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventReadOnly, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventReadOnly, value);
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00048C61 File Offset: 0x00046E61
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x00048C6C File Offset: 0x00046E6C
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[DefaultValue(100)]
		public virtual int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				if (this.width != value)
				{
					this.width = value;
					DataGrid dataGrid = (this.DataGridTableStyle == null) ? null : this.DataGridTableStyle.DataGrid;
					if (dataGrid != null)
					{
						dataGrid.PerformLayout();
						dataGrid.InvalidateInside();
					}
					this.OnWidthChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x06001336 RID: 4918 RVA: 0x00048CBA File Offset: 0x00046EBA
		// (remove) Token: 0x06001337 RID: 4919 RVA: 0x00048CCD File Offset: 0x00046ECD
		public event EventHandler WidthChanged
		{
			add
			{
				base.Events.AddHandler(DataGridColumnStyle.EventWidth, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridColumnStyle.EventWidth, value);
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00048CE0 File Offset: 0x00046EE0
		protected void BeginUpdate()
		{
			this.updating = true;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00048CE9 File Offset: 0x00046EE9
		protected void EndUpdate()
		{
			this.updating = false;
			if (this.invalid)
			{
				this.invalid = false;
				this.Invalidate();
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal virtual bool WantArrows
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x00048D07 File Offset: 0x00046F07
		internal virtual string GetDisplayText(object value)
		{
			return value.ToString();
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x00048D0F File Offset: 0x00046F0F
		private void ResetNullText()
		{
			this.NullText = SR.GetString("DataGridNullText");
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x00048D21 File Offset: 0x00046F21
		private bool ShouldSerializeNullText()
		{
			return !SR.GetString("DataGridNullText").Equals(this.nullText);
		}

		// Token: 0x0600133E RID: 4926
		protected internal abstract Size GetPreferredSize(Graphics g, object value);

		// Token: 0x0600133F RID: 4927
		protected internal abstract int GetMinimumHeight();

		// Token: 0x06001340 RID: 4928
		protected internal abstract int GetPreferredHeight(Graphics g, object value);

		// Token: 0x06001341 RID: 4929 RVA: 0x00048D3C File Offset: 0x00046F3C
		protected internal virtual object GetColumnValueAtRow(CurrencyManager source, int rowNum)
		{
			this.CheckValidDataSource(source);
			if (this.PropertyDescriptor == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridColumnNoPropertyDescriptor"));
			}
			return this.PropertyDescriptor.GetValue(source[rowNum]);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00048D7C File Offset: 0x00046F7C
		protected virtual void Invalidate()
		{
			if (this.updating)
			{
				this.invalid = true;
				return;
			}
			DataGridTableStyle dataGridTableStyle = this.DataGridTableStyle;
			if (dataGridTableStyle != null)
			{
				dataGridTableStyle.InvalidateColumn(this);
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00048DAC File Offset: 0x00046FAC
		protected void CheckValidDataSource(CurrencyManager value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "DataGridColumnStyle.CheckValidDataSource(DataSource value), value == null");
			}
			if (this.PropertyDescriptor == null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridColumnUnbound", new object[]
				{
					this.HeaderText
				}));
			}
		}

		// Token: 0x06001344 RID: 4932
		protected internal abstract void Abort(int rowNum);

		// Token: 0x06001345 RID: 4933
		protected internal abstract bool Commit(CurrencyManager dataSource, int rowNum);

		// Token: 0x06001346 RID: 4934 RVA: 0x00048DF5 File Offset: 0x00046FF5
		protected internal virtual void Edit(CurrencyManager source, int rowNum, Rectangle bounds, bool readOnly)
		{
			this.Edit(source, rowNum, bounds, readOnly, null, true);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00048E04 File Offset: 0x00047004
		protected internal virtual void Edit(CurrencyManager source, int rowNum, Rectangle bounds, bool readOnly, string displayText)
		{
			this.Edit(source, rowNum, bounds, readOnly, displayText, true);
		}

		// Token: 0x06001348 RID: 4936
		protected internal abstract void Edit(CurrencyManager source, int rowNum, Rectangle bounds, bool readOnly, string displayText, bool cellIsVisible);

		// Token: 0x06001349 RID: 4937 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal virtual bool MouseDown(int rowNum, int x, int y)
		{
			return false;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0000704A File Offset: 0x0000524A
		protected internal virtual void EnterNullValue()
		{
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00048E14 File Offset: 0x00047014
		internal virtual bool KeyPress(int rowNum, Keys keyData)
		{
			if (this.ReadOnly || (this.DataGridTableStyle != null && this.DataGridTableStyle.DataGrid != null && this.DataGridTableStyle.DataGrid.ReadOnly))
			{
				return false;
			}
			if (keyData == (Keys)131168 || keyData == (Keys.ShiftKey | Keys.Space | Keys.Control))
			{
				this.EnterNullValue();
				return true;
			}
			return false;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0000704A File Offset: 0x0000524A
		protected internal virtual void ConcedeFocus()
		{
		}

		// Token: 0x0600134D RID: 4941
		protected internal abstract void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum);

		// Token: 0x0600134E RID: 4942
		protected internal abstract void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, bool alignToRight);

		// Token: 0x0600134F RID: 4943 RVA: 0x00048E6B File Offset: 0x0004706B
		protected internal virtual void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, Brush backBrush, Brush foreBrush, bool alignToRight)
		{
			this.Paint(g, bounds, source, rowNum, alignToRight);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00048E7C File Offset: 0x0004707C
		private void OnPropertyDescriptorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventPropertyDescriptor] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00048EAC File Offset: 0x000470AC
		private void OnAlignmentChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventAlignment] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00048EDC File Offset: 0x000470DC
		private void OnHeaderTextChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventHeaderText] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00048F0C File Offset: 0x0004710C
		private void OnMappingNameChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventMappingName] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00048F3C File Offset: 0x0004713C
		private void OnReadOnlyChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventReadOnly] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00048F6C File Offset: 0x0004716C
		private void OnNullTextChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventNullText] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00048F9C File Offset: 0x0004719C
		private void OnWidthChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridColumnStyle.EventWidth] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00048FCC File Offset: 0x000471CC
		protected internal virtual void SetColumnValueAtRow(CurrencyManager source, int rowNum, object value)
		{
			this.CheckValidDataSource(source);
			if (source.Position != rowNum)
			{
				throw new ArgumentException(SR.GetString("DataGridColumnListManagerPosition"), "rowNum");
			}
			if (source[rowNum] is IEditableObject)
			{
				((IEditableObject)source[rowNum]).BeginEdit();
			}
			this.PropertyDescriptor.SetValue(source[rowNum], value);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00049030 File Offset: 0x00047230
		protected internal virtual void ColumnStartedEditing(Control editingControl)
		{
			this.DataGridTableStyle.DataGrid.ColumnStartedEditing(editingControl);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00049043 File Offset: 0x00047243
		void IDataGridColumnStyleEditingNotificationService.ColumnStartedEditing(Control editingControl)
		{
			this.ColumnStartedEditing(editingControl);
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0000704A File Offset: 0x0000524A
		protected internal virtual void ReleaseHostedControl()
		{
		}

		// Token: 0x04000988 RID: 2440
		private HorizontalAlignment alignment;

		// Token: 0x04000989 RID: 2441
		private PropertyDescriptor propertyDescriptor;

		// Token: 0x0400098A RID: 2442
		private DataGridTableStyle dataGridTableStyle;

		// Token: 0x0400098B RID: 2443
		private Font font;

		// Token: 0x0400098C RID: 2444
		internal int fontHeight = -1;

		// Token: 0x0400098D RID: 2445
		private string mappingName = "";

		// Token: 0x0400098E RID: 2446
		private string headerName = "";

		// Token: 0x0400098F RID: 2447
		private bool invalid;

		// Token: 0x04000990 RID: 2448
		private string nullText = SR.GetString("DataGridNullText");

		// Token: 0x04000991 RID: 2449
		private bool readOnly;

		// Token: 0x04000992 RID: 2450
		private bool updating;

		// Token: 0x04000993 RID: 2451
		internal int width = -1;

		// Token: 0x04000994 RID: 2452
		private bool isDefault;

		// Token: 0x04000995 RID: 2453
		private AccessibleObject headerAccessibleObject;

		// Token: 0x04000996 RID: 2454
		private static readonly object EventAlignment = new object();

		// Token: 0x04000997 RID: 2455
		private static readonly object EventPropertyDescriptor = new object();

		// Token: 0x04000998 RID: 2456
		private static readonly object EventHeaderText = new object();

		// Token: 0x04000999 RID: 2457
		private static readonly object EventMappingName = new object();

		// Token: 0x0400099A RID: 2458
		private static readonly object EventNullText = new object();

		// Token: 0x0400099B RID: 2459
		private static readonly object EventReadOnly = new object();

		// Token: 0x0400099C RID: 2460
		private static readonly object EventWidth = new object();

		// Token: 0x02000590 RID: 1424
		protected class CompModSwitches
		{
			// Token: 0x17001506 RID: 5382
			// (get) Token: 0x06005807 RID: 22535 RVA: 0x00172B2D File Offset: 0x00170D2D
			public static TraceSwitch DGEditColumnEditing
			{
				get
				{
					if (DataGridColumnStyle.CompModSwitches.dgEditColumnEditing == null)
					{
						DataGridColumnStyle.CompModSwitches.dgEditColumnEditing = new TraceSwitch("DGEditColumnEditing", "Editing related tracing");
					}
					return DataGridColumnStyle.CompModSwitches.dgEditColumnEditing;
				}
			}

			// Token: 0x040038A0 RID: 14496
			private static TraceSwitch dgEditColumnEditing;
		}

		// Token: 0x02000591 RID: 1425
		[ComVisible(true)]
		protected class DataGridColumnHeaderAccessibleObject : AccessibleObject
		{
			// Token: 0x06005809 RID: 22537 RVA: 0x00172B4F File Offset: 0x00170D4F
			public DataGridColumnHeaderAccessibleObject(DataGridColumnStyle owner) : this()
			{
				this.owner = owner;
			}

			// Token: 0x0600580A RID: 22538 RVA: 0x00172B5E File Offset: 0x00170D5E
			public DataGridColumnHeaderAccessibleObject()
			{
			}

			// Token: 0x17001507 RID: 5383
			// (get) Token: 0x0600580B RID: 22539 RVA: 0x00172B68 File Offset: 0x00170D68
			public override Rectangle Bounds
			{
				get
				{
					if (this.owner.PropertyDescriptor == null)
					{
						return Rectangle.Empty;
					}
					DataGrid dataGrid = this.DataGrid;
					if (dataGrid.DataGridRowsLength == 0)
					{
						return Rectangle.Empty;
					}
					GridColumnStylesCollection gridColumnStyles = this.owner.dataGridTableStyle.GridColumnStyles;
					int col = -1;
					for (int i = 0; i < gridColumnStyles.Count; i++)
					{
						if (gridColumnStyles[i] == this.owner)
						{
							col = i;
							break;
						}
					}
					Rectangle cellBounds = dataGrid.GetCellBounds(0, col);
					cellBounds.Y = dataGrid.GetColumnHeadersRect().Y;
					return dataGrid.RectangleToScreen(cellBounds);
				}
			}

			// Token: 0x17001508 RID: 5384
			// (get) Token: 0x0600580C RID: 22540 RVA: 0x00172C00 File Offset: 0x00170E00
			public override string Name
			{
				get
				{
					return this.Owner.headerName;
				}
			}

			// Token: 0x17001509 RID: 5385
			// (get) Token: 0x0600580D RID: 22541 RVA: 0x00172C0D File Offset: 0x00170E0D
			protected DataGridColumnStyle Owner
			{
				get
				{
					return this.owner;
				}
			}

			// Token: 0x1700150A RID: 5386
			// (get) Token: 0x0600580E RID: 22542 RVA: 0x00172C15 File Offset: 0x00170E15
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.DataGrid.AccessibilityObject;
				}
			}

			// Token: 0x1700150B RID: 5387
			// (get) Token: 0x0600580F RID: 22543 RVA: 0x00172C22 File Offset: 0x00170E22
			private DataGrid DataGrid
			{
				get
				{
					return this.owner.dataGridTableStyle.dataGrid;
				}
			}

			// Token: 0x1700150C RID: 5388
			// (get) Token: 0x06005810 RID: 22544 RVA: 0x00172C34 File Offset: 0x00170E34
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ColumnHeader;
				}
			}

			// Token: 0x06005811 RID: 22545 RVA: 0x00172C38 File Offset: 0x00170E38
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navdir)
			{
				switch (navdir)
				{
				case AccessibleNavigation.Up:
				case AccessibleNavigation.Left:
				case AccessibleNavigation.Previous:
					return this.Parent.GetChild(1 + this.Owner.dataGridTableStyle.GridColumnStyles.IndexOf(this.Owner) - 1);
				case AccessibleNavigation.Down:
				case AccessibleNavigation.Right:
				case AccessibleNavigation.Next:
					return this.Parent.GetChild(1 + this.Owner.dataGridTableStyle.GridColumnStyles.IndexOf(this.Owner) + 1);
				default:
					return null;
				}
			}

			// Token: 0x040038A1 RID: 14497
			private DataGridColumnStyle owner;
		}
	}
}
