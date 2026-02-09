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
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000400 RID: 1024
	[TypeConverter(typeof(TreeNodeConverter))]
	[DefaultProperty("Text")]
	[Serializable]
	public class TreeNode : MarshalByRefObject, ICloneable, ISerializable
	{
		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x0012A361 File Offset: 0x00128561
		internal TreeNode.TreeNodeImageIndexer ImageIndexer
		{
			get
			{
				if (this.imageIndexer == null)
				{
					this.imageIndexer = new TreeNode.TreeNodeImageIndexer(this, TreeNode.TreeNodeImageIndexer.ImageListType.Default);
				}
				return this.imageIndexer;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x0012A37E File Offset: 0x0012857E
		internal TreeNode.TreeNodeImageIndexer SelectedImageIndexer
		{
			get
			{
				if (this.selectedImageIndexer == null)
				{
					this.selectedImageIndexer = new TreeNode.TreeNodeImageIndexer(this, TreeNode.TreeNodeImageIndexer.ImageListType.Default);
				}
				return this.selectedImageIndexer;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060045DF RID: 17887 RVA: 0x0012A39B File Offset: 0x0012859B
		internal TreeNode.TreeNodeImageIndexer StateImageIndexer
		{
			get
			{
				if (this.stateImageIndexer == null)
				{
					this.stateImageIndexer = new TreeNode.TreeNodeImageIndexer(this, TreeNode.TreeNodeImageIndexer.ImageListType.State);
				}
				return this.stateImageIndexer;
			}
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x0012A3B8 File Offset: 0x001285B8
		public TreeNode()
		{
			this.treeNodeState = default(BitVector32);
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x0012A3D7 File Offset: 0x001285D7
		internal TreeNode(TreeView treeView) : this()
		{
			this.treeView = treeView;
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x0012A3E6 File Offset: 0x001285E6
		public TreeNode(string text) : this()
		{
			this.text = text;
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x0012A3F5 File Offset: 0x001285F5
		public TreeNode(string text, TreeNode[] children) : this()
		{
			this.text = text;
			this.Nodes.AddRange(children);
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x0012A410 File Offset: 0x00128610
		public TreeNode(string text, int imageIndex, int selectedImageIndex) : this()
		{
			this.text = text;
			this.ImageIndexer.Index = imageIndex;
			this.SelectedImageIndexer.Index = selectedImageIndex;
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x0012A437 File Offset: 0x00128637
		public TreeNode(string text, int imageIndex, int selectedImageIndex, TreeNode[] children) : this()
		{
			this.text = text;
			this.ImageIndexer.Index = imageIndex;
			this.SelectedImageIndexer.Index = selectedImageIndex;
			this.Nodes.AddRange(children);
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x0012A46B File Offset: 0x0012866B
		protected TreeNode(SerializationInfo serializationInfo, StreamingContext context) : this()
		{
			this.Deserialize(serializationInfo, context);
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x0012A47B File Offset: 0x0012867B
		// (set) Token: 0x060045E8 RID: 17896 RVA: 0x0012A498 File Offset: 0x00128698
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeBackColorDescr")]
		public Color BackColor
		{
			get
			{
				if (this.propBag == null)
				{
					return Color.Empty;
				}
				return this.propBag.BackColor;
			}
			set
			{
				Color backColor = this.BackColor;
				if (value.IsEmpty)
				{
					if (this.propBag != null)
					{
						this.propBag.BackColor = Color.Empty;
						this.RemovePropBagIfEmpty();
					}
					if (!backColor.IsEmpty)
					{
						this.InvalidateHostTree();
					}
					return;
				}
				if (this.propBag == null)
				{
					this.propBag = new OwnerDrawPropertyBag();
				}
				this.propBag.BackColor = value;
				if (!value.Equals(backColor))
				{
					this.InvalidateHostTree();
				}
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x0012A520 File Offset: 0x00128720
		[Browsable(false)]
		public unsafe Rectangle Bounds
		{
			get
			{
				TreeView treeView = this.TreeView;
				if (treeView == null || treeView.IsDisposed)
				{
					return Rectangle.Empty;
				}
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				*(IntPtr*)(&rect.left) = this.Handle;
				if ((int)UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4356, 1, ref rect) == 0)
				{
					return Rectangle.Empty;
				}
				return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x0012A5A0 File Offset: 0x001287A0
		internal unsafe Rectangle RowBounds
		{
			get
			{
				TreeView treeView = this.TreeView;
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				*(IntPtr*)(&rect.left) = this.Handle;
				if (treeView == null || treeView.IsDisposed)
				{
					return Rectangle.Empty;
				}
				if ((int)UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4356, 0, ref rect) == 0)
				{
					return Rectangle.Empty;
				}
				return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x0012A61F File Offset: 0x0012881F
		// (set) Token: 0x060045EC RID: 17900 RVA: 0x0012A62D File Offset: 0x0012882D
		internal bool CheckedStateInternal
		{
			get
			{
				return this.treeNodeState[1];
			}
			set
			{
				this.treeNodeState[1] = value;
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x0012A63C File Offset: 0x0012883C
		// (set) Token: 0x060045EE RID: 17902 RVA: 0x0012A644 File Offset: 0x00128844
		internal bool CheckedInternal
		{
			get
			{
				return this.CheckedStateInternal;
			}
			set
			{
				this.CheckedStateInternal = value;
				if (this.handle == IntPtr.Zero)
				{
					return;
				}
				TreeView treeView = this.TreeView;
				if (treeView == null || !treeView.IsHandleCreated || treeView.IsDisposed)
				{
					return;
				}
				NativeMethods.TV_ITEM tv_ITEM = default(NativeMethods.TV_ITEM);
				tv_ITEM.mask = 24;
				tv_ITEM.hItem = this.handle;
				tv_ITEM.stateMask = 61440;
				tv_ITEM.state |= (value ? 8192 : 4096);
				UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_SETITEM, 0, ref tv_ITEM);
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x0012A6E4 File Offset: 0x001288E4
		// (set) Token: 0x060045F0 RID: 17904 RVA: 0x0012A6EC File Offset: 0x001288EC
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeCheckedDescr")]
		[DefaultValue(false)]
		public bool Checked
		{
			get
			{
				return this.CheckedInternal;
			}
			set
			{
				TreeView treeView = this.TreeView;
				if (treeView != null)
				{
					if (!treeView.TreeViewBeforeCheck(this, TreeViewAction.Unknown))
					{
						this.CheckedInternal = value;
						treeView.TreeViewAfterCheck(this, TreeViewAction.Unknown);
						return;
					}
				}
				else
				{
					this.CheckedInternal = value;
				}
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x060045F1 RID: 17905 RVA: 0x0012A726 File Offset: 0x00128926
		// (set) Token: 0x060045F2 RID: 17906 RVA: 0x0012A72E File Offset: 0x0012892E
		[SRCategory("CatBehavior")]
		[DefaultValue(null)]
		[SRDescription("ControlContextMenuDescr")]
		public virtual ContextMenu ContextMenu
		{
			get
			{
				return this.contextMenu;
			}
			set
			{
				this.contextMenu = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x060045F3 RID: 17907 RVA: 0x0012A737 File Offset: 0x00128937
		// (set) Token: 0x060045F4 RID: 17908 RVA: 0x0012A73F File Offset: 0x0012893F
		[SRCategory("CatBehavior")]
		[DefaultValue(null)]
		[SRDescription("ControlContextMenuDescr")]
		public virtual ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return this.contextMenuStrip;
			}
			set
			{
				this.contextMenuStrip = value;
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x0012A748 File Offset: 0x00128948
		[Browsable(false)]
		public TreeNode FirstNode
		{
			get
			{
				if (this.childCount == 0)
				{
					return null;
				}
				return this.children[0];
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x060045F6 RID: 17910 RVA: 0x0012A75C File Offset: 0x0012895C
		private TreeNode FirstVisibleParent
		{
			get
			{
				TreeNode treeNode = this;
				while (treeNode != null && treeNode.Bounds.IsEmpty)
				{
					treeNode = treeNode.Parent;
				}
				return treeNode;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x0012A788 File Offset: 0x00128988
		// (set) Token: 0x060045F8 RID: 17912 RVA: 0x0012A7A4 File Offset: 0x001289A4
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeForeColorDescr")]
		public Color ForeColor
		{
			get
			{
				if (this.propBag == null)
				{
					return Color.Empty;
				}
				return this.propBag.ForeColor;
			}
			set
			{
				Color foreColor = this.ForeColor;
				if (value.IsEmpty)
				{
					if (this.propBag != null)
					{
						this.propBag.ForeColor = Color.Empty;
						this.RemovePropBagIfEmpty();
					}
					if (!foreColor.IsEmpty)
					{
						this.InvalidateHostTree();
					}
					return;
				}
				if (this.propBag == null)
				{
					this.propBag = new OwnerDrawPropertyBag();
				}
				this.propBag.ForeColor = value;
				if (!value.Equals(foreColor))
				{
					this.InvalidateHostTree();
				}
			}
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x0012A82C File Offset: 0x00128A2C
		[Browsable(false)]
		public string FullPath
		{
			get
			{
				TreeView treeView = this.TreeView;
				if (treeView != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					this.GetFullPath(stringBuilder, treeView.PathSeparator);
					return stringBuilder.ToString();
				}
				throw new InvalidOperationException(SR.GetString("TreeNodeNoParent"));
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x060045FA RID: 17914 RVA: 0x0012A86C File Offset: 0x00128A6C
		[Browsable(false)]
		public IntPtr Handle
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					this.TreeView.CreateControl();
				}
				return this.handle;
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x0012A891 File Offset: 0x00128A91
		// (set) Token: 0x060045FC RID: 17916 RVA: 0x0012A89E File Offset: 0x00128A9E
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeImageIndexDescr")]
		[TypeConverter(typeof(TreeViewImageIndexConverter))]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(-1)]
		[RelatedImageList("TreeView.ImageList")]
		public int ImageIndex
		{
			get
			{
				return this.ImageIndexer.Index;
			}
			set
			{
				this.ImageIndexer.Index = value;
				this.UpdateNode(2);
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x060045FD RID: 17917 RVA: 0x0012A8B3 File Offset: 0x00128AB3
		// (set) Token: 0x060045FE RID: 17918 RVA: 0x0012A8C0 File Offset: 0x00128AC0
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeImageKeyDescr")]
		[TypeConverter(typeof(TreeViewImageKeyConverter))]
		[DefaultValue("")]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[RelatedImageList("TreeView.ImageList")]
		public string ImageKey
		{
			get
			{
				return this.ImageIndexer.Key;
			}
			set
			{
				this.ImageIndexer.Key = value;
				this.UpdateNode(2);
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x060045FF RID: 17919 RVA: 0x0012A8D5 File Offset: 0x00128AD5
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeIndexDescr")]
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x0012A8E0 File Offset: 0x00128AE0
		[Browsable(false)]
		public bool IsEditing
		{
			get
			{
				TreeView treeView = this.TreeView;
				return treeView != null && treeView.editNode == this;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06004601 RID: 17921 RVA: 0x0012A902 File Offset: 0x00128B02
		[Browsable(false)]
		public bool IsExpanded
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					return this.expandOnRealization;
				}
				return (this.State & 32) != 0;
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06004602 RID: 17922 RVA: 0x0012A929 File Offset: 0x00128B29
		[Browsable(false)]
		public bool IsSelected
		{
			get
			{
				return !(this.handle == IntPtr.Zero) && (this.State & 2) != 0;
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06004603 RID: 17923 RVA: 0x0012A94C File Offset: 0x00128B4C
		[Browsable(false)]
		public unsafe bool IsVisible
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					return false;
				}
				TreeView treeView = this.TreeView;
				if (treeView.IsDisposed)
				{
					return false;
				}
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				*(IntPtr*)(&rect.left) = this.Handle;
				bool flag = (int)UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4356, 1, ref rect) != 0;
				if (flag)
				{
					Size clientSize = treeView.ClientSize;
					flag = (rect.bottom > 0 && rect.right > 0 && rect.top < clientSize.Height && rect.left < clientSize.Width);
				}
				return flag;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x0012A9F6 File Offset: 0x00128BF6
		[Browsable(false)]
		public TreeNode LastNode
		{
			get
			{
				if (this.childCount == 0)
				{
					return null;
				}
				return this.children[this.childCount - 1];
			}
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x0012AA11 File Offset: 0x00128C11
		[Browsable(false)]
		public int Level
		{
			get
			{
				if (this.Parent == null)
				{
					return 0;
				}
				return this.Parent.Level + 1;
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x0012AA2A File Offset: 0x00128C2A
		[Browsable(false)]
		public TreeNode NextNode
		{
			get
			{
				if (this.index + 1 < this.parent.Nodes.Count)
				{
					return this.parent.Nodes[this.index + 1];
				}
				return null;
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06004607 RID: 17927 RVA: 0x0012AA60 File Offset: 0x00128C60
		[Browsable(false)]
		public TreeNode NextVisibleNode
		{
			get
			{
				TreeView treeView = this.TreeView;
				if (treeView == null || treeView.IsDisposed)
				{
					return null;
				}
				TreeNode firstVisibleParent = this.FirstVisibleParent;
				if (firstVisibleParent != null)
				{
					IntPtr value = UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4362, 6, firstVisibleParent.Handle);
					if (value != IntPtr.Zero)
					{
						return treeView.NodeFromHandle(value);
					}
				}
				return null;
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06004608 RID: 17928 RVA: 0x0012AABF File Offset: 0x00128CBF
		// (set) Token: 0x06004609 RID: 17929 RVA: 0x0012AAD8 File Offset: 0x00128CD8
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeNodeFontDescr")]
		[DefaultValue(null)]
		public Font NodeFont
		{
			get
			{
				if (this.propBag == null)
				{
					return null;
				}
				return this.propBag.Font;
			}
			set
			{
				Font nodeFont = this.NodeFont;
				if (value == null)
				{
					if (this.propBag != null)
					{
						this.propBag.Font = null;
						this.RemovePropBagIfEmpty();
					}
					if (nodeFont != null)
					{
						this.InvalidateHostTree();
					}
					return;
				}
				if (this.propBag == null)
				{
					this.propBag = new OwnerDrawPropertyBag();
				}
				this.propBag.Font = value;
				if (!value.Equals(nodeFont))
				{
					this.InvalidateHostTree();
				}
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x0012AB41 File Offset: 0x00128D41
		[ListBindable(false)]
		[Browsable(false)]
		public TreeNodeCollection Nodes
		{
			get
			{
				if (this.nodes == null)
				{
					this.nodes = new TreeNodeCollection(this);
				}
				return this.nodes;
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x0600460B RID: 17931 RVA: 0x0012AB60 File Offset: 0x00128D60
		[Browsable(false)]
		public TreeNode Parent
		{
			get
			{
				TreeView treeView = this.TreeView;
				if (treeView != null && this.parent == treeView.root)
				{
					return null;
				}
				return this.parent;
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x0012AB90 File Offset: 0x00128D90
		[Browsable(false)]
		public TreeNode PrevNode
		{
			get
			{
				int num = this.index;
				int fixedIndex = this.parent.Nodes.FixedIndex;
				if (fixedIndex > 0)
				{
					num = fixedIndex;
				}
				if (num > 0 && num <= this.parent.Nodes.Count)
				{
					return this.parent.Nodes[num - 1];
				}
				return null;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x0600460D RID: 17933 RVA: 0x0012ABE8 File Offset: 0x00128DE8
		[Browsable(false)]
		public TreeNode PrevVisibleNode
		{
			get
			{
				TreeNode firstVisibleParent = this.FirstVisibleParent;
				TreeView treeView = this.TreeView;
				if (firstVisibleParent != null)
				{
					if (treeView == null || treeView.IsDisposed)
					{
						return null;
					}
					IntPtr value = UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4362, 7, firstVisibleParent.Handle);
					if (value != IntPtr.Zero)
					{
						return treeView.NodeFromHandle(value);
					}
				}
				return null;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x0600460E RID: 17934 RVA: 0x0012AC47 File Offset: 0x00128E47
		// (set) Token: 0x0600460F RID: 17935 RVA: 0x0012AC54 File Offset: 0x00128E54
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeSelectedImageIndexDescr")]
		[TypeConverter(typeof(TreeViewImageIndexConverter))]
		[DefaultValue(-1)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RelatedImageList("TreeView.ImageList")]
		public int SelectedImageIndex
		{
			get
			{
				return this.SelectedImageIndexer.Index;
			}
			set
			{
				this.SelectedImageIndexer.Index = value;
				this.UpdateNode(32);
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x0012AC6A File Offset: 0x00128E6A
		// (set) Token: 0x06004611 RID: 17937 RVA: 0x0012AC77 File Offset: 0x00128E77
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeSelectedImageKeyDescr")]
		[TypeConverter(typeof(TreeViewImageKeyConverter))]
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RelatedImageList("TreeView.ImageList")]
		public string SelectedImageKey
		{
			get
			{
				return this.SelectedImageIndexer.Key;
			}
			set
			{
				this.SelectedImageIndexer.Key = value;
				this.UpdateNode(32);
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06004612 RID: 17938 RVA: 0x0012AC90 File Offset: 0x00128E90
		internal int State
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					return 0;
				}
				TreeView treeView = this.TreeView;
				if (treeView == null || treeView.IsDisposed)
				{
					return 0;
				}
				NativeMethods.TV_ITEM tv_ITEM = default(NativeMethods.TV_ITEM);
				tv_ITEM.hItem = this.Handle;
				tv_ITEM.mask = 24;
				tv_ITEM.stateMask = 34;
				UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_GETITEM, 0, ref tv_ITEM);
				return tv_ITEM.state;
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06004613 RID: 17939 RVA: 0x0012AD0C File Offset: 0x00128F0C
		// (set) Token: 0x06004614 RID: 17940 RVA: 0x0012AD19 File Offset: 0x00128F19
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeStateImageKeyDescr")]
		[TypeConverter(typeof(ImageKeyConverter))]
		[DefaultValue("")]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[RelatedImageList("TreeView.StateImageList")]
		public string StateImageKey
		{
			get
			{
				return this.StateImageIndexer.Key;
			}
			set
			{
				if (this.StateImageIndexer.Key != value)
				{
					this.StateImageIndexer.Key = value;
					if (this.treeView != null && !this.treeView.CheckBoxes)
					{
						this.UpdateNode(8);
					}
				}
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x0012AD56 File Offset: 0x00128F56
		// (set) Token: 0x06004616 RID: 17942 RVA: 0x0012AD7C File Offset: 0x00128F7C
		[Localizable(true)]
		[TypeConverter(typeof(NoneExcludedImageIndexConverter))]
		[DefaultValue(-1)]
		[SRCategory("CatBehavior")]
		[SRDescription("TreeNodeStateImageIndexDescr")]
		[Editor("System.Windows.Forms.Design.ImageIndexEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[RelatedImageList("TreeView.StateImageList")]
		public int StateImageIndex
		{
			get
			{
				if (this.treeView != null && this.treeView.StateImageList != null)
				{
					return this.StateImageIndexer.Index;
				}
				return -1;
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
				this.StateImageIndexer.Index = value;
				if (this.treeView != null && !this.treeView.CheckBoxes)
				{
					this.UpdateNode(8);
				}
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x0012ADEC File Offset: 0x00128FEC
		// (set) Token: 0x06004618 RID: 17944 RVA: 0x0012ADF4 File Offset: 0x00128FF4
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

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x0012ADFD File Offset: 0x00128FFD
		// (set) Token: 0x0600461A RID: 17946 RVA: 0x0012AE13 File Offset: 0x00129013
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeTextDescr")]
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
				this.UpdateNode(1);
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x0012AE23 File Offset: 0x00129023
		// (set) Token: 0x0600461C RID: 17948 RVA: 0x0012AE2B File Offset: 0x0012902B
		[Localizable(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeToolTipTextDescr")]
		[DefaultValue("")]
		public string ToolTipText
		{
			get
			{
				return this.toolTipText;
			}
			set
			{
				this.toolTipText = value;
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600461D RID: 17949 RVA: 0x0012AE34 File Offset: 0x00129034
		// (set) Token: 0x0600461E RID: 17950 RVA: 0x0012AE4A File Offset: 0x0012904A
		[SRCategory("CatAppearance")]
		[SRDescription("TreeNodeNodeNameDescr")]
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
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600461F RID: 17951 RVA: 0x0012AE53 File Offset: 0x00129053
		[Browsable(false)]
		public TreeView TreeView
		{
			get
			{
				if (this.treeView == null)
				{
					this.treeView = this.FindTreeView();
				}
				return this.treeView;
			}
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x0012AE70 File Offset: 0x00129070
		internal int AddSorted(TreeNode node)
		{
			int result = 0;
			string @string = node.Text;
			TreeView treeView = this.TreeView;
			if (this.childCount > 0)
			{
				if (treeView.TreeViewNodeSorter == null)
				{
					CompareInfo compareInfo = Application.CurrentCulture.CompareInfo;
					if (compareInfo.Compare(this.children[this.childCount - 1].Text, @string) <= 0)
					{
						result = this.childCount;
					}
					else
					{
						int i = 0;
						int num = this.childCount;
						while (i < num)
						{
							int num2 = (i + num) / 2;
							if (compareInfo.Compare(this.children[num2].Text, @string) <= 0)
							{
								i = num2 + 1;
							}
							else
							{
								num = num2;
							}
						}
						result = i;
					}
				}
				else
				{
					IComparer treeViewNodeSorter = treeView.TreeViewNodeSorter;
					int i = 0;
					int num = this.childCount;
					while (i < num)
					{
						int num2 = (i + num) / 2;
						if (treeViewNodeSorter.Compare(this.children[num2], node) <= 0)
						{
							i = num2 + 1;
						}
						else
						{
							num = num2;
						}
					}
					result = i;
				}
			}
			node.SortChildren(treeView);
			this.InsertNodeAt(result, node);
			return result;
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x0012AF5F File Offset: 0x0012915F
		public static TreeNode FromHandle(TreeView tree, IntPtr handle)
		{
			IntSecurity.ControlFromHandleOrLocation.Demand();
			return tree.NodeFromHandle(handle);
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x0012AF74 File Offset: 0x00129174
		private void SortChildren(TreeView parentTreeView)
		{
			if (this.childCount > 0)
			{
				TreeNode[] array = new TreeNode[this.childCount];
				if (parentTreeView == null || parentTreeView.TreeViewNodeSorter == null)
				{
					CompareInfo compareInfo = Application.CurrentCulture.CompareInfo;
					for (int i = 0; i < this.childCount; i++)
					{
						int num = -1;
						for (int j = 0; j < this.childCount; j++)
						{
							if (this.children[j] != null)
							{
								if (num == -1)
								{
									num = j;
								}
								else if (compareInfo.Compare(this.children[j].Text, this.children[num].Text) <= 0)
								{
									num = j;
								}
							}
						}
						array[i] = this.children[num];
						this.children[num] = null;
						array[i].index = i;
						array[i].SortChildren(parentTreeView);
					}
					this.children = array;
					return;
				}
				IComparer treeViewNodeSorter = parentTreeView.TreeViewNodeSorter;
				for (int k = 0; k < this.childCount; k++)
				{
					int num2 = -1;
					for (int l = 0; l < this.childCount; l++)
					{
						if (this.children[l] != null)
						{
							if (num2 == -1)
							{
								num2 = l;
							}
							else if (treeViewNodeSorter.Compare(this.children[l], this.children[num2]) <= 0)
							{
								num2 = l;
							}
						}
					}
					array[k] = this.children[num2];
					this.children[num2] = null;
					array[k].index = k;
					array[k].SortChildren(parentTreeView);
				}
				this.children = array;
			}
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x0012B0EC File Offset: 0x001292EC
		public void BeginEdit()
		{
			if (this.handle != IntPtr.Zero)
			{
				TreeView treeView = this.TreeView;
				if (!treeView.LabelEdit)
				{
					throw new InvalidOperationException(SR.GetString("TreeNodeBeginEditFailed"));
				}
				if (!treeView.Focused)
				{
					treeView.FocusInternal();
				}
				UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_EDITLABEL, 0, this.handle);
			}
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x0012B158 File Offset: 0x00129358
		internal void Clear()
		{
			bool flag = false;
			TreeView treeView = this.TreeView;
			try
			{
				if (treeView != null)
				{
					treeView.nodesCollectionClear = true;
					if (treeView != null && this.childCount > 200)
					{
						flag = true;
						treeView.BeginUpdate();
					}
				}
				while (this.childCount > 0)
				{
					this.children[this.childCount - 1].Remove(true);
				}
				this.children = null;
				if (treeView != null && flag)
				{
					treeView.EndUpdate();
				}
			}
			finally
			{
				if (treeView != null)
				{
					treeView.nodesCollectionClear = false;
				}
				this.nodesCleared = true;
			}
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x0012B1EC File Offset: 0x001293EC
		public virtual object Clone()
		{
			Type type = base.GetType();
			TreeNode treeNode;
			if (type == typeof(TreeNode))
			{
				treeNode = new TreeNode(this.text, this.ImageIndexer.Index, this.SelectedImageIndexer.Index);
			}
			else
			{
				treeNode = (TreeNode)Activator.CreateInstance(type);
			}
			treeNode.Text = this.text;
			treeNode.Name = this.name;
			treeNode.ImageIndexer.Index = this.ImageIndexer.Index;
			treeNode.SelectedImageIndexer.Index = this.SelectedImageIndexer.Index;
			treeNode.StateImageIndexer.Index = this.StateImageIndexer.Index;
			treeNode.ToolTipText = this.toolTipText;
			treeNode.ContextMenu = this.contextMenu;
			treeNode.ContextMenuStrip = this.contextMenuStrip;
			if (!string.IsNullOrEmpty(this.ImageIndexer.Key))
			{
				treeNode.ImageIndexer.Key = this.ImageIndexer.Key;
			}
			if (!string.IsNullOrEmpty(this.SelectedImageIndexer.Key))
			{
				treeNode.SelectedImageIndexer.Key = this.SelectedImageIndexer.Key;
			}
			if (!string.IsNullOrEmpty(this.StateImageIndexer.Key))
			{
				treeNode.StateImageIndexer.Key = this.StateImageIndexer.Key;
			}
			if (this.childCount > 0)
			{
				treeNode.children = new TreeNode[this.childCount];
				for (int i = 0; i < this.childCount; i++)
				{
					treeNode.Nodes.Add((TreeNode)this.children[i].Clone());
				}
			}
			if (this.propBag != null)
			{
				treeNode.propBag = OwnerDrawPropertyBag.Copy(this.propBag);
			}
			treeNode.Checked = this.Checked;
			treeNode.Tag = this.Tag;
			return treeNode;
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x0012B3B8 File Offset: 0x001295B8
		private void CollapseInternal(bool ignoreChildren)
		{
			TreeView treeView = this.TreeView;
			bool flag = false;
			this.collapseOnRealization = false;
			this.expandOnRealization = false;
			if (treeView == null || !treeView.IsHandleCreated)
			{
				this.collapseOnRealization = true;
				return;
			}
			if (ignoreChildren)
			{
				this.DoCollapse(treeView);
			}
			else
			{
				if (!ignoreChildren && this.childCount > 0)
				{
					for (int i = 0; i < this.childCount; i++)
					{
						if (treeView.SelectedNode == this.children[i])
						{
							flag = true;
						}
						this.children[i].DoCollapse(treeView);
						this.children[i].Collapse();
					}
				}
				this.DoCollapse(treeView);
			}
			if (flag)
			{
				treeView.SelectedNode = this;
			}
			treeView.Invalidate();
			this.collapseOnRealization = false;
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x0012B463 File Offset: 0x00129663
		public void Collapse(bool ignoreChildren)
		{
			this.CollapseInternal(ignoreChildren);
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x0012B46C File Offset: 0x0012966C
		public void Collapse()
		{
			this.CollapseInternal(false);
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x0012B478 File Offset: 0x00129678
		private void DoCollapse(TreeView tv)
		{
			if ((this.State & 32) != 0)
			{
				TreeViewCancelEventArgs treeViewCancelEventArgs = new TreeViewCancelEventArgs(this, false, TreeViewAction.Collapse);
				tv.OnBeforeCollapse(treeViewCancelEventArgs);
				if (!treeViewCancelEventArgs.Cancel)
				{
					UnsafeNativeMethods.SendMessage(new HandleRef(tv, tv.Handle), 4354, 1, this.Handle);
					tv.OnAfterCollapse(new TreeViewEventArgs(this));
				}
			}
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x0012B4D4 File Offset: 0x001296D4
		protected virtual void Deserialize(SerializationInfo serializationInfo, StreamingContext context)
		{
			int num = 0;
			int num2 = -1;
			string text = null;
			int num3 = -1;
			string text2 = null;
			int num4 = -1;
			string text3 = null;
			foreach (SerializationEntry serializationEntry in serializationInfo)
			{
				string text4 = serializationEntry.Name;
				uint num5 = <PrivateImplementationDetails>.ComputeStringHash(text4);
				if (num5 <= 1606954993U)
				{
					if (num5 <= 759659912U)
					{
						if (num5 != 266367750U)
						{
							if (num5 != 717129186U)
							{
								if (num5 == 759659912U)
								{
									if (text4 == "SelectedImageKey")
									{
										text2 = serializationInfo.GetString(serializationEntry.Name);
									}
								}
							}
							else if (text4 == "UserData")
							{
								this.userData = serializationEntry.Value;
							}
						}
						else if (text4 == "Name")
						{
							this.Name = serializationInfo.GetString(serializationEntry.Name);
						}
					}
					else if (num5 != 1011358670U)
					{
						if (num5 != 1041509726U)
						{
							if (num5 == 1606954993U)
							{
								if (text4 == "ImageKey")
								{
									text = serializationInfo.GetString(serializationEntry.Name);
								}
							}
						}
						else if (text4 == "Text")
						{
							this.Text = serializationInfo.GetString(serializationEntry.Name);
						}
					}
					else if (text4 == "PropBag")
					{
						this.propBag = (OwnerDrawPropertyBag)serializationInfo.GetValue(serializationEntry.Name, typeof(OwnerDrawPropertyBag));
					}
				}
				else if (num5 <= 2569126364U)
				{
					if (num5 != 2041341998U)
					{
						if (num5 != 2143661137U)
						{
							if (num5 == 2569126364U)
							{
								if (text4 == "ChildCount")
								{
									num = serializationInfo.GetInt32(serializationEntry.Name);
								}
							}
						}
						else if (text4 == "StateImageIndex")
						{
							num4 = serializationInfo.GetInt32(serializationEntry.Name);
						}
					}
					else if (text4 == "ImageIndex")
					{
						num2 = serializationInfo.GetInt32(serializationEntry.Name);
					}
				}
				else if (num5 <= 3441588130U)
				{
					if (num5 != 2606303591U)
					{
						if (num5 == 3441588130U)
						{
							if (text4 == "StateImageKey")
							{
								text3 = serializationInfo.GetString(serializationEntry.Name);
							}
						}
					}
					else if (text4 == "ToolTipText")
					{
						this.ToolTipText = serializationInfo.GetString(serializationEntry.Name);
					}
				}
				else if (num5 != 3693047415U)
				{
					if (num5 == 3931153718U)
					{
						if (text4 == "IsChecked")
						{
							this.CheckedStateInternal = serializationInfo.GetBoolean(serializationEntry.Name);
						}
					}
				}
				else if (text4 == "SelectedImageIndex")
				{
					num3 = serializationInfo.GetInt32(serializationEntry.Name);
				}
			}
			if (text != null)
			{
				this.ImageKey = text;
			}
			else if (num2 != -1)
			{
				this.ImageIndex = num2;
			}
			if (text2 != null)
			{
				this.SelectedImageKey = text2;
			}
			else if (num3 != -1)
			{
				this.SelectedImageIndex = num3;
			}
			if (text3 != null)
			{
				this.StateImageKey = text3;
			}
			else if (num4 != -1)
			{
				this.StateImageIndex = num4;
			}
			if (num > 0)
			{
				TreeNode[] array = new TreeNode[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = (TreeNode)serializationInfo.GetValue("children" + i, typeof(TreeNode));
				}
				this.Nodes.AddRange(array);
			}
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x0012B8C0 File Offset: 0x00129AC0
		public void EndEdit(bool cancel)
		{
			TreeView treeView = this.TreeView;
			if (treeView == null || treeView.IsDisposed)
			{
				return;
			}
			UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4374, cancel ? 1 : 0, 0);
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x0012B900 File Offset: 0x00129B00
		internal void EnsureCapacity(int num)
		{
			int num2 = num;
			if (num2 < 4)
			{
				num2 = 4;
			}
			if (this.children == null)
			{
				this.children = new TreeNode[num2];
				return;
			}
			if (this.childCount + num > this.children.Length)
			{
				int num3 = this.childCount + num;
				if (num == 1)
				{
					num3 = this.childCount * 2;
				}
				TreeNode[] destinationArray = new TreeNode[num3];
				Array.Copy(this.children, 0, destinationArray, 0, this.childCount);
				this.children = destinationArray;
			}
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x0012B974 File Offset: 0x00129B74
		private void EnsureStateImageValue()
		{
			if (this.treeView == null)
			{
				return;
			}
			if (this.treeView.CheckBoxes && this.treeView.StateImageList != null)
			{
				if (!string.IsNullOrEmpty(this.StateImageKey))
				{
					this.StateImageIndex = (this.Checked ? 1 : 0);
					this.StateImageKey = this.treeView.StateImageList.Images.Keys[this.StateImageIndex];
					return;
				}
				this.StateImageIndex = (this.Checked ? 1 : 0);
			}
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x0012B9FC File Offset: 0x00129BFC
		public void EnsureVisible()
		{
			TreeView treeView = this.TreeView;
			if (treeView == null || treeView.IsDisposed)
			{
				return;
			}
			UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4372, 0, this.Handle);
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x0012BA3C File Offset: 0x00129C3C
		public void Expand()
		{
			TreeView treeView = this.TreeView;
			if (treeView == null || !treeView.IsHandleCreated)
			{
				this.expandOnRealization = true;
				return;
			}
			this.ResetExpandedState(treeView);
			if (!this.IsExpanded)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4354, 2, this.Handle);
			}
			this.expandOnRealization = false;
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x0012BA98 File Offset: 0x00129C98
		public void ExpandAll()
		{
			this.Expand();
			for (int i = 0; i < this.childCount; i++)
			{
				this.children[i].ExpandAll();
			}
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x0012BACC File Offset: 0x00129CCC
		internal TreeView FindTreeView()
		{
			TreeNode treeNode = this;
			while (treeNode.parent != null)
			{
				treeNode = treeNode.parent;
			}
			return treeNode.treeView;
		}

		// Token: 0x06004632 RID: 17970 RVA: 0x0012BAF2 File Offset: 0x00129CF2
		private void GetFullPath(StringBuilder path, string pathSeparator)
		{
			if (this.parent != null)
			{
				this.parent.GetFullPath(path, pathSeparator);
				if (this.parent.parent != null)
				{
					path.Append(pathSeparator);
				}
				path.Append(this.text);
			}
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x0012BB2C File Offset: 0x00129D2C
		public int GetNodeCount(bool includeSubTrees)
		{
			int num = this.childCount;
			if (includeSubTrees)
			{
				for (int i = 0; i < this.childCount; i++)
				{
					num += this.children[i].GetNodeCount(true);
				}
			}
			return num;
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x0012BB68 File Offset: 0x00129D68
		internal void InsertNodeAt(int index, TreeNode node)
		{
			this.EnsureCapacity(1);
			node.parent = this;
			node.index = index;
			for (int i = this.childCount; i > index; i--)
			{
				(this.children[i] = this.children[i - 1]).index = i;
			}
			this.children[index] = node;
			this.childCount++;
			node.Realize(false);
			if (this.TreeView != null && node == this.TreeView.selectedNode)
			{
				this.TreeView.SelectedNode = node;
			}
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x0012BBF6 File Offset: 0x00129DF6
		private void InvalidateHostTree()
		{
			if (this.treeView != null && this.treeView.IsHandleCreated)
			{
				this.treeView.Invalidate();
			}
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x0012BC18 File Offset: 0x00129E18
		internal void Realize(bool insertFirst)
		{
			TreeView treeView = this.TreeView;
			if (treeView == null || !treeView.IsHandleCreated || treeView.IsDisposed)
			{
				return;
			}
			if (this.parent != null)
			{
				if (treeView.InvokeRequired)
				{
					throw new InvalidOperationException(SR.GetString("InvalidCrossThreadControlCall"));
				}
				NativeMethods.TV_INSERTSTRUCT tv_INSERTSTRUCT = default(NativeMethods.TV_INSERTSTRUCT);
				tv_INSERTSTRUCT.item_mask = TreeNode.insertMask;
				tv_INSERTSTRUCT.hParent = this.parent.handle;
				TreeNode prevNode = this.PrevNode;
				if (insertFirst || prevNode == null)
				{
					tv_INSERTSTRUCT.hInsertAfter = (IntPtr)(-65535);
				}
				else
				{
					tv_INSERTSTRUCT.hInsertAfter = prevNode.handle;
				}
				tv_INSERTSTRUCT.item_pszText = Marshal.StringToHGlobalAuto(this.text);
				tv_INSERTSTRUCT.item_iImage = ((this.ImageIndexer.ActualIndex == -1) ? treeView.ImageIndexer.ActualIndex : this.ImageIndexer.ActualIndex);
				tv_INSERTSTRUCT.item_iSelectedImage = ((this.SelectedImageIndexer.ActualIndex == -1) ? treeView.SelectedImageIndexer.ActualIndex : this.SelectedImageIndexer.ActualIndex);
				tv_INSERTSTRUCT.item_mask = 1;
				tv_INSERTSTRUCT.item_stateMask = 0;
				tv_INSERTSTRUCT.item_state = 0;
				if (treeView.CheckBoxes)
				{
					tv_INSERTSTRUCT.item_mask |= 8;
					tv_INSERTSTRUCT.item_stateMask |= 61440;
					tv_INSERTSTRUCT.item_state |= (this.CheckedInternal ? 8192 : 4096);
				}
				else if (treeView.StateImageList != null && this.StateImageIndexer.ActualIndex >= 0)
				{
					tv_INSERTSTRUCT.item_mask |= 8;
					tv_INSERTSTRUCT.item_stateMask = 61440;
					tv_INSERTSTRUCT.item_state = this.StateImageIndexer.ActualIndex + 1 << 12;
				}
				if (tv_INSERTSTRUCT.item_iImage >= 0)
				{
					tv_INSERTSTRUCT.item_mask |= 2;
				}
				if (tv_INSERTSTRUCT.item_iSelectedImage >= 0)
				{
					tv_INSERTSTRUCT.item_mask |= 32;
				}
				bool flag = false;
				IntPtr value = UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4367, 0, 0);
				if (value != IntPtr.Zero)
				{
					flag = true;
					UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4374, 0, 0);
				}
				this.handle = UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_INSERTITEM, 0, ref tv_INSERTSTRUCT);
				treeView.nodeTable[this.handle] = this;
				this.UpdateNode(4);
				Marshal.FreeHGlobal(tv_INSERTSTRUCT.item_pszText);
				if (flag)
				{
					UnsafeNativeMethods.PostMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_EDITLABEL, IntPtr.Zero, this.handle);
				}
				SafeNativeMethods.InvalidateRect(new HandleRef(treeView, treeView.Handle), null, false);
				if (this.parent.nodesCleared && (insertFirst || prevNode == null) && !treeView.Scrollable)
				{
					UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 11, 1, 0);
					this.nodesCleared = false;
				}
			}
			for (int i = this.childCount - 1; i >= 0; i--)
			{
				this.children[i].Realize(true);
			}
			if (this.expandOnRealization)
			{
				this.Expand();
			}
			if (this.collapseOnRealization)
			{
				this.Collapse();
			}
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x0012BF2F File Offset: 0x0012A12F
		public void Remove()
		{
			this.Remove(true);
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x0012BF38 File Offset: 0x0012A138
		internal void Remove(bool notify)
		{
			bool isExpanded = this.IsExpanded;
			for (int i = 0; i < this.childCount; i++)
			{
				this.children[i].Remove(false);
			}
			if (notify && this.parent != null)
			{
				for (int j = this.index; j < this.parent.childCount - 1; j++)
				{
					(this.parent.children[j] = this.parent.children[j + 1]).index = j;
				}
				this.parent.children[this.parent.childCount - 1] = null;
				this.parent.childCount--;
				this.parent = null;
			}
			this.expandOnRealization = isExpanded;
			TreeView treeView = this.TreeView;
			if (treeView == null || treeView.IsDisposed)
			{
				return;
			}
			if (this.handle != IntPtr.Zero)
			{
				if (notify && treeView.IsHandleCreated)
				{
					UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), 4353, 0, this.handle);
				}
				this.treeView.nodeTable.Remove(this.handle);
				this.handle = IntPtr.Zero;
			}
			this.treeView = null;
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x0012C073 File Offset: 0x0012A273
		private void RemovePropBagIfEmpty()
		{
			if (this.propBag == null)
			{
				return;
			}
			if (this.propBag.IsEmpty())
			{
				this.propBag = null;
			}
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x0012C094 File Offset: 0x0012A294
		private void ResetExpandedState(TreeView tv)
		{
			NativeMethods.TV_ITEM tv_ITEM = default(NativeMethods.TV_ITEM);
			tv_ITEM.mask = 24;
			tv_ITEM.hItem = this.handle;
			tv_ITEM.stateMask = 64;
			tv_ITEM.state = 0;
			UnsafeNativeMethods.SendMessage(new HandleRef(tv, tv.Handle), NativeMethods.TVM_SETITEM, 0, ref tv_ITEM);
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x0012C0EA File Offset: 0x0012A2EA
		private bool ShouldSerializeBackColor()
		{
			return this.BackColor != Color.Empty;
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x0012C0FC File Offset: 0x0012A2FC
		private bool ShouldSerializeForeColor()
		{
			return this.ForeColor != Color.Empty;
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x0012C110 File Offset: 0x0012A310
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		protected virtual void Serialize(SerializationInfo si, StreamingContext context)
		{
			if (this.propBag != null)
			{
				si.AddValue("PropBag", this.propBag, typeof(OwnerDrawPropertyBag));
			}
			si.AddValue("Text", this.text);
			si.AddValue("ToolTipText", this.toolTipText);
			si.AddValue("Name", this.Name);
			si.AddValue("IsChecked", this.treeNodeState[1]);
			si.AddValue("ImageIndex", this.ImageIndexer.Index);
			si.AddValue("ImageKey", this.ImageIndexer.Key);
			si.AddValue("SelectedImageIndex", this.SelectedImageIndexer.Index);
			si.AddValue("SelectedImageKey", this.SelectedImageIndexer.Key);
			if (this.treeView != null && this.treeView.StateImageList != null)
			{
				si.AddValue("StateImageIndex", this.StateImageIndexer.Index);
			}
			if (this.treeView != null && this.treeView.StateImageList != null)
			{
				si.AddValue("StateImageKey", this.StateImageIndexer.Key);
			}
			si.AddValue("ChildCount", this.childCount);
			if (this.childCount > 0)
			{
				for (int i = 0; i < this.childCount; i++)
				{
					si.AddValue("children" + i, this.children[i], typeof(TreeNode));
				}
			}
			if (this.userData != null && this.userData.GetType().IsSerializable)
			{
				si.AddValue("UserData", this.userData, this.userData.GetType());
			}
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x0012C2C1 File Offset: 0x0012A4C1
		public void Toggle()
		{
			if (this.IsExpanded)
			{
				this.Collapse();
				return;
			}
			this.Expand();
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x0012C2D8 File Offset: 0x0012A4D8
		public override string ToString()
		{
			return "TreeNode: " + ((this.text == null) ? "" : this.text);
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x0012C2FC File Offset: 0x0012A4FC
		private void UpdateNode(int mask)
		{
			if (this.handle == IntPtr.Zero)
			{
				return;
			}
			TreeView treeView = this.TreeView;
			NativeMethods.TV_ITEM tv_ITEM = default(NativeMethods.TV_ITEM);
			tv_ITEM.mask = (16 | mask);
			tv_ITEM.hItem = this.handle;
			if ((mask & 1) != 0)
			{
				tv_ITEM.pszText = Marshal.StringToHGlobalAuto(this.text);
			}
			if ((mask & 2) != 0)
			{
				tv_ITEM.iImage = ((this.ImageIndexer.ActualIndex == -1) ? treeView.ImageIndexer.ActualIndex : this.ImageIndexer.ActualIndex);
			}
			if ((mask & 32) != 0)
			{
				tv_ITEM.iSelectedImage = ((this.SelectedImageIndexer.ActualIndex == -1) ? treeView.SelectedImageIndexer.ActualIndex : this.SelectedImageIndexer.ActualIndex);
			}
			if ((mask & 8) != 0)
			{
				tv_ITEM.stateMask = 61440;
				if (this.StateImageIndexer.ActualIndex != -1)
				{
					tv_ITEM.state = this.StateImageIndexer.ActualIndex + 1 << 12;
				}
			}
			if ((mask & 4) != 0)
			{
				tv_ITEM.lParam = this.handle;
			}
			UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_SETITEM, 0, ref tv_ITEM);
			if ((mask & 1) != 0)
			{
				Marshal.FreeHGlobal(tv_ITEM.pszText);
				if (treeView.Scrollable)
				{
					treeView.ForceScrollbarUpdate(false);
				}
			}
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x0012C440 File Offset: 0x0012A640
		internal void UpdateImage()
		{
			TreeView treeView = this.TreeView;
			if (treeView.IsDisposed)
			{
				return;
			}
			NativeMethods.TV_ITEM tv_ITEM = default(NativeMethods.TV_ITEM);
			tv_ITEM.mask = 18;
			tv_ITEM.hItem = this.Handle;
			tv_ITEM.iImage = Math.Max(0, (this.ImageIndexer.ActualIndex >= treeView.ImageList.Images.Count) ? (treeView.ImageList.Images.Count - 1) : this.ImageIndexer.ActualIndex);
			UnsafeNativeMethods.SendMessage(new HandleRef(treeView, treeView.Handle), NativeMethods.TVM_SETITEM, 0, ref tv_ITEM);
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x0012C4DE File Offset: 0x0012A6DE
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			this.Serialize(si, context);
		}

		// Token: 0x0400262B RID: 9771
		private const int SHIFTVAL = 12;

		// Token: 0x0400262C RID: 9772
		private const int CHECKED = 8192;

		// Token: 0x0400262D RID: 9773
		private const int UNCHECKED = 4096;

		// Token: 0x0400262E RID: 9774
		private const int ALLOWEDIMAGES = 14;

		// Token: 0x0400262F RID: 9775
		internal const int MAX_TREENODES_OPS = 200;

		// Token: 0x04002630 RID: 9776
		internal OwnerDrawPropertyBag propBag;

		// Token: 0x04002631 RID: 9777
		internal IntPtr handle;

		// Token: 0x04002632 RID: 9778
		internal string text;

		// Token: 0x04002633 RID: 9779
		internal string name;

		// Token: 0x04002634 RID: 9780
		private const int TREENODESTATE_isChecked = 1;

		// Token: 0x04002635 RID: 9781
		private BitVector32 treeNodeState;

		// Token: 0x04002636 RID: 9782
		private TreeNode.TreeNodeImageIndexer imageIndexer;

		// Token: 0x04002637 RID: 9783
		private TreeNode.TreeNodeImageIndexer selectedImageIndexer;

		// Token: 0x04002638 RID: 9784
		private TreeNode.TreeNodeImageIndexer stateImageIndexer;

		// Token: 0x04002639 RID: 9785
		private string toolTipText = "";

		// Token: 0x0400263A RID: 9786
		private ContextMenu contextMenu;

		// Token: 0x0400263B RID: 9787
		private ContextMenuStrip contextMenuStrip;

		// Token: 0x0400263C RID: 9788
		internal bool nodesCleared;

		// Token: 0x0400263D RID: 9789
		internal int index;

		// Token: 0x0400263E RID: 9790
		internal int childCount;

		// Token: 0x0400263F RID: 9791
		internal TreeNode[] children;

		// Token: 0x04002640 RID: 9792
		internal TreeNode parent;

		// Token: 0x04002641 RID: 9793
		internal TreeView treeView;

		// Token: 0x04002642 RID: 9794
		private bool expandOnRealization;

		// Token: 0x04002643 RID: 9795
		private bool collapseOnRealization;

		// Token: 0x04002644 RID: 9796
		private TreeNodeCollection nodes;

		// Token: 0x04002645 RID: 9797
		private object userData;

		// Token: 0x04002646 RID: 9798
		private static readonly int insertMask = 35;

		// Token: 0x0200075C RID: 1884
		internal class TreeNodeImageIndexer : ImageList.Indexer
		{
			// Token: 0x06006259 RID: 25177 RVA: 0x0019295B File Offset: 0x00190B5B
			public TreeNodeImageIndexer(TreeNode node, TreeNode.TreeNodeImageIndexer.ImageListType imageListType)
			{
				this.owner = node;
				this.imageListType = imageListType;
			}

			// Token: 0x17001781 RID: 6017
			// (get) Token: 0x0600625A RID: 25178 RVA: 0x00192971 File Offset: 0x00190B71
			// (set) Token: 0x0600625B RID: 25179 RVA: 0x0000704A File Offset: 0x0000524A
			public override ImageList ImageList
			{
				get
				{
					if (this.owner.TreeView == null)
					{
						return null;
					}
					if (this.imageListType == TreeNode.TreeNodeImageIndexer.ImageListType.State)
					{
						return this.owner.TreeView.StateImageList;
					}
					return this.owner.TreeView.ImageList;
				}
				set
				{
				}
			}

			// Token: 0x040041C2 RID: 16834
			private TreeNode owner;

			// Token: 0x040041C3 RID: 16835
			private TreeNode.TreeNodeImageIndexer.ImageListType imageListType;

			// Token: 0x020008A5 RID: 2213
			public enum ImageListType
			{
				// Token: 0x04004413 RID: 17427
				Default,
				// Token: 0x04004414 RID: 17428
				State
			}
		}
	}
}
