using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002CC RID: 716
	[TypeConverter(typeof(ListViewItemConverter))]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("Text")]
	[Serializable]
	public class ListViewItem : ICloneable, ISerializable
	{
		// Token: 0x06002AE9 RID: 10985 RVA: 0x000C98F4 File Offset: 0x000C7AF4
		public ListViewItem()
		{
			this.StateSelected = false;
			this.UseItemStyleForSubItems = true;
			this.SavedStateImageIndex = -1;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000C9942 File Offset: 0x000C7B42
		protected ListViewItem(SerializationInfo info, StreamingContext context) : this()
		{
			this.Deserialize(info, context);
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000C9952 File Offset: 0x000C7B52
		public ListViewItem(string text) : this(text, -1)
		{
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000C995C File Offset: 0x000C7B5C
		public ListViewItem(string text, int imageIndex) : this()
		{
			this.ImageIndexer.Index = imageIndex;
			this.Text = text;
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000C9977 File Offset: 0x000C7B77
		public ListViewItem(string[] items) : this(items, -1)
		{
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000C9984 File Offset: 0x000C7B84
		public ListViewItem(string[] items, int imageIndex) : this()
		{
			this.ImageIndexer.Index = imageIndex;
			if (items != null && items.Length != 0)
			{
				this.subItems = new ListViewItem.ListViewSubItem[items.Length];
				for (int i = 0; i < items.Length; i++)
				{
					this.subItems[i] = new ListViewItem.ListViewSubItem(this, items[i]);
				}
				this.SubItemCount = items.Length;
			}
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000C99E0 File Offset: 0x000C7BE0
		public ListViewItem(string[] items, int imageIndex, Color foreColor, Color backColor, Font font) : this(items, imageIndex)
		{
			this.ForeColor = foreColor;
			this.BackColor = backColor;
			this.Font = font;
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000C9A04 File Offset: 0x000C7C04
		public ListViewItem(ListViewItem.ListViewSubItem[] subItems, int imageIndex) : this()
		{
			this.ImageIndexer.Index = imageIndex;
			this.subItems = subItems;
			this.SubItemCount = this.subItems.Length;
			for (int i = 0; i < subItems.Length; i++)
			{
				subItems[i].owner = this;
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000C9A4F File Offset: 0x000C7C4F
		public ListViewItem(ListViewGroup group) : this()
		{
			this.Group = group;
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000C9A5E File Offset: 0x000C7C5E
		public ListViewItem(string text, ListViewGroup group) : this(text)
		{
			this.Group = group;
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000C9A6E File Offset: 0x000C7C6E
		public ListViewItem(string text, int imageIndex, ListViewGroup group) : this(text, imageIndex)
		{
			this.Group = group;
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000C9A7F File Offset: 0x000C7C7F
		public ListViewItem(string[] items, ListViewGroup group) : this(items)
		{
			this.Group = group;
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000C9A8F File Offset: 0x000C7C8F
		public ListViewItem(string[] items, int imageIndex, ListViewGroup group) : this(items, imageIndex)
		{
			this.Group = group;
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x000C9AA0 File Offset: 0x000C7CA0
		public ListViewItem(string[] items, int imageIndex, Color foreColor, Color backColor, Font font, ListViewGroup group) : this(items, imageIndex, foreColor, backColor, font)
		{
			this.Group = group;
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000C9AB7 File Offset: 0x000C7CB7
		public ListViewItem(ListViewItem.ListViewSubItem[] subItems, int imageIndex, ListViewGroup group) : this(subItems, imageIndex)
		{
			this.Group = group;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000C9AC8 File Offset: 0x000C7CC8
		public ListViewItem(string text, string imageKey) : this()
		{
			this.ImageIndexer.Key = imageKey;
			this.Text = text;
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000C9AE4 File Offset: 0x000C7CE4
		public ListViewItem(string[] items, string imageKey) : this()
		{
			this.ImageIndexer.Key = imageKey;
			if (items != null && items.Length != 0)
			{
				this.subItems = new ListViewItem.ListViewSubItem[items.Length];
				for (int i = 0; i < items.Length; i++)
				{
					this.subItems[i] = new ListViewItem.ListViewSubItem(this, items[i]);
				}
				this.SubItemCount = items.Length;
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000C9B40 File Offset: 0x000C7D40
		public ListViewItem(string[] items, string imageKey, Color foreColor, Color backColor, Font font) : this(items, imageKey)
		{
			this.ForeColor = foreColor;
			this.BackColor = backColor;
			this.Font = font;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000C9B64 File Offset: 0x000C7D64
		public ListViewItem(ListViewItem.ListViewSubItem[] subItems, string imageKey) : this()
		{
			this.ImageIndexer.Key = imageKey;
			this.subItems = subItems;
			this.SubItemCount = this.subItems.Length;
			for (int i = 0; i < subItems.Length; i++)
			{
				subItems[i].owner = this;
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000C9BAF File Offset: 0x000C7DAF
		public ListViewItem(string text, string imageKey, ListViewGroup group) : this(text, imageKey)
		{
			this.Group = group;
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000C9BC0 File Offset: 0x000C7DC0
		public ListViewItem(string[] items, string imageKey, ListViewGroup group) : this(items, imageKey)
		{
			this.Group = group;
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000C9BD1 File Offset: 0x000C7DD1
		public ListViewItem(string[] items, string imageKey, Color foreColor, Color backColor, Font font, ListViewGroup group) : this(items, imageKey, foreColor, backColor, font)
		{
			this.Group = group;
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x000C9BE8 File Offset: 0x000C7DE8
		public ListViewItem(ListViewItem.ListViewSubItem[] subItems, string imageKey, ListViewGroup group) : this(subItems, imageKey)
		{
			this.Group = group;
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x000C9BF9 File Offset: 0x000C7DF9
		// (set) Token: 0x06002B01 RID: 11009 RVA: 0x000C9C2A File Offset: 0x000C7E2A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatAppearance")]
		public Color BackColor
		{
			get
			{
				if (this.SubItemCount != 0)
				{
					return this.subItems[0].BackColor;
				}
				if (this.listView != null)
				{
					return this.listView.BackColor;
				}
				return SystemColors.Window;
			}
			set
			{
				this.SubItems[0].BackColor = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x000C9C40 File Offset: 0x000C7E40
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				if (this.listView != null)
				{
					return this.listView.GetItemRect(this.Index);
				}
				return default(Rectangle);
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000C9C70 File Offset: 0x000C7E70
		// (set) Token: 0x06002B04 RID: 11012 RVA: 0x000C9C7C File Offset: 0x000C7E7C
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatAppearance")]
		public bool Checked
		{
			get
			{
				return this.StateImageIndex > 0;
			}
			set
			{
				if (this.Checked != value)
				{
					if (this.listView != null && this.listView.IsHandleCreated)
					{
						this.StateImageIndex = (value ? 1 : 0);
						if (this.listView != null && !this.listView.UseCompatibleStateImageBehavior && !this.listView.CheckBoxes)
						{
							this.listView.UpdateSavedCheckedItems(this, value);
							return;
						}
					}
					else
					{
						this.SavedStateImageIndex = (value ? 1 : 0);
					}
				}
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x000C9CF1 File Offset: 0x000C7EF1
		// (set) Token: 0x06002B06 RID: 11014 RVA: 0x000C9D1F File Offset: 0x000C7F1F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool Focused
		{
			get
			{
				return this.listView != null && this.listView.IsHandleCreated && this.listView.GetItemState(this.Index, 1) != 0;
			}
			set
			{
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.SetItemState(this.Index, value ? 1 : 0, 1);
				}
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002B07 RID: 11015 RVA: 0x000C9D4F File Offset: 0x000C7F4F
		// (set) Token: 0x06002B08 RID: 11016 RVA: 0x000C9D80 File Offset: 0x000C7F80
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatAppearance")]
		public Font Font
		{
			get
			{
				if (this.SubItemCount != 0)
				{
					return this.subItems[0].Font;
				}
				if (this.listView != null)
				{
					return this.listView.Font;
				}
				return Control.DefaultFont;
			}
			set
			{
				this.SubItems[0].Font = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002B09 RID: 11017 RVA: 0x000C9D94 File Offset: 0x000C7F94
		// (set) Token: 0x06002B0A RID: 11018 RVA: 0x000C9DC5 File Offset: 0x000C7FC5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatAppearance")]
		public Color ForeColor
		{
			get
			{
				if (this.SubItemCount != 0)
				{
					return this.subItems[0].ForeColor;
				}
				if (this.listView != null)
				{
					return this.listView.ForeColor;
				}
				return SystemColors.WindowText;
			}
			set
			{
				this.SubItems[0].ForeColor = value;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x000C9DD9 File Offset: 0x000C7FD9
		// (set) Token: 0x06002B0C RID: 11020 RVA: 0x000C9DE1 File Offset: 0x000C7FE1
		[DefaultValue(null)]
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		public ListViewGroup Group
		{
			get
			{
				return this.group;
			}
			set
			{
				if (this.group != value)
				{
					if (value != null)
					{
						value.Items.Add(this);
					}
					else
					{
						this.group.Items.Remove(this);
					}
				}
				this.groupName = null;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002B0D RID: 11021 RVA: 0x000C9E18 File Offset: 0x000C8018
		// (set) Token: 0x06002B0E RID: 11022 RVA: 0x000C9E78 File Offset: 0x000C8078
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatBehavior")]
		[SRDescription("ListViewItemImageIndexDescr")]
		[TypeConverter(typeof(NoneExcludedImageIndexConverter))]
		public int ImageIndex
		{
			get
			{
				if (this.ImageIndexer.Index != -1 && this.ImageList != null && this.ImageIndexer.Index >= this.ImageList.Images.Count)
				{
					return this.ImageList.Images.Count - 1;
				}
				return this.ImageIndexer.Index;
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
				this.ImageIndexer.Index = value;
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.SetItemImage(this.Index, this.ImageIndexer.ActualIndex);
				}
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002B0F RID: 11023 RVA: 0x000C9F09 File Offset: 0x000C8109
		internal ListViewItem.ListViewItemImageIndexer ImageIndexer
		{
			get
			{
				if (this.imageIndexer == null)
				{
					this.imageIndexer = new ListViewItem.ListViewItemImageIndexer(this);
				}
				return this.imageIndexer;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x000C9F25 File Offset: 0x000C8125
		// (set) Token: 0x06002B11 RID: 11025 RVA: 0x000C9F32 File Offset: 0x000C8132
		[DefaultValue("")]
		[TypeConverter(typeof(ImageKeyConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		public string ImageKey
		{
			get
			{
				return this.ImageIndexer.Key;
			}
			set
			{
				this.ImageIndexer.Key = value;
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.SetItemImage(this.Index, this.ImageIndexer.ActualIndex);
				}
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002B12 RID: 11026 RVA: 0x000C9F74 File Offset: 0x000C8174
		[Browsable(false)]
		public ImageList ImageList
		{
			get
			{
				if (this.listView != null)
				{
					switch (this.listView.View)
					{
					case View.LargeIcon:
					case View.Tile:
						return this.listView.LargeImageList;
					case View.Details:
					case View.SmallIcon:
					case View.List:
						return this.listView.SmallImageList;
					}
				}
				return null;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002B13 RID: 11027 RVA: 0x000C9FCA File Offset: 0x000C81CA
		// (set) Token: 0x06002B14 RID: 11028 RVA: 0x000C9FD4 File Offset: 0x000C81D4
		[DefaultValue(0)]
		[SRDescription("ListViewItemIndentCountDescr")]
		[SRCategory("CatDisplay")]
		public int IndentCount
		{
			get
			{
				return this.indentCount;
			}
			set
			{
				if (value == this.indentCount)
				{
					return;
				}
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("IndentCount", SR.GetString("ListViewIndentCountCantBeNegative"));
				}
				this.indentCount = value;
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.SetItemIndentCount(this.Index, this.indentCount);
				}
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x000CA037 File Offset: 0x000C8237
		[Browsable(false)]
		public int Index
		{
			get
			{
				if (this.listView != null)
				{
					if (!this.listView.VirtualMode)
					{
						this.lastIndex = this.listView.GetDisplayIndex(this, this.lastIndex);
					}
					return this.lastIndex;
				}
				return -1;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x000CA06E File Offset: 0x000C826E
		[Browsable(false)]
		public ListView ListView
		{
			get
			{
				return this.listView;
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002B17 RID: 11031 RVA: 0x000CA076 File Offset: 0x000C8276
		// (set) Token: 0x06002B18 RID: 11032 RVA: 0x000CA093 File Offset: 0x000C8293
		[Localizable(true)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				if (this.SubItemCount == 0)
				{
					return string.Empty;
				}
				return this.subItems[0].Name;
			}
			set
			{
				this.SubItems[0].Name = value;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x000CA0A7 File Offset: 0x000C82A7
		// (set) Token: 0x06002B1A RID: 11034 RVA: 0x000CA0DC File Offset: 0x000C82DC
		[SRCategory("CatDisplay")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Point Position
		{
			get
			{
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.position = this.listView.GetItemPosition(this.Index);
				}
				return this.position;
			}
			set
			{
				if (value.Equals(this.position))
				{
					return;
				}
				this.position = value;
				if (this.listView != null && this.listView.IsHandleCreated && !this.listView.VirtualMode)
				{
					this.listView.SetItemPosition(this.Index, this.position.X, this.position.Y);
				}
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002B1B RID: 11035 RVA: 0x000CA154 File Offset: 0x000C8354
		internal int RawStateImageIndex
		{
			get
			{
				return this.SavedStateImageIndex + 1 << 12;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002B1C RID: 11036 RVA: 0x000CA161 File Offset: 0x000C8361
		// (set) Token: 0x06002B1D RID: 11037 RVA: 0x000CA175 File Offset: 0x000C8375
		private int SavedStateImageIndex
		{
			get
			{
				return this.state[ListViewItem.SavedStateImageIndexSection] - 1;
			}
			set
			{
				this.state[ListViewItem.StateImageMaskSet] = ((value == -1) ? 0 : 1);
				this.state[ListViewItem.SavedStateImageIndexSection] = value + 1;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x000CA1A2 File Offset: 0x000C83A2
		// (set) Token: 0x06002B1F RID: 11039 RVA: 0x000CA1D8 File Offset: 0x000C83D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Selected
		{
			get
			{
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					return this.listView.GetItemState(this.Index, 2) != 0;
				}
				return this.StateSelected;
			}
			set
			{
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.SetItemState(this.Index, value ? 2 : 0, 2);
					this.listView.SetSelectionMark(this.Index);
					return;
				}
				this.StateSelected = value;
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.CacheSelectedStateForItem(this, value);
				}
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06002B20 RID: 11040 RVA: 0x000CA250 File Offset: 0x000C8450
		// (set) Token: 0x06002B21 RID: 11041 RVA: 0x000CA298 File Offset: 0x000C8498
		[Localizable(true)]
		[TypeConverter(typeof(NoneExcludedImageIndexConverter))]
		[DefaultValue(-1)]
		[SRDescription("ListViewItemStateImageIndexDescr")]
		[SRCategory("CatBehavior")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RelatedImageList("ListView.StateImageList")]
		public int StateImageIndex
		{
			get
			{
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					int itemState = this.listView.GetItemState(this.Index, 61440);
					return (itemState >> 12) - 1;
				}
				return this.SavedStateImageIndex;
			}
			set
			{
				if (value < -1 || value > 14)
				{
					throw new ArgumentOutOfRangeException("StateImageIndex", SR.GetString("InvalidArgument", new object[]
					{
						"StateImageIndex",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.state[ListViewItem.StateImageMaskSet] = ((value == -1) ? 0 : 1);
					int num = value + 1 << 12;
					this.listView.SetItemState(this.Index, num, 61440);
				}
				this.SavedStateImageIndex = value;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x000CA332 File Offset: 0x000C8532
		internal bool StateImageSet
		{
			get
			{
				return this.state[ListViewItem.StateImageMaskSet] != 0;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x000CA347 File Offset: 0x000C8547
		// (set) Token: 0x06002B24 RID: 11044 RVA: 0x000CA35C File Offset: 0x000C855C
		internal bool StateSelected
		{
			get
			{
				return this.state[ListViewItem.StateSelectedSection] == 1;
			}
			set
			{
				this.state[ListViewItem.StateSelectedSection] = (value ? 1 : 0);
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002B25 RID: 11045 RVA: 0x000CA375 File Offset: 0x000C8575
		// (set) Token: 0x06002B26 RID: 11046 RVA: 0x000CA387 File Offset: 0x000C8587
		private int SubItemCount
		{
			get
			{
				return this.state[ListViewItem.SubItemCountSection];
			}
			set
			{
				this.state[ListViewItem.SubItemCountSection] = value;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x000CA39C File Offset: 0x000C859C
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ListViewItemSubItemsDescr")]
		[Editor("System.Windows.Forms.Design.ListViewSubItemCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public ListViewItem.ListViewSubItemCollection SubItems
		{
			get
			{
				if (this.SubItemCount == 0)
				{
					this.subItems = new ListViewItem.ListViewSubItem[1];
					this.subItems[0] = new ListViewItem.ListViewSubItem(this, string.Empty);
					this.SubItemCount = 1;
				}
				if (this.listViewSubItemCollection == null)
				{
					this.listViewSubItemCollection = new ListViewItem.ListViewSubItemCollection(this);
				}
				return this.listViewSubItemCollection;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x000CA3F1 File Offset: 0x000C85F1
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x000CA3F9 File Offset: 0x000C85F9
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

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x000CA402 File Offset: 0x000C8602
		// (set) Token: 0x06002B2B RID: 11051 RVA: 0x000CA41F File Offset: 0x000C861F
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRCategory("CatAppearance")]
		public string Text
		{
			get
			{
				if (this.SubItemCount == 0)
				{
					return string.Empty;
				}
				return this.subItems[0].Text;
			}
			set
			{
				this.SubItems[0].Text = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x000CA433 File Offset: 0x000C8633
		// (set) Token: 0x06002B2D RID: 11053 RVA: 0x000CA43C File Offset: 0x000C863C
		[SRCategory("CatAppearance")]
		[DefaultValue("")]
		public string ToolTipText
		{
			get
			{
				return this.toolTipText;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (WindowsFormsUtils.SafeCompareStrings(this.toolTipText, value, false))
				{
					return;
				}
				this.toolTipText = value;
				if (this.listView != null && this.listView.IsHandleCreated)
				{
					this.listView.ListViewItemToolTipChanged(this);
				}
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x000CA48B File Offset: 0x000C868B
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x000CA4A0 File Offset: 0x000C86A0
		[DefaultValue(true)]
		[SRCategory("CatAppearance")]
		public bool UseItemStyleForSubItems
		{
			get
			{
				return this.state[ListViewItem.StateWholeRowOneStyleSection] == 1;
			}
			set
			{
				this.state[ListViewItem.StateWholeRowOneStyleSection] = (value ? 1 : 0);
			}
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000CA4BC File Offset: 0x000C86BC
		public void BeginEdit()
		{
			if (this.Index >= 0)
			{
				ListView listView = this.ListView;
				if (!listView.LabelEdit)
				{
					throw new InvalidOperationException(SR.GetString("ListViewBeginEditFailed"));
				}
				if (!listView.Focused)
				{
					listView.FocusInternal();
				}
				UnsafeNativeMethods.SendMessage(new HandleRef(listView, listView.Handle), NativeMethods.LVM_EDITLABEL, this.Index, 0);
			}
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000CA520 File Offset: 0x000C8720
		public virtual object Clone()
		{
			ListViewItem.ListViewSubItem[] array = new ListViewItem.ListViewSubItem[this.SubItems.Count];
			for (int i = 0; i < this.SubItems.Count; i++)
			{
				ListViewItem.ListViewSubItem listViewSubItem = this.SubItems[i];
				array[i] = new ListViewItem.ListViewSubItem(null, listViewSubItem.Text, listViewSubItem.ForeColor, listViewSubItem.BackColor, listViewSubItem.Font);
				array[i].Tag = listViewSubItem.Tag;
			}
			Type type = base.GetType();
			ListViewItem listViewItem;
			if (type == typeof(ListViewItem))
			{
				listViewItem = new ListViewItem(array, this.ImageIndexer.Index);
			}
			else
			{
				listViewItem = (ListViewItem)Activator.CreateInstance(type);
			}
			listViewItem.subItems = array;
			listViewItem.ImageIndexer.Index = this.ImageIndexer.Index;
			listViewItem.SubItemCount = this.SubItemCount;
			listViewItem.Checked = this.Checked;
			listViewItem.UseItemStyleForSubItems = this.UseItemStyleForSubItems;
			listViewItem.Tag = this.Tag;
			if (!string.IsNullOrEmpty(this.ImageIndexer.Key))
			{
				listViewItem.ImageIndexer.Key = this.ImageIndexer.Key;
			}
			listViewItem.indentCount = this.indentCount;
			listViewItem.StateImageIndex = this.StateImageIndex;
			listViewItem.toolTipText = this.toolTipText;
			listViewItem.BackColor = this.BackColor;
			listViewItem.ForeColor = this.ForeColor;
			listViewItem.Font = this.Font;
			listViewItem.Text = this.Text;
			listViewItem.Group = this.Group;
			return listViewItem;
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x000CA6A7 File Offset: 0x000C88A7
		public virtual void EnsureVisible()
		{
			if (this.listView != null && this.listView.IsHandleCreated)
			{
				this.listView.EnsureVisible(this.Index);
			}
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000CA6D0 File Offset: 0x000C88D0
		public ListViewItem FindNearestItem(SearchDirectionHint searchDirection)
		{
			Rectangle bounds = this.Bounds;
			switch (searchDirection)
			{
			case SearchDirectionHint.Left:
				return this.ListView.FindNearestItem(searchDirection, bounds.Left, bounds.Top);
			case SearchDirectionHint.Up:
				return this.ListView.FindNearestItem(searchDirection, bounds.Left, bounds.Top);
			case SearchDirectionHint.Right:
				return this.ListView.FindNearestItem(searchDirection, bounds.Right, bounds.Top);
			case SearchDirectionHint.Down:
				return this.ListView.FindNearestItem(searchDirection, bounds.Left, bounds.Bottom);
			default:
				return null;
			}
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000CA76C File Offset: 0x000C896C
		public Rectangle GetBounds(ItemBoundsPortion portion)
		{
			if (this.listView != null && this.listView.IsHandleCreated)
			{
				return this.listView.GetItemRect(this.Index, portion);
			}
			return default(Rectangle);
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000CA7AC File Offset: 0x000C89AC
		public ListViewItem.ListViewSubItem GetSubItemAt(int x, int y)
		{
			if (this.listView == null || !this.listView.IsHandleCreated || this.listView.View != View.Details)
			{
				return null;
			}
			int num = -1;
			int num2 = -1;
			this.listView.GetSubItemAt(x, y, out num, out num2);
			if (num == this.Index && num2 != -1 && num2 < this.SubItems.Count)
			{
				return this.SubItems[num2];
			}
			return null;
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000CA81C File Offset: 0x000C8A1C
		internal void Host(ListView parent, int ID, int index)
		{
			this.ID = ID;
			this.listView = parent;
			if (index != -1)
			{
				this.UpdateStateToListView(index);
			}
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x000CA838 File Offset: 0x000C8A38
		internal void UpdateGroupFromName()
		{
			if (string.IsNullOrEmpty(this.groupName))
			{
				return;
			}
			ListViewGroup listViewGroup = this.listView.Groups[this.groupName];
			this.Group = listViewGroup;
			this.groupName = null;
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x000CA878 File Offset: 0x000C8A78
		internal void UpdateStateToListView(int index)
		{
			NativeMethods.LVITEM lvitem = default(NativeMethods.LVITEM);
			this.UpdateStateToListView(index, ref lvitem, true);
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x000CA898 File Offset: 0x000C8A98
		internal void UpdateStateToListView(int index, ref NativeMethods.LVITEM lvItem, bool updateOwner)
		{
			if (index == -1)
			{
				index = this.Index;
			}
			else
			{
				this.lastIndex = index;
			}
			int num = 0;
			int num2 = 0;
			if (this.StateSelected)
			{
				num |= 2;
				num2 |= 2;
			}
			if (this.SavedStateImageIndex > -1)
			{
				num |= this.SavedStateImageIndex + 1 << 12;
				num2 |= 61440;
			}
			lvItem.mask |= 8;
			lvItem.iItem = index;
			lvItem.stateMask |= num2;
			lvItem.state |= num;
			if (this.listView.GroupsEnabled)
			{
				lvItem.mask |= 256;
				lvItem.iGroupId = this.listView.GetNativeGroupId(this);
			}
			if (updateOwner)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this.listView, this.listView.Handle), NativeMethods.LVM_SETITEM, 0, ref lvItem);
			}
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x000CA96C File Offset: 0x000C8B6C
		internal void UpdateStateFromListView(int displayIndex, bool checkSelection)
		{
			if (this.listView != null && this.listView.IsHandleCreated && displayIndex != -1)
			{
				NativeMethods.LVITEM lvitem = default(NativeMethods.LVITEM);
				lvitem.mask = 268;
				if (checkSelection)
				{
					lvitem.stateMask = 2;
				}
				lvitem.stateMask |= 61440;
				if (lvitem.stateMask == 0)
				{
					return;
				}
				lvitem.iItem = displayIndex;
				UnsafeNativeMethods.SendMessage(new HandleRef(this.listView, this.listView.Handle), NativeMethods.LVM_GETITEM, 0, ref lvitem);
				if (checkSelection)
				{
					this.StateSelected = ((lvitem.state & 2) != 0);
				}
				this.SavedStateImageIndex = ((lvitem.state & 61440) >> 12) - 1;
				this.group = null;
				foreach (object obj in this.ListView.Groups)
				{
					ListViewGroup listViewGroup = (ListViewGroup)obj;
					if (listViewGroup.ID == lvitem.iGroupId)
					{
						this.group = listViewGroup;
						break;
					}
				}
			}
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x000CAA94 File Offset: 0x000C8C94
		internal void UnHost(bool checkSelection)
		{
			this.UnHost(this.Index, checkSelection);
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x000CAAA4 File Offset: 0x000C8CA4
		internal void UnHost(int displayIndex, bool checkSelection)
		{
			this.UpdateStateFromListView(displayIndex, checkSelection);
			if (this.listView != null && (this.listView.Site == null || !this.listView.Site.DesignMode) && this.group != null)
			{
				this.group.Items.Remove(this);
			}
			this.ID = -1;
			this.listView = null;
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000CAB07 File Offset: 0x000C8D07
		public virtual void Remove()
		{
			if (this.listView != null)
			{
				this.listView.Items.Remove(this);
			}
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000CAB24 File Offset: 0x000C8D24
		protected virtual void Deserialize(SerializationInfo info, StreamingContext context)
		{
			bool flag = false;
			string text = null;
			int num = -1;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "Text")
				{
					this.Text = info.GetString(serializationEntry.Name);
				}
				else if (serializationEntry.Name == "ImageIndex")
				{
					num = info.GetInt32(serializationEntry.Name);
				}
				else if (serializationEntry.Name == "ImageKey")
				{
					text = info.GetString(serializationEntry.Name);
				}
				else if (serializationEntry.Name == "SubItemCount")
				{
					this.SubItemCount = info.GetInt32(serializationEntry.Name);
					if (this.SubItemCount > 0)
					{
						flag = true;
					}
				}
				else if (serializationEntry.Name == "BackColor")
				{
					this.BackColor = (Color)info.GetValue(serializationEntry.Name, typeof(Color));
				}
				else if (serializationEntry.Name == "Checked")
				{
					this.Checked = info.GetBoolean(serializationEntry.Name);
				}
				else if (serializationEntry.Name == "Font")
				{
					this.Font = (Font)info.GetValue(serializationEntry.Name, typeof(Font));
				}
				else if (serializationEntry.Name == "ForeColor")
				{
					this.ForeColor = (Color)info.GetValue(serializationEntry.Name, typeof(Color));
				}
				else if (serializationEntry.Name == "UseItemStyleForSubItems")
				{
					this.UseItemStyleForSubItems = info.GetBoolean(serializationEntry.Name);
				}
				else if (serializationEntry.Name == "Group")
				{
					ListViewGroup listViewGroup = (ListViewGroup)info.GetValue(serializationEntry.Name, typeof(ListViewGroup));
					this.groupName = listViewGroup.Name;
				}
			}
			if (text != null)
			{
				this.ImageKey = text;
			}
			else if (num != -1)
			{
				this.ImageIndex = num;
			}
			if (flag)
			{
				ListViewItem.ListViewSubItem[] array = new ListViewItem.ListViewSubItem[this.SubItemCount];
				for (int i = 1; i < this.SubItemCount; i++)
				{
					ListViewItem.ListViewSubItem listViewSubItem = (ListViewItem.ListViewSubItem)info.GetValue("SubItem" + i.ToString(CultureInfo.InvariantCulture), typeof(ListViewItem.ListViewSubItem));
					listViewSubItem.owner = this;
					array[i] = listViewSubItem;
				}
				array[0] = this.subItems[0];
				this.subItems = array;
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000CADD0 File Offset: 0x000C8FD0
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		protected virtual void Serialize(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("Text", this.Text);
			info.AddValue("ImageIndex", this.ImageIndexer.Index);
			if (!string.IsNullOrEmpty(this.ImageIndexer.Key))
			{
				info.AddValue("ImageKey", this.ImageIndexer.Key);
			}
			if (this.SubItemCount > 1)
			{
				info.AddValue("SubItemCount", this.SubItemCount);
				for (int i = 1; i < this.SubItemCount; i++)
				{
					info.AddValue("SubItem" + i.ToString(CultureInfo.InvariantCulture), this.subItems[i], typeof(ListViewItem.ListViewSubItem));
				}
			}
			info.AddValue("BackColor", this.BackColor);
			info.AddValue("Checked", this.Checked);
			info.AddValue("Font", this.Font);
			info.AddValue("ForeColor", this.ForeColor);
			info.AddValue("UseItemStyleForSubItems", this.UseItemStyleForSubItems);
			if (this.Group != null)
			{
				info.AddValue("Group", this.Group);
			}
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x000CAEFD File Offset: 0x000C90FD
		internal void SetItemIndex(ListView listView, int index)
		{
			this.listView = listView;
			this.lastIndex = index;
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal bool ShouldSerializeText()
		{
			return false;
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000CAF0D File Offset: 0x000C910D
		private bool ShouldSerializePosition()
		{
			return !this.position.Equals(new Point(-1, -1));
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000CAF2F File Offset: 0x000C912F
		public override string ToString()
		{
			return "ListViewItem: {" + this.Text + "}";
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000CAF46 File Offset: 0x000C9146
		internal void InvalidateListView()
		{
			if (this.listView != null && this.listView.IsHandleCreated)
			{
				this.listView.Invalidate();
			}
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x000CAF68 File Offset: 0x000C9168
		internal void UpdateSubItems(int index)
		{
			this.UpdateSubItems(index, this.SubItemCount);
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x000CAF78 File Offset: 0x000C9178
		internal void UpdateSubItems(int index, int oldCount)
		{
			if (this.listView != null && this.listView.IsHandleCreated)
			{
				int subItemCount = this.SubItemCount;
				int index2 = this.Index;
				if (index != -1)
				{
					this.listView.SetItemText(index2, index, this.subItems[index].Text);
				}
				else
				{
					for (int i = 0; i < subItemCount; i++)
					{
						this.listView.SetItemText(index2, i, this.subItems[i].Text);
					}
				}
				for (int j = subItemCount; j < oldCount; j++)
				{
					this.listView.SetItemText(index2, j, string.Empty);
				}
			}
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000CB00C File Offset: 0x000C920C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.Serialize(info, context);
		}

		// Token: 0x04001272 RID: 4722
		private const int MAX_SUBITEMS = 4096;

		// Token: 0x04001273 RID: 4723
		private static readonly BitVector32.Section StateSelectedSection = BitVector32.CreateSection(1);

		// Token: 0x04001274 RID: 4724
		private static readonly BitVector32.Section StateImageMaskSet = BitVector32.CreateSection(1, ListViewItem.StateSelectedSection);

		// Token: 0x04001275 RID: 4725
		private static readonly BitVector32.Section StateWholeRowOneStyleSection = BitVector32.CreateSection(1, ListViewItem.StateImageMaskSet);

		// Token: 0x04001276 RID: 4726
		private static readonly BitVector32.Section SavedStateImageIndexSection = BitVector32.CreateSection(15, ListViewItem.StateWholeRowOneStyleSection);

		// Token: 0x04001277 RID: 4727
		private static readonly BitVector32.Section SubItemCountSection = BitVector32.CreateSection(4096, ListViewItem.SavedStateImageIndexSection);

		// Token: 0x04001278 RID: 4728
		private int indentCount;

		// Token: 0x04001279 RID: 4729
		private Point position = new Point(-1, -1);

		// Token: 0x0400127A RID: 4730
		internal ListView listView;

		// Token: 0x0400127B RID: 4731
		internal ListViewGroup group;

		// Token: 0x0400127C RID: 4732
		private string groupName;

		// Token: 0x0400127D RID: 4733
		private ListViewItem.ListViewSubItemCollection listViewSubItemCollection;

		// Token: 0x0400127E RID: 4734
		private ListViewItem.ListViewSubItem[] subItems;

		// Token: 0x0400127F RID: 4735
		private int lastIndex = -1;

		// Token: 0x04001280 RID: 4736
		internal int ID = -1;

		// Token: 0x04001281 RID: 4737
		private BitVector32 state;

		// Token: 0x04001282 RID: 4738
		private ListViewItem.ListViewItemImageIndexer imageIndexer;

		// Token: 0x04001283 RID: 4739
		private string toolTipText = string.Empty;

		// Token: 0x04001284 RID: 4740
		private object userData;

		// Token: 0x02000612 RID: 1554
		internal class ListViewItemImageIndexer : ImageList.Indexer
		{
			// Token: 0x06005DA6 RID: 23974 RVA: 0x001854F5 File Offset: 0x001836F5
			public ListViewItemImageIndexer(ListViewItem item)
			{
				this.owner = item;
			}

			// Token: 0x17001678 RID: 5752
			// (get) Token: 0x06005DA7 RID: 23975 RVA: 0x00185504 File Offset: 0x00183704
			// (set) Token: 0x06005DA8 RID: 23976 RVA: 0x0000704A File Offset: 0x0000524A
			public override ImageList ImageList
			{
				get
				{
					if (this.owner != null)
					{
						return this.owner.ImageList;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x04003A0E RID: 14862
			private ListViewItem owner;
		}

		// Token: 0x02000613 RID: 1555
		[TypeConverter(typeof(ListViewSubItemConverter))]
		[ToolboxItem(false)]
		[DesignTimeVisible(false)]
		[DefaultProperty("Text")]
		[Serializable]
		public class ListViewSubItem
		{
			// Token: 0x06005DA9 RID: 23977 RVA: 0x000027DB File Offset: 0x000009DB
			public ListViewSubItem()
			{
			}

			// Token: 0x06005DAA RID: 23978 RVA: 0x0018551B File Offset: 0x0018371B
			public ListViewSubItem(ListViewItem owner, string text)
			{
				this.owner = owner;
				this.text = text;
			}

			// Token: 0x06005DAB RID: 23979 RVA: 0x00185534 File Offset: 0x00183734
			public ListViewSubItem(ListViewItem owner, string text, Color foreColor, Color backColor, Font font)
			{
				this.owner = owner;
				this.text = text;
				this.style = new ListViewItem.ListViewSubItem.SubItemStyle();
				this.style.foreColor = foreColor;
				this.style.backColor = backColor;
				this.style.font = font;
			}

			// Token: 0x17001679 RID: 5753
			// (get) Token: 0x06005DAC RID: 23980 RVA: 0x00185588 File Offset: 0x00183788
			// (set) Token: 0x06005DAD RID: 23981 RVA: 0x001855EC File Offset: 0x001837EC
			public Color BackColor
			{
				get
				{
					if (this.style != null && this.style.backColor != Color.Empty)
					{
						return this.style.backColor;
					}
					if (this.owner != null && this.owner.listView != null)
					{
						return this.owner.listView.BackColor;
					}
					return SystemColors.Window;
				}
				set
				{
					if (this.style == null)
					{
						this.style = new ListViewItem.ListViewSubItem.SubItemStyle();
					}
					if (this.style.backColor != value)
					{
						this.style.backColor = value;
						if (this.owner != null)
						{
							this.owner.InvalidateListView();
						}
					}
				}
			}

			// Token: 0x1700167A RID: 5754
			// (get) Token: 0x06005DAE RID: 23982 RVA: 0x00185640 File Offset: 0x00183840
			[Browsable(false)]
			public Rectangle Bounds
			{
				get
				{
					if (this.owner != null && this.owner.listView != null && this.owner.listView.IsHandleCreated)
					{
						return this.owner.listView.GetSubItemRect(this.owner.Index, this.owner.SubItems.IndexOf(this));
					}
					return Rectangle.Empty;
				}
			}

			// Token: 0x1700167B RID: 5755
			// (get) Token: 0x06005DAF RID: 23983 RVA: 0x001856A6 File Offset: 0x001838A6
			internal bool CustomBackColor
			{
				get
				{
					return this.style != null && !this.style.backColor.IsEmpty;
				}
			}

			// Token: 0x1700167C RID: 5756
			// (get) Token: 0x06005DB0 RID: 23984 RVA: 0x001856C5 File Offset: 0x001838C5
			internal bool CustomFont
			{
				get
				{
					return this.style != null && this.style.font != null;
				}
			}

			// Token: 0x1700167D RID: 5757
			// (get) Token: 0x06005DB1 RID: 23985 RVA: 0x001856DF File Offset: 0x001838DF
			internal bool CustomForeColor
			{
				get
				{
					return this.style != null && !this.style.foreColor.IsEmpty;
				}
			}

			// Token: 0x1700167E RID: 5758
			// (get) Token: 0x06005DB2 RID: 23986 RVA: 0x001856FE File Offset: 0x001838FE
			internal bool CustomStyle
			{
				get
				{
					return this.style != null;
				}
			}

			// Token: 0x1700167F RID: 5759
			// (get) Token: 0x06005DB3 RID: 23987 RVA: 0x0018570C File Offset: 0x0018390C
			// (set) Token: 0x06005DB4 RID: 23988 RVA: 0x00185768 File Offset: 0x00183968
			[Localizable(true)]
			public Font Font
			{
				get
				{
					if (this.style != null && this.style.font != null)
					{
						return this.style.font;
					}
					if (this.owner != null && this.owner.listView != null)
					{
						return this.owner.listView.Font;
					}
					return Control.DefaultFont;
				}
				set
				{
					if (this.style == null)
					{
						this.style = new ListViewItem.ListViewSubItem.SubItemStyle();
					}
					if (this.style.font != value)
					{
						this.style.font = value;
						if (this.owner != null)
						{
							this.owner.InvalidateListView();
						}
					}
				}
			}

			// Token: 0x17001680 RID: 5760
			// (get) Token: 0x06005DB5 RID: 23989 RVA: 0x001857B8 File Offset: 0x001839B8
			// (set) Token: 0x06005DB6 RID: 23990 RVA: 0x0018581C File Offset: 0x00183A1C
			public Color ForeColor
			{
				get
				{
					if (this.style != null && this.style.foreColor != Color.Empty)
					{
						return this.style.foreColor;
					}
					if (this.owner != null && this.owner.listView != null)
					{
						return this.owner.listView.ForeColor;
					}
					return SystemColors.WindowText;
				}
				set
				{
					if (this.style == null)
					{
						this.style = new ListViewItem.ListViewSubItem.SubItemStyle();
					}
					if (this.style.foreColor != value)
					{
						this.style.foreColor = value;
						if (this.owner != null)
						{
							this.owner.InvalidateListView();
						}
					}
				}
			}

			// Token: 0x17001681 RID: 5761
			// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x0018586E File Offset: 0x00183A6E
			// (set) Token: 0x06005DB8 RID: 23992 RVA: 0x00185876 File Offset: 0x00183A76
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

			// Token: 0x17001682 RID: 5762
			// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x0018587F File Offset: 0x00183A7F
			// (set) Token: 0x06005DBA RID: 23994 RVA: 0x00185895 File Offset: 0x00183A95
			[Localizable(true)]
			public string Text
			{
				get
				{
					if (this.text != null)
					{
						return this.text;
					}
					return "";
				}
				set
				{
					this.text = value;
					if (this.owner != null)
					{
						this.owner.UpdateSubItems(-1);
					}
				}
			}

			// Token: 0x17001683 RID: 5763
			// (get) Token: 0x06005DBB RID: 23995 RVA: 0x001858B2 File Offset: 0x00183AB2
			// (set) Token: 0x06005DBC RID: 23996 RVA: 0x001858C8 File Offset: 0x00183AC8
			[Localizable(true)]
			public string Name
			{
				get
				{
					if (this.name != null)
					{
						return this.name;
					}
					return "";
				}
				set
				{
					this.name = value;
					if (this.owner != null)
					{
						this.owner.UpdateSubItems(-1);
					}
				}
			}

			// Token: 0x06005DBD RID: 23997 RVA: 0x0000704A File Offset: 0x0000524A
			[OnDeserializing]
			private void OnDeserializing(StreamingContext ctx)
			{
			}

			// Token: 0x06005DBE RID: 23998 RVA: 0x001858E5 File Offset: 0x00183AE5
			[OnDeserialized]
			private void OnDeserialized(StreamingContext ctx)
			{
				this.name = null;
				this.userData = null;
			}

			// Token: 0x06005DBF RID: 23999 RVA: 0x0000704A File Offset: 0x0000524A
			[OnSerializing]
			private void OnSerializing(StreamingContext ctx)
			{
			}

			// Token: 0x06005DC0 RID: 24000 RVA: 0x0000704A File Offset: 0x0000524A
			[OnSerialized]
			private void OnSerialized(StreamingContext ctx)
			{
			}

			// Token: 0x06005DC1 RID: 24001 RVA: 0x001858F5 File Offset: 0x00183AF5
			public void ResetStyle()
			{
				if (this.style != null)
				{
					this.style = null;
					if (this.owner != null)
					{
						this.owner.InvalidateListView();
					}
				}
			}

			// Token: 0x06005DC2 RID: 24002 RVA: 0x00185919 File Offset: 0x00183B19
			public override string ToString()
			{
				return "ListViewSubItem: {" + this.Text + "}";
			}

			// Token: 0x04003A0F RID: 14863
			[NonSerialized]
			internal ListViewItem owner;

			// Token: 0x04003A10 RID: 14864
			private string text;

			// Token: 0x04003A11 RID: 14865
			[OptionalField(VersionAdded = 2)]
			private string name;

			// Token: 0x04003A12 RID: 14866
			private ListViewItem.ListViewSubItem.SubItemStyle style;

			// Token: 0x04003A13 RID: 14867
			[OptionalField(VersionAdded = 2)]
			private object userData;

			// Token: 0x0200089A RID: 2202
			[Serializable]
			private class SubItemStyle
			{
				// Token: 0x040043FF RID: 17407
				public Color backColor = Color.Empty;

				// Token: 0x04004400 RID: 17408
				public Color foreColor = Color.Empty;

				// Token: 0x04004401 RID: 17409
				public Font font;
			}
		}

		// Token: 0x02000614 RID: 1556
		public class ListViewSubItemCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005DC3 RID: 24003 RVA: 0x00185930 File Offset: 0x00183B30
			public ListViewSubItemCollection(ListViewItem owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001684 RID: 5764
			// (get) Token: 0x06005DC4 RID: 24004 RVA: 0x00185946 File Offset: 0x00183B46
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.owner.SubItemCount;
				}
			}

			// Token: 0x17001685 RID: 5765
			// (get) Token: 0x06005DC5 RID: 24005 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001686 RID: 5766
			// (get) Token: 0x06005DC6 RID: 24006 RVA: 0x0000E244 File Offset: 0x0000C444
			bool ICollection.IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001687 RID: 5767
			// (get) Token: 0x06005DC7 RID: 24007 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001688 RID: 5768
			// (get) Token: 0x06005DC8 RID: 24008 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001689 RID: 5769
			public ListViewItem.ListViewSubItem this[int index]
			{
				get
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.owner.subItems[index];
				}
				set
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.owner.subItems[index] = value;
					this.owner.UpdateSubItems(index);
				}
			}

			// Token: 0x1700168A RID: 5770
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is ListViewItem.ListViewSubItem)
					{
						this[index] = (ListViewItem.ListViewSubItem)value;
						return;
					}
					throw new ArgumentException(SR.GetString("ListViewBadListViewSubItem"), "value");
				}
			}

			// Token: 0x1700168B RID: 5771
			public virtual ListViewItem.ListViewSubItem this[string key]
			{
				get
				{
					if (string.IsNullOrEmpty(key))
					{
						return null;
					}
					int index = this.IndexOfKey(key);
					if (this.IsValidIndex(index))
					{
						return this[index];
					}
					return null;
				}
			}

			// Token: 0x06005DCE RID: 24014 RVA: 0x00185A80 File Offset: 0x00183C80
			public ListViewItem.ListViewSubItem Add(ListViewItem.ListViewSubItem item)
			{
				this.EnsureSubItemSpace(1, -1);
				item.owner = this.owner;
				this.owner.subItems[this.owner.SubItemCount] = item;
				ListViewItem listViewItem = this.owner;
				ListViewItem listViewItem2 = this.owner;
				int subItemCount = listViewItem2.SubItemCount;
				listViewItem2.SubItemCount = subItemCount + 1;
				listViewItem.UpdateSubItems(subItemCount);
				return item;
			}

			// Token: 0x06005DCF RID: 24015 RVA: 0x00185ADC File Offset: 0x00183CDC
			public ListViewItem.ListViewSubItem Add(string text)
			{
				ListViewItem.ListViewSubItem listViewSubItem = new ListViewItem.ListViewSubItem(this.owner, text);
				this.Add(listViewSubItem);
				return listViewSubItem;
			}

			// Token: 0x06005DD0 RID: 24016 RVA: 0x00185B00 File Offset: 0x00183D00
			public ListViewItem.ListViewSubItem Add(string text, Color foreColor, Color backColor, Font font)
			{
				ListViewItem.ListViewSubItem listViewSubItem = new ListViewItem.ListViewSubItem(this.owner, text, foreColor, backColor, font);
				this.Add(listViewSubItem);
				return listViewSubItem;
			}

			// Token: 0x06005DD1 RID: 24017 RVA: 0x00185B28 File Offset: 0x00183D28
			public void AddRange(ListViewItem.ListViewSubItem[] items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.EnsureSubItemSpace(items.Length, -1);
				foreach (ListViewItem.ListViewSubItem listViewSubItem in items)
				{
					if (listViewSubItem != null)
					{
						ListViewItem.ListViewSubItem[] subItems = this.owner.subItems;
						ListViewItem listViewItem = this.owner;
						int subItemCount = listViewItem.SubItemCount;
						listViewItem.SubItemCount = subItemCount + 1;
						subItems[subItemCount] = listViewSubItem;
					}
				}
				this.owner.UpdateSubItems(-1);
			}

			// Token: 0x06005DD2 RID: 24018 RVA: 0x00185B94 File Offset: 0x00183D94
			public void AddRange(string[] items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.EnsureSubItemSpace(items.Length, -1);
				foreach (string text in items)
				{
					if (text != null)
					{
						ListViewItem.ListViewSubItem[] subItems = this.owner.subItems;
						ListViewItem listViewItem = this.owner;
						int subItemCount = listViewItem.SubItemCount;
						listViewItem.SubItemCount = subItemCount + 1;
						subItems[subItemCount] = new ListViewItem.ListViewSubItem(this.owner, text);
					}
				}
				this.owner.UpdateSubItems(-1);
			}

			// Token: 0x06005DD3 RID: 24019 RVA: 0x00185C0C File Offset: 0x00183E0C
			public void AddRange(string[] items, Color foreColor, Color backColor, Font font)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				this.EnsureSubItemSpace(items.Length, -1);
				foreach (string text in items)
				{
					if (text != null)
					{
						ListViewItem.ListViewSubItem[] subItems = this.owner.subItems;
						ListViewItem listViewItem = this.owner;
						int subItemCount = listViewItem.SubItemCount;
						listViewItem.SubItemCount = subItemCount + 1;
						subItems[subItemCount] = new ListViewItem.ListViewSubItem(this.owner, text, foreColor, backColor, font);
					}
				}
				this.owner.UpdateSubItems(-1);
			}

			// Token: 0x06005DD4 RID: 24020 RVA: 0x00185C86 File Offset: 0x00183E86
			int IList.Add(object item)
			{
				if (item is ListViewItem.ListViewSubItem)
				{
					return this.IndexOf(this.Add((ListViewItem.ListViewSubItem)item));
				}
				throw new ArgumentException(SR.GetString("ListViewSubItemCollectionInvalidArgument"));
			}

			// Token: 0x06005DD5 RID: 24021 RVA: 0x00185CB4 File Offset: 0x00183EB4
			public void Clear()
			{
				int subItemCount = this.owner.SubItemCount;
				if (subItemCount > 0)
				{
					this.owner.SubItemCount = 0;
					this.owner.UpdateSubItems(-1, subItemCount);
				}
			}

			// Token: 0x06005DD6 RID: 24022 RVA: 0x00185CEA File Offset: 0x00183EEA
			public bool Contains(ListViewItem.ListViewSubItem subItem)
			{
				return this.IndexOf(subItem) != -1;
			}

			// Token: 0x06005DD7 RID: 24023 RVA: 0x00185CF9 File Offset: 0x00183EF9
			bool IList.Contains(object subItem)
			{
				return subItem is ListViewItem.ListViewSubItem && this.Contains((ListViewItem.ListViewSubItem)subItem);
			}

			// Token: 0x06005DD8 RID: 24024 RVA: 0x00185D11 File Offset: 0x00183F11
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x06005DD9 RID: 24025 RVA: 0x00185D20 File Offset: 0x00183F20
			private void EnsureSubItemSpace(int size, int index)
			{
				if (this.owner.SubItemCount == 4096)
				{
					throw new InvalidOperationException(SR.GetString("ErrorCollectionFull"));
				}
				if (this.owner.SubItemCount + size <= this.owner.subItems.Length)
				{
					if (index != -1)
					{
						for (int i = this.owner.SubItemCount - 1; i >= index; i--)
						{
							this.owner.subItems[i + size] = this.owner.subItems[i];
						}
					}
					return;
				}
				if (this.owner.subItems == null)
				{
					int num = (size > 4) ? size : 4;
					this.owner.subItems = new ListViewItem.ListViewSubItem[num];
					return;
				}
				int num2 = this.owner.subItems.Length * 2;
				while (num2 - this.owner.SubItemCount < size)
				{
					num2 *= 2;
				}
				ListViewItem.ListViewSubItem[] array = new ListViewItem.ListViewSubItem[num2];
				if (index != -1)
				{
					Array.Copy(this.owner.subItems, 0, array, 0, index);
					Array.Copy(this.owner.subItems, index, array, index + size, this.owner.SubItemCount - index);
				}
				else
				{
					Array.Copy(this.owner.subItems, array, this.owner.SubItemCount);
				}
				this.owner.subItems = array;
			}

			// Token: 0x06005DDA RID: 24026 RVA: 0x00185E60 File Offset: 0x00184060
			public int IndexOf(ListViewItem.ListViewSubItem subItem)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this.owner.subItems[i] == subItem)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06005DDB RID: 24027 RVA: 0x00185E91 File Offset: 0x00184091
			int IList.IndexOf(object subItem)
			{
				if (subItem is ListViewItem.ListViewSubItem)
				{
					return this.IndexOf((ListViewItem.ListViewSubItem)subItem);
				}
				return -1;
			}

			// Token: 0x06005DDC RID: 24028 RVA: 0x00185EAC File Offset: 0x001840AC
			public virtual int IndexOfKey(string key)
			{
				if (string.IsNullOrEmpty(key))
				{
					return -1;
				}
				if (this.IsValidIndex(this.lastAccessedIndex) && WindowsFormsUtils.SafeCompareStrings(this[this.lastAccessedIndex].Name, key, true))
				{
					return this.lastAccessedIndex;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (WindowsFormsUtils.SafeCompareStrings(this[i].Name, key, true))
					{
						this.lastAccessedIndex = i;
						return i;
					}
				}
				this.lastAccessedIndex = -1;
				return -1;
			}

			// Token: 0x06005DDD RID: 24029 RVA: 0x00185F29 File Offset: 0x00184129
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06005DDE RID: 24030 RVA: 0x00185F3C File Offset: 0x0018413C
			public void Insert(int index, ListViewItem.ListViewSubItem item)
			{
				if (index < 0 || index > this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				item.owner = this.owner;
				this.EnsureSubItemSpace(1, index);
				this.owner.subItems[index] = item;
				ListViewItem listViewItem = this.owner;
				int subItemCount = listViewItem.SubItemCount;
				listViewItem.SubItemCount = subItemCount + 1;
				this.owner.UpdateSubItems(-1);
			}

			// Token: 0x06005DDF RID: 24031 RVA: 0x00185FA4 File Offset: 0x001841A4
			void IList.Insert(int index, object item)
			{
				if (item is ListViewItem.ListViewSubItem)
				{
					this.Insert(index, (ListViewItem.ListViewSubItem)item);
					return;
				}
				throw new ArgumentException(SR.GetString("ListViewBadListViewSubItem"), "item");
			}

			// Token: 0x06005DE0 RID: 24032 RVA: 0x00185FD0 File Offset: 0x001841D0
			public void Remove(ListViewItem.ListViewSubItem item)
			{
				int num = this.IndexOf(item);
				if (num != -1)
				{
					this.RemoveAt(num);
				}
			}

			// Token: 0x06005DE1 RID: 24033 RVA: 0x00185FF0 File Offset: 0x001841F0
			void IList.Remove(object item)
			{
				if (item is ListViewItem.ListViewSubItem)
				{
					this.Remove((ListViewItem.ListViewSubItem)item);
				}
			}

			// Token: 0x06005DE2 RID: 24034 RVA: 0x00186008 File Offset: 0x00184208
			public void RemoveAt(int index)
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				for (int i = index + 1; i < this.owner.SubItemCount; i++)
				{
					this.owner.subItems[i - 1] = this.owner.subItems[i];
				}
				int subItemCount = this.owner.SubItemCount;
				ListViewItem listViewItem = this.owner;
				int subItemCount2 = listViewItem.SubItemCount;
				listViewItem.SubItemCount = subItemCount2 - 1;
				this.owner.subItems[this.owner.SubItemCount] = null;
				this.owner.UpdateSubItems(-1, subItemCount);
			}

			// Token: 0x06005DE3 RID: 24035 RVA: 0x001860A8 File Offset: 0x001842A8
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x06005DE4 RID: 24036 RVA: 0x001860CD File Offset: 0x001842CD
			void ICollection.CopyTo(Array dest, int index)
			{
				if (this.Count > 0)
				{
					Array.Copy(this.owner.subItems, 0, dest, index, this.Count);
				}
			}

			// Token: 0x06005DE5 RID: 24037 RVA: 0x001860F1 File Offset: 0x001842F1
			public IEnumerator GetEnumerator()
			{
				if (this.owner.subItems != null)
				{
					return new WindowsFormsUtils.ArraySubsetEnumerator(this.owner.subItems, this.owner.SubItemCount);
				}
				return new ListViewItem.ListViewSubItem[0].GetEnumerator();
			}

			// Token: 0x04003A14 RID: 14868
			private ListViewItem owner;

			// Token: 0x04003A15 RID: 14869
			private int lastAccessedIndex = -1;
		}
	}
}
