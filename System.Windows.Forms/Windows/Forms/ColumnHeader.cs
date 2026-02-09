using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000145 RID: 325
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("Text")]
	[TypeConverter(typeof(ColumnHeaderConverter))]
	public class ColumnHeader : Component, ICloneable
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0001F28A File Offset: 0x0001D48A
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0001F294 File Offset: 0x0001D494
		internal ListView OwnerListview
		{
			get
			{
				return this.listview;
			}
			set
			{
				int num = this.Width;
				this.listview = value;
				this.Width = num;
			}
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0001F2B6 File Offset: 0x0001D4B6
		public ColumnHeader()
		{
			this.imageIndexer = new ColumnHeader.ColumnHeaderImageListIndexer(this);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0001F2E0 File Offset: 0x0001D4E0
		public ColumnHeader(int imageIndex) : this()
		{
			this.ImageIndex = imageIndex;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0001F2EF File Offset: 0x0001D4EF
		public ColumnHeader(string imageKey) : this()
		{
			this.ImageKey = imageKey;
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0001F300 File Offset: 0x0001D500
		internal int ActualImageIndex_Internal
		{
			get
			{
				int actualIndex = this.imageIndexer.ActualIndex;
				if (this.ImageList == null || this.ImageList.Images == null || actualIndex >= this.ImageList.Images.Count)
				{
					return -1;
				}
				return actualIndex;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0001F344 File Offset: 0x0001D544
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0001F34C File Offset: 0x0001D54C
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatBehavior")]
		[SRDescription("ColumnHeaderDisplayIndexDescr")]
		public int DisplayIndex
		{
			get
			{
				return this.DisplayIndexInternal;
			}
			set
			{
				if (this.listview == null)
				{
					this.DisplayIndexInternal = value;
					return;
				}
				if (value < 0 || value > this.listview.Columns.Count - 1)
				{
					throw new ArgumentOutOfRangeException("DisplayIndex", SR.GetString("ColumnHeaderBadDisplayIndex"));
				}
				int num = Math.Min(this.DisplayIndexInternal, value);
				int num2 = Math.Max(this.DisplayIndexInternal, value);
				int[] array = new int[this.listview.Columns.Count];
				bool flag = value > this.DisplayIndexInternal;
				ColumnHeader columnHeader = null;
				for (int i = 0; i < this.listview.Columns.Count; i++)
				{
					ColumnHeader columnHeader2 = this.listview.Columns[i];
					if (columnHeader2.DisplayIndex == this.DisplayIndexInternal)
					{
						columnHeader = columnHeader2;
					}
					else if (columnHeader2.DisplayIndex >= num && columnHeader2.DisplayIndex <= num2)
					{
						columnHeader2.DisplayIndexInternal -= (flag ? 1 : -1);
					}
					if (i != this.Index)
					{
						array[columnHeader2.DisplayIndexInternal] = i;
					}
				}
				columnHeader.DisplayIndexInternal = value;
				array[columnHeader.DisplayIndexInternal] = columnHeader.Index;
				this.SetDisplayIndices(array);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0001F47C File Offset: 0x0001D67C
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0001F484 File Offset: 0x0001D684
		internal int DisplayIndexInternal
		{
			get
			{
				return this.displayIndexInternal;
			}
			set
			{
				this.displayIndexInternal = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0001F48D File Offset: 0x0001D68D
		[Browsable(false)]
		public int Index
		{
			get
			{
				if (this.listview != null)
				{
					return this.listview.GetColumnIndex(this);
				}
				return -1;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0001F508 File Offset: 0x0001D708
		[DefaultValue(-1)]
		[TypeConverter(typeof(ImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ImageIndex
		{
			get
			{
				if (this.imageIndexer.Index != -1 && this.ImageList != null && this.imageIndexer.Index >= this.ImageList.Images.Count)
				{
					return this.ImageList.Images.Count - 1;
				}
				return this.imageIndexer.Index;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("ImageIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"ImageIndex",
						value.ToString(CultureInfo.CurrentCulture),
						-1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.imageIndexer.Index != value)
				{
					this.imageIndexer.Index = value;
					if (this.ListView != null && this.ListView.IsHandleCreated)
					{
						this.ListView.SetColumnInfo(16, this);
					}
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0001F599 File Offset: 0x0001D799
		[Browsable(false)]
		public ImageList ImageList
		{
			get
			{
				return this.imageIndexer.ImageList;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0001F5A6 File Offset: 0x0001D7A6
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0001F5B4 File Offset: 0x0001D7B4
		[DefaultValue("")]
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ImageKey
		{
			get
			{
				return this.imageIndexer.Key;
			}
			set
			{
				if (value != this.imageIndexer.Key)
				{
					this.imageIndexer.Key = value;
					if (this.ListView != null && this.ListView.IsHandleCreated)
					{
						this.ListView.SetColumnInfo(16, this);
					}
				}
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0001F28A File Offset: 0x0001D48A
		[Browsable(false)]
		public ListView ListView
		{
			get
			{
				return this.listview;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0001F603 File Offset: 0x0001D803
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0001F611 File Offset: 0x0001D811
		[Browsable(false)]
		[SRDescription("ColumnHeaderNameDescr")]
		public string Name
		{
			get
			{
				return WindowsFormsUtils.GetComponentName(this, this.name);
			}
			set
			{
				if (value == null)
				{
					this.name = "";
				}
				else
				{
					this.name = value;
				}
				if (this.Site != null)
				{
					this.Site.Name = value;
				}
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0001F63E File Offset: 0x0001D83E
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x0001F654 File Offset: 0x0001D854
		[Localizable(true)]
		[SRDescription("ColumnCaption")]
		public string Text
		{
			get
			{
				if (this.text == null)
				{
					return "ColumnHeader";
				}
				return this.text;
			}
			set
			{
				if (value == null)
				{
					this.text = "";
				}
				else
				{
					this.text = value;
				}
				if (this.listview != null)
				{
					this.listview.SetColumnInfo(4, this);
				}
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0001F684 File Offset: 0x0001D884
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0001F6D8 File Offset: 0x0001D8D8
		[SRDescription("ColumnAlignment")]
		[Localizable(true)]
		[DefaultValue(HorizontalAlignment.Left)]
		public HorizontalAlignment TextAlign
		{
			get
			{
				if (!this.textAlignInitialized && this.listview != null)
				{
					this.textAlignInitialized = true;
					if (this.Index != 0 && this.listview.RightToLeft == RightToLeft.Yes && !this.listview.IsMirrored)
					{
						this.textAlign = HorizontalAlignment.Right;
					}
				}
				return this.textAlign;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(HorizontalAlignment));
				}
				this.textAlign = value;
				if (this.Index == 0 && this.textAlign != HorizontalAlignment.Left)
				{
					this.textAlign = HorizontalAlignment.Left;
				}
				if (this.listview != null)
				{
					this.listview.SetColumnInfo(1, this);
					this.listview.Invalidate();
				}
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0001F749 File Offset: 0x0001D949
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0001F751 File Offset: 0x0001D951
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0001F75A File Offset: 0x0001D95A
		internal int WidthInternal
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0001F764 File Offset: 0x0001D964
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0001F83C File Offset: 0x0001DA3C
		[SRDescription("ColumnWidth")]
		[Localizable(true)]
		[DefaultValue(60)]
		public int Width
		{
			get
			{
				if (this.listview != null && this.listview.IsHandleCreated && !this.listview.Disposing && this.listview.View == View.Details)
				{
					IntPtr intPtr = UnsafeNativeMethods.SendMessage(new HandleRef(this.listview, this.listview.Handle), 4127, 0, 0);
					if (intPtr != IntPtr.Zero)
					{
						int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this.listview, intPtr), 4608, 0, 0);
						if (this.Index < num)
						{
							this.width = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this.listview, this.listview.Handle), 4125, this.Index, 0);
						}
					}
				}
				return this.width;
			}
			set
			{
				this.width = value;
				if (this.listview != null)
				{
					this.listview.SetColumnWidth(this.Index, ColumnHeaderAutoResizeStyle.None);
				}
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0001F85F File Offset: 0x0001DA5F
		public void AutoResize(ColumnHeaderAutoResizeStyle headerAutoResize)
		{
			if (headerAutoResize < ColumnHeaderAutoResizeStyle.None || headerAutoResize > ColumnHeaderAutoResizeStyle.ColumnContent)
			{
				throw new InvalidEnumArgumentException("headerAutoResize", (int)headerAutoResize, typeof(ColumnHeaderAutoResizeStyle));
			}
			if (this.listview != null)
			{
				this.listview.AutoResizeColumn(this.Index, headerAutoResize);
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0001F89C File Offset: 0x0001DA9C
		public object Clone()
		{
			Type type = base.GetType();
			ColumnHeader columnHeader;
			if (type == typeof(ColumnHeader))
			{
				columnHeader = new ColumnHeader();
			}
			else
			{
				columnHeader = (ColumnHeader)Activator.CreateInstance(type);
			}
			columnHeader.text = this.text;
			columnHeader.Width = this.width;
			columnHeader.textAlign = this.TextAlign;
			return columnHeader;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0001F900 File Offset: 0x0001DB00
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.listview != null)
			{
				int num = this.Index;
				if (num != -1)
				{
					this.listview.Columns.RemoveAt(num);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0001F93B File Offset: 0x0001DB3B
		private void ResetText()
		{
			this.Text = null;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0001F944 File Offset: 0x0001DB44
		private void SetDisplayIndices(int[] cols)
		{
			if (this.listview.IsHandleCreated && !this.listview.Disposing)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this.listview, this.listview.Handle), 4154, cols.Length, cols);
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0001F990 File Offset: 0x0001DB90
		private bool ShouldSerializeName()
		{
			return !string.IsNullOrEmpty(this.name);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0001F9A0 File Offset: 0x0001DBA0
		private bool ShouldSerializeDisplayIndex()
		{
			return this.DisplayIndex != this.Index;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0001F9B3 File Offset: 0x0001DBB3
		internal bool ShouldSerializeText()
		{
			return this.text != null;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0001F9BE File Offset: 0x0001DBBE
		public override string ToString()
		{
			return "ColumnHeader: Text: " + this.Text;
		}

		// Token: 0x040006E0 RID: 1760
		internal int index = -1;

		// Token: 0x040006E1 RID: 1761
		internal string text;

		// Token: 0x040006E2 RID: 1762
		internal string name;

		// Token: 0x040006E3 RID: 1763
		internal int width = 60;

		// Token: 0x040006E4 RID: 1764
		private HorizontalAlignment textAlign;

		// Token: 0x040006E5 RID: 1765
		private bool textAlignInitialized;

		// Token: 0x040006E6 RID: 1766
		private int displayIndexInternal = -1;

		// Token: 0x040006E7 RID: 1767
		private ColumnHeader.ColumnHeaderImageListIndexer imageIndexer;

		// Token: 0x040006E8 RID: 1768
		private object userData;

		// Token: 0x040006E9 RID: 1769
		private ListView listview;

		// Token: 0x02000566 RID: 1382
		internal class ColumnHeaderImageListIndexer : ImageList.Indexer
		{
			// Token: 0x0600567D RID: 22141 RVA: 0x0016A338 File Offset: 0x00168538
			public ColumnHeaderImageListIndexer(ColumnHeader ch)
			{
				this.owner = ch;
			}

			// Token: 0x17001498 RID: 5272
			// (get) Token: 0x0600567E RID: 22142 RVA: 0x0016A347 File Offset: 0x00168547
			// (set) Token: 0x0600567F RID: 22143 RVA: 0x0000704A File Offset: 0x0000524A
			public override ImageList ImageList
			{
				get
				{
					if (this.owner != null && this.owner.ListView != null)
					{
						return this.owner.ListView.SmallImageList;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x040037F1 RID: 14321
			private ColumnHeader owner;
		}
	}
}
