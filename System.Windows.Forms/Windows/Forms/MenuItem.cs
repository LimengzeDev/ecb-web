using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x020002E4 RID: 740
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultEvent("Click")]
	[DefaultProperty("Text")]
	public class MenuItem : Menu
	{
		// Token: 0x06002C74 RID: 11380 RVA: 0x000CF4A4 File Offset: 0x000CD6A4
		public MenuItem() : this(MenuMerge.Add, 0, Shortcut.None, null, null, null, null, null)
		{
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000CF4C0 File Offset: 0x000CD6C0
		public MenuItem(string text) : this(MenuMerge.Add, 0, Shortcut.None, text, null, null, null, null)
		{
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000CF4DC File Offset: 0x000CD6DC
		public MenuItem(string text, EventHandler onClick) : this(MenuMerge.Add, 0, Shortcut.None, text, onClick, null, null, null)
		{
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000CF4F8 File Offset: 0x000CD6F8
		public MenuItem(string text, EventHandler onClick, Shortcut shortcut) : this(MenuMerge.Add, 0, shortcut, text, onClick, null, null, null)
		{
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000CF514 File Offset: 0x000CD714
		public MenuItem(string text, MenuItem[] items) : this(MenuMerge.Add, 0, Shortcut.None, text, null, null, null, items)
		{
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000CF52F File Offset: 0x000CD72F
		internal MenuItem(MenuItem.MenuItemData data)
		{
			this.msaaMenuInfoPtr = IntPtr.Zero;
			base..ctor(null);
			data.AddItem(this);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000CF54C File Offset: 0x000CD74C
		public MenuItem(MenuMerge mergeType, int mergeOrder, Shortcut shortcut, string text, EventHandler onClick, EventHandler onPopup, EventHandler onSelect, MenuItem[] items)
		{
			this.msaaMenuInfoPtr = IntPtr.Zero;
			base..ctor(items);
			new MenuItem.MenuItemData(this, mergeType, mergeOrder, shortcut, true, text, onClick, onPopup, onSelect, null, null);
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x000CF581 File Offset: 0x000CD781
		// (set) Token: 0x06002C7C RID: 11388 RVA: 0x000CF594 File Offset: 0x000CD794
		[Browsable(false)]
		[DefaultValue(false)]
		public bool BarBreak
		{
			get
			{
				return (this.data.State & 32) != 0;
			}
			set
			{
				this.data.SetState(32, value);
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x000CF5A4 File Offset: 0x000CD7A4
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x000CF5B7 File Offset: 0x000CD7B7
		[Browsable(false)]
		[DefaultValue(false)]
		public bool Break
		{
			get
			{
				return (this.data.State & 64) != 0;
			}
			set
			{
				this.data.SetState(64, value);
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x000CF5C7 File Offset: 0x000CD7C7
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x000CF5D9 File Offset: 0x000CD7D9
		[DefaultValue(false)]
		[SRDescription("MenuItemCheckedDescr")]
		public bool Checked
		{
			get
			{
				return (this.data.State & 8) != 0;
			}
			set
			{
				if (value && (base.ItemCount != 0 || (this.Parent != null && this.Parent is MainMenu)))
				{
					throw new ArgumentException(SR.GetString("MenuItemInvalidCheckProperty"));
				}
				this.data.SetState(8, value);
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x000CF618 File Offset: 0x000CD818
		// (set) Token: 0x06002C82 RID: 11394 RVA: 0x000CF630 File Offset: 0x000CD830
		[DefaultValue(false)]
		[SRDescription("MenuItemDefaultDescr")]
		public bool DefaultItem
		{
			get
			{
				return (this.data.State & 4096) != 0;
			}
			set
			{
				if (this.menu != null)
				{
					if (value)
					{
						UnsafeNativeMethods.SetMenuDefaultItem(new HandleRef(this.menu, this.menu.handle), this.MenuID, false);
					}
					else if (this.DefaultItem)
					{
						UnsafeNativeMethods.SetMenuDefaultItem(new HandleRef(this.menu, this.menu.handle), -1, false);
					}
				}
				this.data.SetState(4096, value);
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002C83 RID: 11395 RVA: 0x000CF6A4 File Offset: 0x000CD8A4
		// (set) Token: 0x06002C84 RID: 11396 RVA: 0x000CF6BA File Offset: 0x000CD8BA
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("MenuItemOwnerDrawDescr")]
		public bool OwnerDraw
		{
			get
			{
				return (this.data.State & 256) != 0;
			}
			set
			{
				this.data.SetState(256, value);
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x000CF6CD File Offset: 0x000CD8CD
		// (set) Token: 0x06002C86 RID: 11398 RVA: 0x000CF6DF File Offset: 0x000CD8DF
		[Localizable(true)]
		[DefaultValue(true)]
		[SRDescription("MenuItemEnabledDescr")]
		public bool Enabled
		{
			get
			{
				return (this.data.State & 3) == 0;
			}
			set
			{
				this.data.SetState(3, !value);
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002C87 RID: 11399 RVA: 0x000CF6F4 File Offset: 0x000CD8F4
		// (set) Token: 0x06002C88 RID: 11400 RVA: 0x000CF734 File Offset: 0x000CD934
		[Browsable(false)]
		public int Index
		{
			get
			{
				if (this.menu != null)
				{
					for (int i = 0; i < this.menu.ItemCount; i++)
					{
						if (this.menu.items[i] == this)
						{
							return i;
						}
					}
				}
				return -1;
			}
			set
			{
				int index = this.Index;
				if (index >= 0)
				{
					if (value < 0 || value >= this.menu.ItemCount)
					{
						throw new ArgumentOutOfRangeException("Index", SR.GetString("InvalidArgument", new object[]
						{
							"Index",
							value.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value != index)
					{
						Menu menu = this.menu;
						menu.MenuItems.RemoveAt(index);
						menu.MenuItems.Add(value, this);
					}
				}
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002C89 RID: 11401 RVA: 0x000CF7B8 File Offset: 0x000CD9B8
		[Browsable(false)]
		public override bool IsParent
		{
			get
			{
				bool flag = false;
				if (this.data != null && this.MdiList)
				{
					for (int i = 0; i < base.ItemCount; i++)
					{
						if (!(this.items[i].data.UserData is MenuItem.MdiListUserData))
						{
							flag = true;
							break;
						}
					}
					if (!flag && this.FindMdiForms().Length != 0)
					{
						flag = true;
					}
					if (!flag && this.menu != null && !(this.menu is MenuItem))
					{
						flag = true;
					}
				}
				else
				{
					flag = base.IsParent;
				}
				return flag;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x000CF837 File Offset: 0x000CDA37
		// (set) Token: 0x06002C8B RID: 11403 RVA: 0x000CF84D File Offset: 0x000CDA4D
		[DefaultValue(false)]
		[SRDescription("MenuItemMDIListDescr")]
		public bool MdiList
		{
			get
			{
				return (this.data.State & 131072) != 0;
			}
			set
			{
				this.data.MdiList = value;
				MenuItem.CleanListItems(this);
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002C8C RID: 11404 RVA: 0x000CF861 File Offset: 0x000CDA61
		// (set) Token: 0x06002C8D RID: 11405 RVA: 0x000CF869 File Offset: 0x000CDA69
		internal Menu Menu
		{
			get
			{
				return this.menu;
			}
			set
			{
				this.menu = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x000CF872 File Offset: 0x000CDA72
		protected int MenuID
		{
			get
			{
				return this.data.GetMenuID();
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x000CF880 File Offset: 0x000CDA80
		internal bool Selected
		{
			get
			{
				if (this.menu == null)
				{
					return false;
				}
				NativeMethods.MENUITEMINFO_T menuiteminfo_T = new NativeMethods.MENUITEMINFO_T();
				menuiteminfo_T.cbSize = Marshal.SizeOf(typeof(NativeMethods.MENUITEMINFO_T));
				menuiteminfo_T.fMask = 1;
				UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this.menu, this.menu.handle), this.MenuID, false, menuiteminfo_T);
				return (menuiteminfo_T.fState & 128) != 0;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x000CF8EC File Offset: 0x000CDAEC
		internal int MenuIndex
		{
			get
			{
				if (this.menu == null)
				{
					return -1;
				}
				int menuItemCount = UnsafeNativeMethods.GetMenuItemCount(new HandleRef(this.menu, this.menu.Handle));
				int menuID = this.MenuID;
				NativeMethods.MENUITEMINFO_T menuiteminfo_T = new NativeMethods.MENUITEMINFO_T();
				menuiteminfo_T.cbSize = Marshal.SizeOf(typeof(NativeMethods.MENUITEMINFO_T));
				menuiteminfo_T.fMask = 6;
				for (int i = 0; i < menuItemCount; i++)
				{
					UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this.menu, this.menu.handle), i, true, menuiteminfo_T);
					if ((menuiteminfo_T.hSubMenu == IntPtr.Zero || menuiteminfo_T.hSubMenu == base.Handle) && menuiteminfo_T.wID == menuID)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x000CF9A4 File Offset: 0x000CDBA4
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x000CF9B1 File Offset: 0x000CDBB1
		[DefaultValue(MenuMerge.Add)]
		[SRDescription("MenuItemMergeTypeDescr")]
		public MenuMerge MergeType
		{
			get
			{
				return this.data.mergeType;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(MenuMerge));
				}
				this.data.MergeType = value;
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002C93 RID: 11411 RVA: 0x000CF9E5 File Offset: 0x000CDBE5
		// (set) Token: 0x06002C94 RID: 11412 RVA: 0x000CF9F2 File Offset: 0x000CDBF2
		[DefaultValue(0)]
		[SRDescription("MenuItemMergeOrderDescr")]
		public int MergeOrder
		{
			get
			{
				return this.data.mergeOrder;
			}
			set
			{
				this.data.MergeOrder = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x000CFA00 File Offset: 0x000CDC00
		[Browsable(false)]
		public char Mnemonic
		{
			get
			{
				return this.data.Mnemonic;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000CF861 File Offset: 0x000CDA61
		[Browsable(false)]
		public Menu Parent
		{
			get
			{
				return this.menu;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x000CFA0D File Offset: 0x000CDC0D
		// (set) Token: 0x06002C98 RID: 11416 RVA: 0x000CFA23 File Offset: 0x000CDC23
		[DefaultValue(false)]
		[SRDescription("MenuItemRadioCheckDescr")]
		public bool RadioCheck
		{
			get
			{
				return (this.data.State & 512) != 0;
			}
			set
			{
				this.data.SetState(512, value);
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002C99 RID: 11417 RVA: 0x000CFA36 File Offset: 0x000CDC36
		internal override bool RenderIsRightToLeft
		{
			get
			{
				return this.Parent != null && this.Parent.RenderIsRightToLeft;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000CFA4D File Offset: 0x000CDC4D
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000CFA5A File Offset: 0x000CDC5A
		[Localizable(true)]
		[SRDescription("MenuItemTextDescr")]
		public string Text
		{
			get
			{
				return this.data.caption;
			}
			set
			{
				this.data.SetCaption(value);
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002C9C RID: 11420 RVA: 0x000CFA68 File Offset: 0x000CDC68
		// (set) Token: 0x06002C9D RID: 11421 RVA: 0x000CFA78 File Offset: 0x000CDC78
		[Localizable(true)]
		[DefaultValue(Shortcut.None)]
		[SRDescription("MenuItemShortCutDescr")]
		public Shortcut Shortcut
		{
			get
			{
				return this.data.shortcut;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Shortcut), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Shortcut));
				}
				this.data.shortcut = value;
				this.UpdateMenuItem(true);
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x000CFAC5 File Offset: 0x000CDCC5
		// (set) Token: 0x06002C9F RID: 11423 RVA: 0x000CFAD2 File Offset: 0x000CDCD2
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("MenuItemShowShortCutDescr")]
		public bool ShowShortcut
		{
			get
			{
				return this.data.showShortcut;
			}
			set
			{
				if (value != this.data.showShortcut)
				{
					this.data.showShortcut = value;
					this.UpdateMenuItem(true);
				}
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000CFAF5 File Offset: 0x000CDCF5
		// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x000CFB0B File Offset: 0x000CDD0B
		[Localizable(true)]
		[DefaultValue(true)]
		[SRDescription("MenuItemVisibleDescr")]
		public bool Visible
		{
			get
			{
				return (this.data.State & 65536) == 0;
			}
			set
			{
				this.data.Visible = value;
			}
		}

		// Token: 0x1400020E RID: 526
		// (add) Token: 0x06002CA2 RID: 11426 RVA: 0x000CFB19 File Offset: 0x000CDD19
		// (remove) Token: 0x06002CA3 RID: 11427 RVA: 0x000CFB37 File Offset: 0x000CDD37
		[SRDescription("MenuItemOnClickDescr")]
		public event EventHandler Click
		{
			add
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onClick = (EventHandler)Delegate.Combine(menuItemData.onClick, value);
			}
			remove
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onClick = (EventHandler)Delegate.Remove(menuItemData.onClick, value);
			}
		}

		// Token: 0x1400020F RID: 527
		// (add) Token: 0x06002CA4 RID: 11428 RVA: 0x000CFB55 File Offset: 0x000CDD55
		// (remove) Token: 0x06002CA5 RID: 11429 RVA: 0x000CFB73 File Offset: 0x000CDD73
		[SRCategory("CatBehavior")]
		[SRDescription("drawItemEventDescr")]
		public event DrawItemEventHandler DrawItem
		{
			add
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onDrawItem = (DrawItemEventHandler)Delegate.Combine(menuItemData.onDrawItem, value);
			}
			remove
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onDrawItem = (DrawItemEventHandler)Delegate.Remove(menuItemData.onDrawItem, value);
			}
		}

		// Token: 0x14000210 RID: 528
		// (add) Token: 0x06002CA6 RID: 11430 RVA: 0x000CFB91 File Offset: 0x000CDD91
		// (remove) Token: 0x06002CA7 RID: 11431 RVA: 0x000CFBAF File Offset: 0x000CDDAF
		[SRCategory("CatBehavior")]
		[SRDescription("measureItemEventDescr")]
		public event MeasureItemEventHandler MeasureItem
		{
			add
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onMeasureItem = (MeasureItemEventHandler)Delegate.Combine(menuItemData.onMeasureItem, value);
			}
			remove
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onMeasureItem = (MeasureItemEventHandler)Delegate.Remove(menuItemData.onMeasureItem, value);
			}
		}

		// Token: 0x14000211 RID: 529
		// (add) Token: 0x06002CA8 RID: 11432 RVA: 0x000CFBCD File Offset: 0x000CDDCD
		// (remove) Token: 0x06002CA9 RID: 11433 RVA: 0x000CFBEB File Offset: 0x000CDDEB
		[SRDescription("MenuItemOnInitDescr")]
		public event EventHandler Popup
		{
			add
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onPopup = (EventHandler)Delegate.Combine(menuItemData.onPopup, value);
			}
			remove
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onPopup = (EventHandler)Delegate.Remove(menuItemData.onPopup, value);
			}
		}

		// Token: 0x14000212 RID: 530
		// (add) Token: 0x06002CAA RID: 11434 RVA: 0x000CFC09 File Offset: 0x000CDE09
		// (remove) Token: 0x06002CAB RID: 11435 RVA: 0x000CFC27 File Offset: 0x000CDE27
		[SRDescription("MenuItemOnSelectDescr")]
		public event EventHandler Select
		{
			add
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onSelect = (EventHandler)Delegate.Combine(menuItemData.onSelect, value);
			}
			remove
			{
				MenuItem.MenuItemData menuItemData = this.data;
				menuItemData.onSelect = (EventHandler)Delegate.Remove(menuItemData.onSelect, value);
			}
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x000CFC48 File Offset: 0x000CDE48
		private static void CleanListItems(MenuItem senderMenu)
		{
			for (int i = senderMenu.MenuItems.Count - 1; i >= 0; i--)
			{
				MenuItem menuItem = senderMenu.MenuItems[i];
				if (menuItem.data.UserData is MenuItem.MdiListUserData)
				{
					menuItem.Dispose();
				}
			}
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x000CFC94 File Offset: 0x000CDE94
		public virtual MenuItem CloneMenu()
		{
			MenuItem menuItem = new MenuItem();
			menuItem.CloneMenu(this);
			return menuItem;
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000CFCB0 File Offset: 0x000CDEB0
		protected void CloneMenu(MenuItem itemSrc)
		{
			base.CloneMenu(itemSrc);
			int state = itemSrc.data.State;
			new MenuItem.MenuItemData(this, itemSrc.MergeType, itemSrc.MergeOrder, itemSrc.Shortcut, itemSrc.ShowShortcut, itemSrc.Text, itemSrc.data.onClick, itemSrc.data.onPopup, itemSrc.data.onSelect, itemSrc.data.onDrawItem, itemSrc.data.onMeasureItem);
			this.data.SetState(state & 201579, true);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x000CFD40 File Offset: 0x000CDF40
		internal virtual void CreateMenuItem()
		{
			if ((this.data.State & 65536) == 0)
			{
				NativeMethods.MENUITEMINFO_T menuiteminfo_T = this.CreateMenuItemInfo();
				UnsafeNativeMethods.InsertMenuItem(new HandleRef(this.menu, this.menu.handle), -1, true, menuiteminfo_T);
				this.hasHandle = (menuiteminfo_T.hSubMenu != IntPtr.Zero);
				this.dataVersion = this.data.version;
				this.menuItemIsCreated = true;
				if (this.RenderIsRightToLeft)
				{
					this.Menu.UpdateRtl(true);
				}
			}
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x000CFDC8 File Offset: 0x000CDFC8
		private NativeMethods.MENUITEMINFO_T CreateMenuItemInfo()
		{
			NativeMethods.MENUITEMINFO_T menuiteminfo_T = new NativeMethods.MENUITEMINFO_T();
			menuiteminfo_T.fMask = 55;
			menuiteminfo_T.fType = (this.data.State & 864);
			bool flag = false;
			if (this.menu == base.GetMainMenu())
			{
				flag = true;
			}
			if (this.data.caption.Equals("-"))
			{
				if (flag)
				{
					this.data.caption = " ";
					menuiteminfo_T.fType |= 64;
				}
				else
				{
					menuiteminfo_T.fType |= 2048;
				}
			}
			menuiteminfo_T.fState = (this.data.State & 4107);
			menuiteminfo_T.wID = this.MenuID;
			if (this.IsParent)
			{
				menuiteminfo_T.hSubMenu = base.Handle;
			}
			menuiteminfo_T.hbmpChecked = IntPtr.Zero;
			menuiteminfo_T.hbmpUnchecked = IntPtr.Zero;
			if (this.uniqueID == 0U)
			{
				Hashtable obj = MenuItem.allCreatedMenuItems;
				lock (obj)
				{
					this.uniqueID = (uint)Interlocked.Increment(ref MenuItem.nextUniqueID);
					MenuItem.allCreatedMenuItems.Add(this.uniqueID, new WeakReference(this));
				}
			}
			if (IntPtr.Size == 4)
			{
				if (this.data.OwnerDraw)
				{
					menuiteminfo_T.dwItemData = this.AllocMsaaMenuInfo();
				}
				else
				{
					menuiteminfo_T.dwItemData = (IntPtr)((int)this.uniqueID);
				}
			}
			else
			{
				menuiteminfo_T.dwItemData = this.AllocMsaaMenuInfo();
			}
			if (this.data.showShortcut && this.data.shortcut != Shortcut.None && !this.IsParent && !flag)
			{
				menuiteminfo_T.dwTypeData = this.data.caption + "\t" + TypeDescriptor.GetConverter(typeof(Keys)).ConvertToString((Keys)this.data.shortcut);
			}
			else
			{
				menuiteminfo_T.dwTypeData = ((this.data.caption.Length == 0) ? " " : this.data.caption);
			}
			menuiteminfo_T.cch = 0;
			return menuiteminfo_T;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x000CFFE0 File Offset: 0x000CE1E0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.menu != null)
				{
					this.menu.MenuItems.Remove(this);
				}
				if (this.data != null)
				{
					this.data.RemoveItem(this);
				}
				Hashtable obj = MenuItem.allCreatedMenuItems;
				lock (obj)
				{
					MenuItem.allCreatedMenuItems.Remove(this.uniqueID);
				}
				this.uniqueID = 0U;
			}
			this.FreeMsaaMenuInfo();
			base.Dispose(disposing);
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000D0074 File Offset: 0x000CE274
		internal static MenuItem GetMenuItemFromUniqueID(uint uniqueID)
		{
			WeakReference weakReference = (WeakReference)MenuItem.allCreatedMenuItems[uniqueID];
			if (weakReference != null && weakReference.IsAlive)
			{
				return (MenuItem)weakReference.Target;
			}
			return null;
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000D00B0 File Offset: 0x000CE2B0
		internal static MenuItem GetMenuItemFromItemData(IntPtr itemData)
		{
			if (itemData == IntPtr.Zero || itemData == (IntPtr)(-1))
			{
				return null;
			}
			uint num = (uint)((long)itemData);
			if (num == 0U)
			{
				return null;
			}
			if (IntPtr.Size == 4)
			{
				if (num < 3221225472U)
				{
					MenuItem.MsaaMenuInfoWithId msaaMenuInfoWithId = (MenuItem.MsaaMenuInfoWithId)Marshal.PtrToStructure(itemData, typeof(MenuItem.MsaaMenuInfoWithId));
					num = msaaMenuInfoWithId.uniqueID;
				}
			}
			else
			{
				MenuItem.MsaaMenuInfoWithId msaaMenuInfoWithId2 = (MenuItem.MsaaMenuInfoWithId)Marshal.PtrToStructure(itemData, typeof(MenuItem.MsaaMenuInfoWithId));
				num = msaaMenuInfoWithId2.uniqueID;
			}
			return MenuItem.GetMenuItemFromUniqueID(num);
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000D013C File Offset: 0x000CE33C
		private IntPtr AllocMsaaMenuInfo()
		{
			this.FreeMsaaMenuInfo();
			this.msaaMenuInfoPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MenuItem.MsaaMenuInfoWithId)));
			int size = IntPtr.Size;
			MenuItem.MsaaMenuInfoWithId msaaMenuInfoWithId = new MenuItem.MsaaMenuInfoWithId(this.data.caption, this.uniqueID);
			Marshal.StructureToPtr(msaaMenuInfoWithId, this.msaaMenuInfoPtr, false);
			return this.msaaMenuInfoPtr;
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000D01A1 File Offset: 0x000CE3A1
		private void FreeMsaaMenuInfo()
		{
			if (this.msaaMenuInfoPtr != IntPtr.Zero)
			{
				Marshal.DestroyStructure(this.msaaMenuInfoPtr, typeof(MenuItem.MsaaMenuInfoWithId));
				Marshal.FreeHGlobal(this.msaaMenuInfoPtr);
				this.msaaMenuInfoPtr = IntPtr.Zero;
			}
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000D01E0 File Offset: 0x000CE3E0
		internal override void ItemsChanged(int change)
		{
			base.ItemsChanged(change);
			if (change == 0)
			{
				if (this.menu != null && this.menu.created)
				{
					this.UpdateMenuItem(true);
					base.CreateMenuItems();
					return;
				}
			}
			else
			{
				if (!this.hasHandle && this.IsParent)
				{
					this.UpdateMenuItem(true);
				}
				MainMenu mainMenu = base.GetMainMenu();
				if (mainMenu != null && (this.data.State & 512) == 0)
				{
					mainMenu.ItemsChanged(change, this);
				}
			}
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000D0258 File Offset: 0x000CE458
		internal void ItemsChanged(int change, MenuItem item)
		{
			if (change == 4 && this.data != null && this.data.baseItem != null && this.data.baseItem.MenuItems.Contains(item))
			{
				if (this.menu != null && this.menu.created)
				{
					this.UpdateMenuItem(true);
					base.CreateMenuItems();
					return;
				}
				if (this.data != null)
				{
					for (MenuItem firstItem = this.data.firstItem; firstItem != null; firstItem = firstItem.nextLinkedItem)
					{
						if (firstItem.created)
						{
							MenuItem item2 = item.CloneMenu();
							item.data.AddItem(item2);
							firstItem.MenuItems.Add(item2);
							return;
						}
					}
				}
			}
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000D030C File Offset: 0x000CE50C
		internal Form[] FindMdiForms()
		{
			Form[] array = null;
			MainMenu mainMenu = base.GetMainMenu();
			Form form = null;
			if (mainMenu != null)
			{
				form = mainMenu.GetFormUnsafe();
			}
			if (form != null)
			{
				array = form.MdiChildren;
			}
			if (array == null)
			{
				array = new Form[0];
			}
			return array;
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000D0344 File Offset: 0x000CE544
		private void PopulateMdiList()
		{
			this.data.SetState(512, true);
			try
			{
				MenuItem.CleanListItems(this);
				Form[] array = this.FindMdiForms();
				if (array != null && array.Length != 0)
				{
					Form activeMdiChild = base.GetMainMenu().GetFormUnsafe().ActiveMdiChild;
					if (this.MenuItems.Count > 0)
					{
						MenuItem menuItem = (MenuItem)Activator.CreateInstance(base.GetType());
						menuItem.data.UserData = new MenuItem.MdiListUserData();
						menuItem.Text = "-";
						this.MenuItems.Add(menuItem);
					}
					int num = 0;
					int num2 = 1;
					int num3 = 0;
					bool flag = false;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Visible)
						{
							num++;
							if ((flag && num3 < 9) || (!flag && num3 < 8) || array[i].Equals(activeMdiChild))
							{
								MenuItem menuItem2 = (MenuItem)Activator.CreateInstance(base.GetType());
								menuItem2.data.UserData = new MenuItem.MdiListFormData(this, i);
								if (array[i].Equals(activeMdiChild))
								{
									menuItem2.Checked = true;
									flag = true;
								}
								menuItem2.Text = string.Format(CultureInfo.CurrentUICulture, "&{0} {1}", new object[]
								{
									num2,
									array[i].Text
								});
								num2++;
								num3++;
								this.MenuItems.Add(menuItem2);
							}
						}
					}
					if (num > 9)
					{
						MenuItem menuItem3 = (MenuItem)Activator.CreateInstance(base.GetType());
						menuItem3.data.UserData = new MenuItem.MdiListMoreWindowsData(this);
						menuItem3.Text = SR.GetString("MDIMenuMoreWindows");
						this.MenuItems.Add(menuItem3);
					}
				}
			}
			finally
			{
				this.data.SetState(512, false);
			}
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000D0534 File Offset: 0x000CE734
		public virtual MenuItem MergeMenu()
		{
			MenuItem menuItem = (MenuItem)Activator.CreateInstance(base.GetType());
			this.data.AddItem(menuItem);
			menuItem.MergeMenu(this);
			return menuItem;
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x000D0566 File Offset: 0x000CE766
		public void MergeMenu(MenuItem itemSrc)
		{
			base.MergeMenu(itemSrc);
			itemSrc.data.AddItem(this);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000D057C File Offset: 0x000CE77C
		protected virtual void OnClick(EventArgs e)
		{
			if (this.data.UserData is MenuItem.MdiListUserData)
			{
				((MenuItem.MdiListUserData)this.data.UserData).OnClick(e);
				return;
			}
			if (this.data.baseItem != this)
			{
				this.data.baseItem.OnClick(e);
				return;
			}
			if (this.data.onClick != null)
			{
				this.data.onClick(this, e);
			}
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000D05F4 File Offset: 0x000CE7F4
		protected virtual void OnDrawItem(DrawItemEventArgs e)
		{
			if (this.data.baseItem != this)
			{
				this.data.baseItem.OnDrawItem(e);
				return;
			}
			if (this.data.onDrawItem != null)
			{
				this.data.onDrawItem(this, e);
			}
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000D0640 File Offset: 0x000CE840
		protected virtual void OnMeasureItem(MeasureItemEventArgs e)
		{
			if (this.data.baseItem != this)
			{
				this.data.baseItem.OnMeasureItem(e);
				return;
			}
			if (this.data.onMeasureItem != null)
			{
				this.data.onMeasureItem(this, e);
			}
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000D068C File Offset: 0x000CE88C
		protected virtual void OnPopup(EventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < base.ItemCount; i++)
			{
				if (this.items[i].MdiList)
				{
					flag = true;
					this.items[i].UpdateMenuItem(true);
				}
			}
			if (flag || (this.hasHandle && !this.IsParent))
			{
				this.UpdateMenuItem(true);
			}
			if (this.data.baseItem != this)
			{
				this.data.baseItem.OnPopup(e);
			}
			else if (this.data.onPopup != null)
			{
				this.data.onPopup(this, e);
			}
			for (int j = 0; j < base.ItemCount; j++)
			{
				this.items[j].UpdateMenuItemIfDirty();
			}
			if (this.MdiList)
			{
				this.PopulateMdiList();
			}
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000D0754 File Offset: 0x000CE954
		protected virtual void OnSelect(EventArgs e)
		{
			if (this.data.baseItem != this)
			{
				this.data.baseItem.OnSelect(e);
				return;
			}
			if (this.data.onSelect != null)
			{
				this.data.onSelect(this, e);
			}
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000D07A0 File Offset: 0x000CE9A0
		protected virtual void OnInitMenuPopup(EventArgs e)
		{
			this.OnPopup(e);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000D07A9 File Offset: 0x000CE9A9
		internal virtual void _OnInitMenuPopup(EventArgs e)
		{
			this.OnInitMenuPopup(e);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000D07B2 File Offset: 0x000CE9B2
		public void PerformClick()
		{
			this.OnClick(EventArgs.Empty);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000D07BF File Offset: 0x000CE9BF
		public virtual void PerformSelect()
		{
			this.OnSelect(EventArgs.Empty);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000D07CC File Offset: 0x000CE9CC
		internal virtual bool ShortcutClick()
		{
			if (this.menu is MenuItem)
			{
				MenuItem menuItem = (MenuItem)this.menu;
				if (!menuItem.ShortcutClick() || this.menu != menuItem)
				{
					return false;
				}
			}
			if ((this.data.State & 3) != 0)
			{
				return false;
			}
			if (base.ItemCount > 0)
			{
				this.OnPopup(EventArgs.Empty);
			}
			else
			{
				this.OnClick(EventArgs.Empty);
			}
			return true;
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000D0838 File Offset: 0x000CEA38
		public override string ToString()
		{
			string str = base.ToString();
			string str2 = string.Empty;
			if (this.data != null && this.data.caption != null)
			{
				str2 = this.data.caption;
			}
			return str + ", Text: " + str2;
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000D087F File Offset: 0x000CEA7F
		internal void UpdateMenuItemIfDirty()
		{
			if (this.dataVersion != this.data.version)
			{
				this.UpdateMenuItem(true);
			}
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000D089C File Offset: 0x000CEA9C
		internal void UpdateItemRtl(bool setRightToLeftBit)
		{
			if (!this.menuItemIsCreated)
			{
				return;
			}
			NativeMethods.MENUITEMINFO_T menuiteminfo_T = new NativeMethods.MENUITEMINFO_T();
			menuiteminfo_T.fMask = 21;
			menuiteminfo_T.dwTypeData = new string('\0', this.Text.Length + 2);
			menuiteminfo_T.cbSize = Marshal.SizeOf(typeof(NativeMethods.MENUITEMINFO_T));
			menuiteminfo_T.cch = menuiteminfo_T.dwTypeData.Length - 1;
			UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this.menu, this.menu.handle), this.MenuID, false, menuiteminfo_T);
			if (setRightToLeftBit)
			{
				menuiteminfo_T.fType |= 24576;
			}
			else
			{
				menuiteminfo_T.fType &= -24577;
			}
			UnsafeNativeMethods.SetMenuItemInfo(new HandleRef(this.menu, this.menu.handle), this.MenuID, false, menuiteminfo_T);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000D0974 File Offset: 0x000CEB74
		internal void UpdateMenuItem(bool force)
		{
			if (this.menu == null || !this.menu.created)
			{
				return;
			}
			if (force || this.menu is MainMenu || this.menu is ContextMenu)
			{
				NativeMethods.MENUITEMINFO_T menuiteminfo_T = this.CreateMenuItemInfo();
				UnsafeNativeMethods.SetMenuItemInfo(new HandleRef(this.menu, this.menu.handle), this.MenuID, false, menuiteminfo_T);
				if (this.hasHandle && menuiteminfo_T.hSubMenu == IntPtr.Zero)
				{
					base.ClearHandles();
				}
				this.hasHandle = (menuiteminfo_T.hSubMenu != IntPtr.Zero);
				this.dataVersion = this.data.version;
				if (this.menu is MainMenu)
				{
					Form formUnsafe = ((MainMenu)this.menu).GetFormUnsafe();
					if (formUnsafe != null)
					{
						SafeNativeMethods.DrawMenuBar(new HandleRef(formUnsafe, formUnsafe.Handle));
					}
				}
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000D0A5C File Offset: 0x000CEC5C
		internal void WmDrawItem(ref Message m)
		{
			NativeMethods.DRAWITEMSTRUCT drawitemstruct = (NativeMethods.DRAWITEMSTRUCT)m.GetLParam(typeof(NativeMethods.DRAWITEMSTRUCT));
			IntPtr intPtr = Control.SetUpPalette(drawitemstruct.hDC, false, false);
			try
			{
				Graphics graphics = Graphics.FromHdcInternal(drawitemstruct.hDC);
				try
				{
					this.OnDrawItem(new DrawItemEventArgs(graphics, SystemInformation.MenuFont, Rectangle.FromLTRB(drawitemstruct.rcItem.left, drawitemstruct.rcItem.top, drawitemstruct.rcItem.right, drawitemstruct.rcItem.bottom), this.Index, (DrawItemState)drawitemstruct.itemState));
				}
				finally
				{
					graphics.Dispose();
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.SelectPalette(new HandleRef(null, drawitemstruct.hDC), new HandleRef(null, intPtr), 0);
				}
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000D0B40 File Offset: 0x000CED40
		internal void WmMeasureItem(ref Message m)
		{
			NativeMethods.MEASUREITEMSTRUCT measureitemstruct = (NativeMethods.MEASUREITEMSTRUCT)m.GetLParam(typeof(NativeMethods.MEASUREITEMSTRUCT));
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			Graphics graphics = Graphics.FromHdcInternal(dc);
			MeasureItemEventArgs measureItemEventArgs = new MeasureItemEventArgs(graphics, this.Index);
			try
			{
				this.OnMeasureItem(measureItemEventArgs);
			}
			finally
			{
				graphics.Dispose();
			}
			UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			measureitemstruct.itemHeight = measureItemEventArgs.ItemHeight;
			measureitemstruct.itemWidth = measureItemEventArgs.ItemWidth;
			Marshal.StructureToPtr(measureitemstruct, m.LParam, false);
			m.Result = (IntPtr)1;
		}

		// Token: 0x04001306 RID: 4870
		internal const int STATE_BARBREAK = 32;

		// Token: 0x04001307 RID: 4871
		internal const int STATE_BREAK = 64;

		// Token: 0x04001308 RID: 4872
		internal const int STATE_CHECKED = 8;

		// Token: 0x04001309 RID: 4873
		internal const int STATE_DEFAULT = 4096;

		// Token: 0x0400130A RID: 4874
		internal const int STATE_DISABLED = 3;

		// Token: 0x0400130B RID: 4875
		internal const int STATE_RADIOCHECK = 512;

		// Token: 0x0400130C RID: 4876
		internal const int STATE_HIDDEN = 65536;

		// Token: 0x0400130D RID: 4877
		internal const int STATE_MDILIST = 131072;

		// Token: 0x0400130E RID: 4878
		internal const int STATE_CLONE_MASK = 201579;

		// Token: 0x0400130F RID: 4879
		internal const int STATE_OWNERDRAW = 256;

		// Token: 0x04001310 RID: 4880
		internal const int STATE_INMDIPOPUP = 512;

		// Token: 0x04001311 RID: 4881
		internal const int STATE_HILITE = 128;

		// Token: 0x04001312 RID: 4882
		private Menu menu;

		// Token: 0x04001313 RID: 4883
		private bool hasHandle;

		// Token: 0x04001314 RID: 4884
		private MenuItem.MenuItemData data;

		// Token: 0x04001315 RID: 4885
		private int dataVersion;

		// Token: 0x04001316 RID: 4886
		private MenuItem nextLinkedItem;

		// Token: 0x04001317 RID: 4887
		private static Hashtable allCreatedMenuItems = new Hashtable();

		// Token: 0x04001318 RID: 4888
		private const uint firstUniqueID = 3221225472U;

		// Token: 0x04001319 RID: 4889
		private static long nextUniqueID = (long)((ulong)-1073741824);

		// Token: 0x0400131A RID: 4890
		private uint uniqueID;

		// Token: 0x0400131B RID: 4891
		private IntPtr msaaMenuInfoPtr;

		// Token: 0x0400131C RID: 4892
		private bool menuItemIsCreated;

		// Token: 0x0200061B RID: 1563
		private struct MsaaMenuInfoWithId
		{
			// Token: 0x06005E16 RID: 24086 RVA: 0x00186A3B File Offset: 0x00184C3B
			public MsaaMenuInfoWithId(string text, uint uniqueID)
			{
				this.msaaMenuInfo = new NativeMethods.MSAAMENUINFO(text);
				this.uniqueID = uniqueID;
			}

			// Token: 0x04003A1A RID: 14874
			public NativeMethods.MSAAMENUINFO msaaMenuInfo;

			// Token: 0x04003A1B RID: 14875
			public uint uniqueID;
		}

		// Token: 0x0200061C RID: 1564
		internal class MenuItemData : ICommandExecutor
		{
			// Token: 0x06005E17 RID: 24087 RVA: 0x00186A50 File Offset: 0x00184C50
			internal MenuItemData(MenuItem baseItem, MenuMerge mergeType, int mergeOrder, Shortcut shortcut, bool showShortcut, string caption, EventHandler onClick, EventHandler onPopup, EventHandler onSelect, DrawItemEventHandler onDrawItem, MeasureItemEventHandler onMeasureItem)
			{
				this.AddItem(baseItem);
				this.mergeType = mergeType;
				this.mergeOrder = mergeOrder;
				this.shortcut = shortcut;
				this.showShortcut = showShortcut;
				this.caption = ((caption == null) ? "" : caption);
				this.onClick = onClick;
				this.onPopup = onPopup;
				this.onSelect = onSelect;
				this.onDrawItem = onDrawItem;
				this.onMeasureItem = onMeasureItem;
				this.version = 1;
				this.mnemonic = -1;
			}

			// Token: 0x17001695 RID: 5781
			// (get) Token: 0x06005E18 RID: 24088 RVA: 0x00186AD1 File Offset: 0x00184CD1
			// (set) Token: 0x06005E19 RID: 24089 RVA: 0x00186AE2 File Offset: 0x00184CE2
			internal bool OwnerDraw
			{
				get
				{
					return (this.State & 256) != 0;
				}
				set
				{
					this.SetState(256, value);
				}
			}

			// Token: 0x17001696 RID: 5782
			// (get) Token: 0x06005E1A RID: 24090 RVA: 0x00186AF0 File Offset: 0x00184CF0
			// (set) Token: 0x06005E1B RID: 24091 RVA: 0x00186B00 File Offset: 0x00184D00
			internal bool MdiList
			{
				get
				{
					return this.HasState(131072);
				}
				set
				{
					if ((this.state & 131072) != 0 != value)
					{
						this.SetState(131072, value);
						for (MenuItem nextLinkedItem = this.firstItem; nextLinkedItem != null; nextLinkedItem = nextLinkedItem.nextLinkedItem)
						{
							nextLinkedItem.ItemsChanged(2);
						}
					}
				}
			}

			// Token: 0x17001697 RID: 5783
			// (get) Token: 0x06005E1C RID: 24092 RVA: 0x00186B45 File Offset: 0x00184D45
			// (set) Token: 0x06005E1D RID: 24093 RVA: 0x00186B4D File Offset: 0x00184D4D
			internal MenuMerge MergeType
			{
				get
				{
					return this.mergeType;
				}
				set
				{
					if (this.mergeType != value)
					{
						this.mergeType = value;
						this.ItemsChanged(3);
					}
				}
			}

			// Token: 0x17001698 RID: 5784
			// (get) Token: 0x06005E1E RID: 24094 RVA: 0x00186B66 File Offset: 0x00184D66
			// (set) Token: 0x06005E1F RID: 24095 RVA: 0x00186B6E File Offset: 0x00184D6E
			internal int MergeOrder
			{
				get
				{
					return this.mergeOrder;
				}
				set
				{
					if (this.mergeOrder != value)
					{
						this.mergeOrder = value;
						this.ItemsChanged(3);
					}
				}
			}

			// Token: 0x17001699 RID: 5785
			// (get) Token: 0x06005E20 RID: 24096 RVA: 0x00186B87 File Offset: 0x00184D87
			internal char Mnemonic
			{
				get
				{
					if (this.mnemonic == -1)
					{
						this.mnemonic = (short)WindowsFormsUtils.GetMnemonic(this.caption, true);
					}
					return (char)this.mnemonic;
				}
			}

			// Token: 0x1700169A RID: 5786
			// (get) Token: 0x06005E21 RID: 24097 RVA: 0x00186BAC File Offset: 0x00184DAC
			internal int State
			{
				get
				{
					return this.state;
				}
			}

			// Token: 0x1700169B RID: 5787
			// (get) Token: 0x06005E22 RID: 24098 RVA: 0x00186BB4 File Offset: 0x00184DB4
			// (set) Token: 0x06005E23 RID: 24099 RVA: 0x00186BC5 File Offset: 0x00184DC5
			internal bool Visible
			{
				get
				{
					return (this.state & 65536) == 0;
				}
				set
				{
					if ((this.state & 65536) == 0 != value)
					{
						this.state = (value ? (this.state & -65537) : (this.state | 65536));
						this.ItemsChanged(1);
					}
				}
			}

			// Token: 0x1700169C RID: 5788
			// (get) Token: 0x06005E24 RID: 24100 RVA: 0x00186C03 File Offset: 0x00184E03
			// (set) Token: 0x06005E25 RID: 24101 RVA: 0x00186C0B File Offset: 0x00184E0B
			internal object UserData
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

			// Token: 0x06005E26 RID: 24102 RVA: 0x00186C14 File Offset: 0x00184E14
			internal void AddItem(MenuItem item)
			{
				if (item.data != this)
				{
					if (item.data != null)
					{
						item.data.RemoveItem(item);
					}
					item.nextLinkedItem = this.firstItem;
					this.firstItem = item;
					if (this.baseItem == null)
					{
						this.baseItem = item;
					}
					item.data = this;
					item.dataVersion = 0;
					item.UpdateMenuItem(false);
				}
			}

			// Token: 0x06005E27 RID: 24103 RVA: 0x00186C75 File Offset: 0x00184E75
			public void Execute()
			{
				if (this.baseItem != null)
				{
					this.baseItem.OnClick(EventArgs.Empty);
				}
			}

			// Token: 0x06005E28 RID: 24104 RVA: 0x00186C8F File Offset: 0x00184E8F
			internal int GetMenuID()
			{
				if (this.cmd == null)
				{
					this.cmd = new Command(this);
				}
				return this.cmd.ID;
			}

			// Token: 0x06005E29 RID: 24105 RVA: 0x00186CB0 File Offset: 0x00184EB0
			internal void ItemsChanged(int change)
			{
				for (MenuItem nextLinkedItem = this.firstItem; nextLinkedItem != null; nextLinkedItem = nextLinkedItem.nextLinkedItem)
				{
					if (nextLinkedItem.menu != null)
					{
						nextLinkedItem.menu.ItemsChanged(change);
					}
				}
			}

			// Token: 0x06005E2A RID: 24106 RVA: 0x00186CE4 File Offset: 0x00184EE4
			internal void RemoveItem(MenuItem item)
			{
				if (item == this.firstItem)
				{
					this.firstItem = item.nextLinkedItem;
				}
				else
				{
					MenuItem nextLinkedItem = this.firstItem;
					while (item != nextLinkedItem.nextLinkedItem)
					{
						nextLinkedItem = nextLinkedItem.nextLinkedItem;
					}
					nextLinkedItem.nextLinkedItem = item.nextLinkedItem;
				}
				item.nextLinkedItem = null;
				item.data = null;
				item.dataVersion = 0;
				if (item == this.baseItem)
				{
					this.baseItem = this.firstItem;
				}
				if (this.firstItem == null)
				{
					this.onClick = null;
					this.onPopup = null;
					this.onSelect = null;
					this.onDrawItem = null;
					this.onMeasureItem = null;
					if (this.cmd != null)
					{
						this.cmd.Dispose();
						this.cmd = null;
					}
				}
			}

			// Token: 0x06005E2B RID: 24107 RVA: 0x00186D9C File Offset: 0x00184F9C
			internal void SetCaption(string value)
			{
				if (value == null)
				{
					value = "";
				}
				if (!this.caption.Equals(value))
				{
					this.caption = value;
					this.UpdateMenuItems();
				}
			}

			// Token: 0x06005E2C RID: 24108 RVA: 0x00186DC3 File Offset: 0x00184FC3
			internal bool HasState(int flag)
			{
				return (this.State & flag) == flag;
			}

			// Token: 0x06005E2D RID: 24109 RVA: 0x00186DD0 File Offset: 0x00184FD0
			internal void SetState(int flag, bool value)
			{
				if ((this.state & flag) != 0 != value)
				{
					this.state = (value ? (this.state | flag) : (this.state & ~flag));
					this.UpdateMenuItems();
				}
			}

			// Token: 0x06005E2E RID: 24110 RVA: 0x00186E04 File Offset: 0x00185004
			internal void UpdateMenuItems()
			{
				this.version++;
				for (MenuItem nextLinkedItem = this.firstItem; nextLinkedItem != null; nextLinkedItem = nextLinkedItem.nextLinkedItem)
				{
					nextLinkedItem.UpdateMenuItem(true);
				}
			}

			// Token: 0x04003A1C RID: 14876
			internal MenuItem baseItem;

			// Token: 0x04003A1D RID: 14877
			internal MenuItem firstItem;

			// Token: 0x04003A1E RID: 14878
			private int state;

			// Token: 0x04003A1F RID: 14879
			internal int version;

			// Token: 0x04003A20 RID: 14880
			internal MenuMerge mergeType;

			// Token: 0x04003A21 RID: 14881
			internal int mergeOrder;

			// Token: 0x04003A22 RID: 14882
			internal string caption;

			// Token: 0x04003A23 RID: 14883
			internal short mnemonic;

			// Token: 0x04003A24 RID: 14884
			internal Shortcut shortcut;

			// Token: 0x04003A25 RID: 14885
			internal bool showShortcut;

			// Token: 0x04003A26 RID: 14886
			internal EventHandler onClick;

			// Token: 0x04003A27 RID: 14887
			internal EventHandler onPopup;

			// Token: 0x04003A28 RID: 14888
			internal EventHandler onSelect;

			// Token: 0x04003A29 RID: 14889
			internal DrawItemEventHandler onDrawItem;

			// Token: 0x04003A2A RID: 14890
			internal MeasureItemEventHandler onMeasureItem;

			// Token: 0x04003A2B RID: 14891
			private object userData;

			// Token: 0x04003A2C RID: 14892
			internal Command cmd;
		}

		// Token: 0x0200061D RID: 1565
		private class MdiListUserData
		{
			// Token: 0x06005E2F RID: 24111 RVA: 0x0000704A File Offset: 0x0000524A
			public virtual void OnClick(EventArgs e)
			{
			}
		}

		// Token: 0x0200061E RID: 1566
		private class MdiListFormData : MenuItem.MdiListUserData
		{
			// Token: 0x06005E31 RID: 24113 RVA: 0x00186E39 File Offset: 0x00185039
			public MdiListFormData(MenuItem parentItem, int boundFormIndex)
			{
				this.boundIndex = boundFormIndex;
				this.parent = parentItem;
			}

			// Token: 0x06005E32 RID: 24114 RVA: 0x00186E50 File Offset: 0x00185050
			public override void OnClick(EventArgs e)
			{
				if (this.boundIndex != -1)
				{
					IntSecurity.ModifyFocus.Assert();
					try
					{
						Form[] array = this.parent.FindMdiForms();
						if (array != null && array.Length > this.boundIndex)
						{
							Form form = array[this.boundIndex];
							form.Activate();
							if (form.ActiveControl != null && !form.ActiveControl.Focused)
							{
								form.ActiveControl.Focus();
							}
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}

			// Token: 0x04003A2D RID: 14893
			private MenuItem parent;

			// Token: 0x04003A2E RID: 14894
			private int boundIndex;
		}

		// Token: 0x0200061F RID: 1567
		private class MdiListMoreWindowsData : MenuItem.MdiListUserData
		{
			// Token: 0x06005E33 RID: 24115 RVA: 0x00186ED4 File Offset: 0x001850D4
			public MdiListMoreWindowsData(MenuItem parent)
			{
				this.parent = parent;
			}

			// Token: 0x06005E34 RID: 24116 RVA: 0x00186EE4 File Offset: 0x001850E4
			public override void OnClick(EventArgs e)
			{
				Form[] array = this.parent.FindMdiForms();
				Form activeMdiChild = this.parent.GetMainMenu().GetFormUnsafe().ActiveMdiChild;
				if (array != null && array.Length != 0 && activeMdiChild != null)
				{
					IntSecurity.AllWindows.Assert();
					try
					{
						using (MdiWindowDialog mdiWindowDialog = new MdiWindowDialog())
						{
							mdiWindowDialog.SetItems(activeMdiChild, array);
							DialogResult dialogResult = mdiWindowDialog.ShowDialog();
							if (dialogResult == DialogResult.OK)
							{
								mdiWindowDialog.ActiveChildForm.Activate();
								if (mdiWindowDialog.ActiveChildForm.ActiveControl != null && !mdiWindowDialog.ActiveChildForm.ActiveControl.Focused)
								{
									mdiWindowDialog.ActiveChildForm.ActiveControl.Focus();
								}
							}
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}

			// Token: 0x04003A2F RID: 14895
			private MenuItem parent;
		}
	}
}
