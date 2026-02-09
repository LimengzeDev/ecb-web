using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000129 RID: 297
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("BindingSource")]
	[DefaultEvent("RefreshItems")]
	[Designer("System.Windows.Forms.Design.BindingNavigatorDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionBindingNavigator")]
	public class BindingNavigator : ToolStrip, ISupportInitialize
	{
		// Token: 0x06000810 RID: 2064 RVA: 0x00018374 File Offset: 0x00016574
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BindingNavigator() : this(false)
		{
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0001837D File Offset: 0x0001657D
		public BindingNavigator(BindingSource bindingSource) : this(true)
		{
			this.BindingSource = bindingSource;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0001838D File Offset: 0x0001658D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BindingNavigator(IContainer container) : this(false)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000183AB File Offset: 0x000165AB
		public BindingNavigator(bool addStandardItems)
		{
			if (addStandardItems)
			{
				this.AddStandardItems();
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000183DA File Offset: 0x000165DA
		public void BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000183E3 File Offset: 0x000165E3
		public void EndInit()
		{
			this.initializing = false;
			this.RefreshItemsInternal();
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000183F2 File Offset: 0x000165F2
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.BindingSource = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00018408 File Offset: 0x00016608
		public virtual void AddStandardItems()
		{
			this.MoveFirstItem = new ToolStripButton();
			this.MovePreviousItem = new ToolStripButton();
			this.MoveNextItem = new ToolStripButton();
			this.MoveLastItem = new ToolStripButton();
			this.PositionItem = new ToolStripTextBox();
			this.CountItem = new ToolStripLabel();
			this.AddNewItem = new ToolStripButton();
			this.DeleteItem = new ToolStripButton();
			ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
			ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
			ToolStripSeparator toolStripSeparator3 = new ToolStripSeparator();
			char c = (string.IsNullOrEmpty(base.Name) || char.IsLower(base.Name[0])) ? 'b' : 'B';
			this.MoveFirstItem.Name = c.ToString() + "indingNavigatorMoveFirstItem";
			this.MovePreviousItem.Name = c.ToString() + "indingNavigatorMovePreviousItem";
			this.MoveNextItem.Name = c.ToString() + "indingNavigatorMoveNextItem";
			this.MoveLastItem.Name = c.ToString() + "indingNavigatorMoveLastItem";
			this.PositionItem.Name = c.ToString() + "indingNavigatorPositionItem";
			this.CountItem.Name = c.ToString() + "indingNavigatorCountItem";
			this.AddNewItem.Name = c.ToString() + "indingNavigatorAddNewItem";
			this.DeleteItem.Name = c.ToString() + "indingNavigatorDeleteItem";
			toolStripSeparator.Name = c.ToString() + "indingNavigatorSeparator";
			toolStripSeparator2.Name = c.ToString() + "indingNavigatorSeparator";
			toolStripSeparator3.Name = c.ToString() + "indingNavigatorSeparator";
			this.MoveFirstItem.Text = SR.GetString("BindingNavigatorMoveFirstItemText");
			this.MovePreviousItem.Text = SR.GetString("BindingNavigatorMovePreviousItemText");
			this.MoveNextItem.Text = SR.GetString("BindingNavigatorMoveNextItemText");
			this.MoveLastItem.Text = SR.GetString("BindingNavigatorMoveLastItemText");
			this.AddNewItem.Text = SR.GetString("BindingNavigatorAddNewItemText");
			this.DeleteItem.Text = SR.GetString("BindingNavigatorDeleteItemText");
			this.CountItem.ToolTipText = SR.GetString("BindingNavigatorCountItemTip");
			this.PositionItem.ToolTipText = SR.GetString("BindingNavigatorPositionItemTip");
			this.CountItem.AutoToolTip = false;
			this.PositionItem.AutoToolTip = false;
			this.PositionItem.AccessibleName = SR.GetString("BindingNavigatorPositionAccessibleName");
			Bitmap bitmap = new Bitmap(typeof(BindingNavigator), "BindingNavigator.MoveFirst.bmp");
			Bitmap bitmap2 = new Bitmap(typeof(BindingNavigator), "BindingNavigator.MovePrevious.bmp");
			Bitmap bitmap3 = new Bitmap(typeof(BindingNavigator), "BindingNavigator.MoveNext.bmp");
			Bitmap bitmap4 = new Bitmap(typeof(BindingNavigator), "BindingNavigator.MoveLast.bmp");
			Bitmap bitmap5 = new Bitmap(typeof(BindingNavigator), "BindingNavigator.AddNew.bmp");
			Bitmap bitmap6 = new Bitmap(typeof(BindingNavigator), "BindingNavigator.Delete.bmp");
			bitmap.MakeTransparent(Color.Magenta);
			bitmap2.MakeTransparent(Color.Magenta);
			bitmap3.MakeTransparent(Color.Magenta);
			bitmap4.MakeTransparent(Color.Magenta);
			bitmap5.MakeTransparent(Color.Magenta);
			bitmap6.MakeTransparent(Color.Magenta);
			this.MoveFirstItem.Image = bitmap;
			this.MovePreviousItem.Image = bitmap2;
			this.MoveNextItem.Image = bitmap3;
			this.MoveLastItem.Image = bitmap4;
			this.AddNewItem.Image = bitmap5;
			this.DeleteItem.Image = bitmap6;
			this.MoveFirstItem.RightToLeftAutoMirrorImage = true;
			this.MovePreviousItem.RightToLeftAutoMirrorImage = true;
			this.MoveNextItem.RightToLeftAutoMirrorImage = true;
			this.MoveLastItem.RightToLeftAutoMirrorImage = true;
			this.AddNewItem.RightToLeftAutoMirrorImage = true;
			this.DeleteItem.RightToLeftAutoMirrorImage = true;
			this.MoveFirstItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.MovePreviousItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.MoveNextItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.MoveLastItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.AddNewItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.DeleteItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.PositionItem.AutoSize = false;
			this.PositionItem.Width = 50;
			this.Items.AddRange(new ToolStripItem[]
			{
				this.MoveFirstItem,
				this.MovePreviousItem,
				toolStripSeparator,
				this.PositionItem,
				this.CountItem,
				toolStripSeparator2,
				this.MoveNextItem,
				this.MoveLastItem,
				toolStripSeparator3,
				this.AddNewItem,
				this.DeleteItem
			});
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x000188CB File Offset: 0x00016ACB
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x000188D3 File Offset: 0x00016AD3
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("BindingNavigatorBindingSourcePropDescr")]
		[TypeConverter(typeof(ReferenceConverter))]
		public BindingSource BindingSource
		{
			get
			{
				return this.bindingSource;
			}
			set
			{
				this.WireUpBindingSource(ref this.bindingSource, value);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x000188E2 File Offset: 0x00016AE2
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x00018906 File Offset: 0x00016B06
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorMoveFirstItemPropDescr")]
		public ToolStripItem MoveFirstItem
		{
			get
			{
				if (this.moveFirstItem != null && this.moveFirstItem.IsDisposed)
				{
					this.moveFirstItem = null;
				}
				return this.moveFirstItem;
			}
			set
			{
				this.WireUpButton(ref this.moveFirstItem, value, new EventHandler(this.OnMoveFirst));
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00018921 File Offset: 0x00016B21
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00018945 File Offset: 0x00016B45
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorMovePreviousItemPropDescr")]
		public ToolStripItem MovePreviousItem
		{
			get
			{
				if (this.movePreviousItem != null && this.movePreviousItem.IsDisposed)
				{
					this.movePreviousItem = null;
				}
				return this.movePreviousItem;
			}
			set
			{
				this.WireUpButton(ref this.movePreviousItem, value, new EventHandler(this.OnMovePrevious));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00018960 File Offset: 0x00016B60
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00018984 File Offset: 0x00016B84
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorMoveNextItemPropDescr")]
		public ToolStripItem MoveNextItem
		{
			get
			{
				if (this.moveNextItem != null && this.moveNextItem.IsDisposed)
				{
					this.moveNextItem = null;
				}
				return this.moveNextItem;
			}
			set
			{
				this.WireUpButton(ref this.moveNextItem, value, new EventHandler(this.OnMoveNext));
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0001899F File Offset: 0x00016B9F
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x000189C3 File Offset: 0x00016BC3
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorMoveLastItemPropDescr")]
		public ToolStripItem MoveLastItem
		{
			get
			{
				if (this.moveLastItem != null && this.moveLastItem.IsDisposed)
				{
					this.moveLastItem = null;
				}
				return this.moveLastItem;
			}
			set
			{
				this.WireUpButton(ref this.moveLastItem, value, new EventHandler(this.OnMoveLast));
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x000189DE File Offset: 0x00016BDE
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00018A04 File Offset: 0x00016C04
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorAddNewItemPropDescr")]
		public ToolStripItem AddNewItem
		{
			get
			{
				if (this.addNewItem != null && this.addNewItem.IsDisposed)
				{
					this.addNewItem = null;
				}
				return this.addNewItem;
			}
			set
			{
				if (this.addNewItem != value && value != null)
				{
					value.InternalEnabledChanged += this.OnAddNewItemEnabledChanged;
					this.addNewItemUserEnabled = value.Enabled;
				}
				this.WireUpButton(ref this.addNewItem, value, new EventHandler(this.OnAddNew));
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00018A54 File Offset: 0x00016C54
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00018A78 File Offset: 0x00016C78
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorDeleteItemPropDescr")]
		public ToolStripItem DeleteItem
		{
			get
			{
				if (this.deleteItem != null && this.deleteItem.IsDisposed)
				{
					this.deleteItem = null;
				}
				return this.deleteItem;
			}
			set
			{
				if (this.deleteItem != value && value != null)
				{
					value.InternalEnabledChanged += this.OnDeleteItemEnabledChanged;
					this.deleteItemUserEnabled = value.Enabled;
				}
				this.WireUpButton(ref this.deleteItem, value, new EventHandler(this.OnDelete));
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00018AC8 File Offset: 0x00016CC8
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00018AEC File Offset: 0x00016CEC
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorPositionItemPropDescr")]
		public ToolStripItem PositionItem
		{
			get
			{
				if (this.positionItem != null && this.positionItem.IsDisposed)
				{
					this.positionItem = null;
				}
				return this.positionItem;
			}
			set
			{
				this.WireUpTextBox(ref this.positionItem, value, new KeyEventHandler(this.OnPositionKey), new EventHandler(this.OnPositionLostFocus));
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00018B13 File Offset: 0x00016D13
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00018B37 File Offset: 0x00016D37
		[TypeConverter(typeof(ReferenceConverter))]
		[SRCategory("CatItems")]
		[SRDescription("BindingNavigatorCountItemPropDescr")]
		public ToolStripItem CountItem
		{
			get
			{
				if (this.countItem != null && this.countItem.IsDisposed)
				{
					this.countItem = null;
				}
				return this.countItem;
			}
			set
			{
				this.WireUpLabel(ref this.countItem, value);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00018B46 File Offset: 0x00016D46
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00018B4E File Offset: 0x00016D4E
		[SRCategory("CatAppearance")]
		[SRDescription("BindingNavigatorCountItemFormatPropDescr")]
		public string CountItemFormat
		{
			get
			{
				return this.countItemFormat;
			}
			set
			{
				if (this.countItemFormat != value)
				{
					this.countItemFormat = value;
					this.RefreshItemsInternal();
				}
			}
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600082C RID: 2092 RVA: 0x00018B6B File Offset: 0x00016D6B
		// (remove) Token: 0x0600082D RID: 2093 RVA: 0x00018B84 File Offset: 0x00016D84
		[SRCategory("CatBehavior")]
		[SRDescription("BindingNavigatorRefreshItemsEventDescr")]
		public event EventHandler RefreshItems
		{
			add
			{
				this.onRefreshItems = (EventHandler)Delegate.Combine(this.onRefreshItems, value);
			}
			remove
			{
				this.onRefreshItems = (EventHandler)Delegate.Remove(this.onRefreshItems, value);
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00018BA0 File Offset: 0x00016DA0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void RefreshItemsCore()
		{
			int num;
			int num2;
			bool flag;
			bool flag2;
			if (this.bindingSource == null)
			{
				num = 0;
				num2 = 0;
				flag = false;
				flag2 = false;
			}
			else
			{
				num = this.bindingSource.Count;
				num2 = this.bindingSource.Position + 1;
				flag = ((IBindingList)this.bindingSource).AllowNew;
				flag2 = ((IBindingList)this.bindingSource).AllowRemove;
			}
			if (!base.DesignMode)
			{
				if (this.MoveFirstItem != null)
				{
					this.moveFirstItem.Enabled = (num2 > 1);
				}
				if (this.MovePreviousItem != null)
				{
					this.movePreviousItem.Enabled = (num2 > 1);
				}
				if (this.MoveNextItem != null)
				{
					this.moveNextItem.Enabled = (num2 < num);
				}
				if (this.MoveLastItem != null)
				{
					this.moveLastItem.Enabled = (num2 < num);
				}
				if (this.AddNewItem != null)
				{
					EventHandler value = new EventHandler(this.OnAddNewItemEnabledChanged);
					this.addNewItem.InternalEnabledChanged -= value;
					this.addNewItem.Enabled = (this.addNewItemUserEnabled && flag);
					this.addNewItem.InternalEnabledChanged += value;
				}
				if (this.DeleteItem != null)
				{
					EventHandler value2 = new EventHandler(this.OnDeleteItemEnabledChanged);
					this.deleteItem.InternalEnabledChanged -= value2;
					this.deleteItem.Enabled = (this.deleteItemUserEnabled && flag2 && num > 0);
					this.deleteItem.InternalEnabledChanged += value2;
				}
				if (this.PositionItem != null)
				{
					this.positionItem.Enabled = (num2 > 0 && num > 0);
				}
				if (this.CountItem != null)
				{
					this.countItem.Enabled = (num > 0);
				}
			}
			if (this.positionItem != null)
			{
				this.positionItem.Text = num2.ToString(CultureInfo.CurrentCulture);
			}
			if (this.countItem != null)
			{
				this.countItem.Text = (base.DesignMode ? this.CountItemFormat : string.Format(CultureInfo.CurrentCulture, this.CountItemFormat, new object[]
				{
					num
				}));
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00018D7D File Offset: 0x00016F7D
		protected virtual void OnRefreshItems()
		{
			this.RefreshItemsCore();
			if (this.onRefreshItems != null)
			{
				this.onRefreshItems(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00018DA0 File Offset: 0x00016FA0
		public bool Validate()
		{
			bool flag;
			return base.ValidateActiveControl(out flag);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00018DB8 File Offset: 0x00016FB8
		private void AcceptNewPosition()
		{
			if (this.positionItem == null || this.bindingSource == null)
			{
				return;
			}
			int num = this.bindingSource.Position;
			try
			{
				num = Convert.ToInt32(this.positionItem.Text, CultureInfo.CurrentCulture) - 1;
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			if (num != this.bindingSource.Position)
			{
				this.bindingSource.Position = num;
			}
			this.RefreshItemsInternal();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00018E40 File Offset: 0x00017040
		private void CancelNewPosition()
		{
			this.RefreshItemsInternal();
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00018E48 File Offset: 0x00017048
		private void OnMoveFirst(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.MoveFirst();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00018E6B File Offset: 0x0001706B
		private void OnMovePrevious(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.MovePrevious();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00018E8E File Offset: 0x0001708E
		private void OnMoveNext(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.MoveNext();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00018EB1 File Offset: 0x000170B1
		private void OnMoveLast(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.MoveLast();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00018ED4 File Offset: 0x000170D4
		private void OnAddNew(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.AddNew();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00018EF8 File Offset: 0x000170F8
		private void OnDelete(object sender, EventArgs e)
		{
			if (this.Validate() && this.bindingSource != null)
			{
				this.bindingSource.RemoveCurrent();
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00018F1C File Offset: 0x0001711C
		private void OnPositionKey(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Return)
			{
				this.AcceptNewPosition();
				return;
			}
			if (keyCode != Keys.Escape)
			{
				return;
			}
			this.CancelNewPosition();
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00018F48 File Offset: 0x00017148
		private void OnPositionLostFocus(object sender, EventArgs e)
		{
			this.AcceptNewPosition();
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00018E40 File Offset: 0x00017040
		private void OnBindingSourceStateChanged(object sender, EventArgs e)
		{
			this.RefreshItemsInternal();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00018E40 File Offset: 0x00017040
		private void OnBindingSourceListChanged(object sender, ListChangedEventArgs e)
		{
			this.RefreshItemsInternal();
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00018F50 File Offset: 0x00017150
		private void RefreshItemsInternal()
		{
			if (this.initializing)
			{
				return;
			}
			this.OnRefreshItems();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00018F61 File Offset: 0x00017161
		private void ResetCountItemFormat()
		{
			this.countItemFormat = SR.GetString("BindingNavigatorCountItemFormat");
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00018F73 File Offset: 0x00017173
		private bool ShouldSerializeCountItemFormat()
		{
			return this.countItemFormat != SR.GetString("BindingNavigatorCountItemFormat");
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00018F8A File Offset: 0x0001718A
		private void OnAddNewItemEnabledChanged(object sender, EventArgs e)
		{
			if (this.AddNewItem != null)
			{
				this.addNewItemUserEnabled = this.addNewItem.Enabled;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00018FA5 File Offset: 0x000171A5
		private void OnDeleteItemEnabledChanged(object sender, EventArgs e)
		{
			if (this.DeleteItem != null)
			{
				this.deleteItemUserEnabled = this.deleteItem.Enabled;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00018FC0 File Offset: 0x000171C0
		private void WireUpButton(ref ToolStripItem oldButton, ToolStripItem newButton, EventHandler clickHandler)
		{
			if (oldButton == newButton)
			{
				return;
			}
			if (oldButton != null)
			{
				oldButton.Click -= clickHandler;
			}
			if (newButton != null)
			{
				newButton.Click += clickHandler;
			}
			oldButton = newButton;
			this.RefreshItemsInternal();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00018FE8 File Offset: 0x000171E8
		private void WireUpTextBox(ref ToolStripItem oldTextBox, ToolStripItem newTextBox, KeyEventHandler keyUpHandler, EventHandler lostFocusHandler)
		{
			if (oldTextBox != newTextBox)
			{
				ToolStripControlHost toolStripControlHost = oldTextBox as ToolStripControlHost;
				ToolStripControlHost toolStripControlHost2 = newTextBox as ToolStripControlHost;
				if (toolStripControlHost != null)
				{
					toolStripControlHost.KeyUp -= keyUpHandler;
					toolStripControlHost.LostFocus -= lostFocusHandler;
				}
				if (toolStripControlHost2 != null)
				{
					toolStripControlHost2.KeyUp += keyUpHandler;
					toolStripControlHost2.LostFocus += lostFocusHandler;
				}
				oldTextBox = newTextBox;
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00019036 File Offset: 0x00017236
		private void WireUpLabel(ref ToolStripItem oldLabel, ToolStripItem newLabel)
		{
			if (oldLabel != newLabel)
			{
				oldLabel = newLabel;
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00019048 File Offset: 0x00017248
		private void WireUpBindingSource(ref BindingSource oldBindingSource, BindingSource newBindingSource)
		{
			if (oldBindingSource != newBindingSource)
			{
				if (oldBindingSource != null)
				{
					oldBindingSource.PositionChanged -= this.OnBindingSourceStateChanged;
					oldBindingSource.CurrentChanged -= this.OnBindingSourceStateChanged;
					oldBindingSource.CurrentItemChanged -= this.OnBindingSourceStateChanged;
					oldBindingSource.DataSourceChanged -= this.OnBindingSourceStateChanged;
					oldBindingSource.DataMemberChanged -= this.OnBindingSourceStateChanged;
					oldBindingSource.ListChanged -= this.OnBindingSourceListChanged;
				}
				if (newBindingSource != null)
				{
					newBindingSource.PositionChanged += this.OnBindingSourceStateChanged;
					newBindingSource.CurrentChanged += this.OnBindingSourceStateChanged;
					newBindingSource.CurrentItemChanged += this.OnBindingSourceStateChanged;
					newBindingSource.DataSourceChanged += this.OnBindingSourceStateChanged;
					newBindingSource.DataMemberChanged += this.OnBindingSourceStateChanged;
					newBindingSource.ListChanged += this.OnBindingSourceListChanged;
				}
				oldBindingSource = newBindingSource;
				this.RefreshItemsInternal();
			}
		}

		// Token: 0x04000613 RID: 1555
		private BindingSource bindingSource;

		// Token: 0x04000614 RID: 1556
		private ToolStripItem moveFirstItem;

		// Token: 0x04000615 RID: 1557
		private ToolStripItem movePreviousItem;

		// Token: 0x04000616 RID: 1558
		private ToolStripItem moveNextItem;

		// Token: 0x04000617 RID: 1559
		private ToolStripItem moveLastItem;

		// Token: 0x04000618 RID: 1560
		private ToolStripItem addNewItem;

		// Token: 0x04000619 RID: 1561
		private ToolStripItem deleteItem;

		// Token: 0x0400061A RID: 1562
		private ToolStripItem positionItem;

		// Token: 0x0400061B RID: 1563
		private ToolStripItem countItem;

		// Token: 0x0400061C RID: 1564
		private string countItemFormat = SR.GetString("BindingNavigatorCountItemFormat");

		// Token: 0x0400061D RID: 1565
		private EventHandler onRefreshItems;

		// Token: 0x0400061E RID: 1566
		private bool initializing;

		// Token: 0x0400061F RID: 1567
		private bool addNewItemUserEnabled = true;

		// Token: 0x04000620 RID: 1568
		private bool deleteItemUserEnabled = true;
	}
}
