using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002E2 RID: 738
	[ToolboxItemFilter("System.Windows.Forms")]
	[ListBindable(false)]
	public abstract class Menu : Component
	{
		// Token: 0x06002C51 RID: 11345 RVA: 0x000CEBF3 File Offset: 0x000CCDF3
		protected Menu(MenuItem[] items)
		{
			if (items != null)
			{
				this.MenuItems.AddRange(items);
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002C52 RID: 11346 RVA: 0x000CEC0A File Offset: 0x000CCE0A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlHandleDescr")]
		public IntPtr Handle
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					this.handle = this.CreateMenuHandle();
				}
				this.CreateMenuItems();
				return this.handle;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000CEC36 File Offset: 0x000CCE36
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MenuIsParentDescr")]
		public virtual bool IsParent
		{
			[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return this.items != null && this.ItemCount > 0;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002C54 RID: 11348 RVA: 0x000CEC4B File Offset: 0x000CCE4B
		internal int ItemCount
		{
			get
			{
				return this._itemCount;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000CEC54 File Offset: 0x000CCE54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MenuMDIListItemDescr")]
		public MenuItem MdiListItem
		{
			get
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					MenuItem menuItem = this.items[i];
					if (menuItem.MdiList)
					{
						return menuItem;
					}
					if (menuItem.IsParent)
					{
						menuItem = menuItem.MdiListItem;
						if (menuItem != null)
						{
							return menuItem;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002C56 RID: 11350 RVA: 0x000CEC9A File Offset: 0x000CCE9A
		// (set) Token: 0x06002C57 RID: 11351 RVA: 0x000CECA8 File Offset: 0x000CCEA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Name
		{
			get
			{
				return WindowsFormsUtils.GetComponentName(this, this.name);
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					this.name = null;
				}
				else
				{
					this.name = value;
				}
				if (this.Site != null)
				{
					this.Site.Name = this.name;
				}
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06002C58 RID: 11352 RVA: 0x000CECDE File Offset: 0x000CCEDE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("MenuMenuItemsDescr")]
		[MergableProperty(false)]
		public Menu.MenuItemCollection MenuItems
		{
			get
			{
				if (this.itemsCollection == null)
				{
					this.itemsCollection = new Menu.MenuItemCollection(this);
				}
				return this.itemsCollection;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002C59 RID: 11353 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal virtual bool RenderIsRightToLeft
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002C5A RID: 11354 RVA: 0x000CECFA File Offset: 0x000CCEFA
		// (set) Token: 0x06002C5B RID: 11355 RVA: 0x000CED02 File Offset: 0x000CCF02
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

		// Token: 0x06002C5C RID: 11356 RVA: 0x000CED0C File Offset: 0x000CCF0C
		internal void ClearHandles()
		{
			if (this.handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.DestroyMenu(new HandleRef(this, this.handle));
			}
			this.handle = IntPtr.Zero;
			if (this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].ClearHandles();
				}
				this.created = false;
			}
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000CED78 File Offset: 0x000CCF78
		protected internal void CloneMenu(Menu menuSrc)
		{
			MenuItem[] array = null;
			if (menuSrc.items != null)
			{
				int count = menuSrc.MenuItems.Count;
				array = new MenuItem[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = menuSrc.MenuItems[i].CloneMenu();
				}
			}
			this.MenuItems.Clear();
			if (array != null)
			{
				this.MenuItems.AddRange(array);
			}
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000CEDDC File Offset: 0x000CCFDC
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected virtual IntPtr CreateMenuHandle()
		{
			return UnsafeNativeMethods.CreatePopupMenu();
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000CEDE4 File Offset: 0x000CCFE4
		internal void CreateMenuItems()
		{
			if (!this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].CreateMenuItem();
				}
				this.created = true;
			}
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000CEE20 File Offset: 0x000CD020
		internal void DestroyMenuItems()
		{
			if (this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].ClearHandles();
				}
				while (UnsafeNativeMethods.GetMenuItemCount(new HandleRef(this, this.handle)) > 0)
				{
					UnsafeNativeMethods.RemoveMenu(new HandleRef(this, this.handle), 0, 1024);
				}
				this.created = false;
			}
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000CEE88 File Offset: 0x000CD088
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				while (this.ItemCount > 0)
				{
					MenuItem[] array = this.items;
					int num = this._itemCount - 1;
					this._itemCount = num;
					MenuItem menuItem = array[num];
					if (menuItem.Site != null && menuItem.Site.Container != null)
					{
						menuItem.Site.Container.Remove(menuItem);
					}
					menuItem.Menu = null;
					menuItem.Dispose();
				}
				this.items = null;
			}
			if (this.handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.DestroyMenu(new HandleRef(this, this.handle));
				this.handle = IntPtr.Zero;
				if (disposing)
				{
					this.ClearHandles();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000CEF35 File Offset: 0x000CD135
		public MenuItem FindMenuItem(int type, IntPtr value)
		{
			IntSecurity.ControlFromHandleOrLocation.Demand();
			return this.FindMenuItemInternal(type, value);
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000CEF4C File Offset: 0x000CD14C
		private MenuItem FindMenuItemInternal(int type, IntPtr value)
		{
			for (int i = 0; i < this.ItemCount; i++)
			{
				MenuItem menuItem = this.items[i];
				if (type != 0)
				{
					if (type == 1)
					{
						if (menuItem.Shortcut == (Shortcut)((int)value))
						{
							return menuItem;
						}
					}
				}
				else if (menuItem.handle == value)
				{
					return menuItem;
				}
				menuItem = menuItem.FindMenuItemInternal(type, value);
				if (menuItem != null)
				{
					return menuItem;
				}
			}
			return null;
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000CEFAC File Offset: 0x000CD1AC
		protected int FindMergePosition(int mergeOrder)
		{
			int i = 0;
			int num = this.ItemCount;
			while (i < num)
			{
				int num2 = (i + num) / 2;
				if (this.items[num2].MergeOrder <= mergeOrder)
				{
					i = num2 + 1;
				}
				else
				{
					num = num2;
				}
			}
			return i;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000CEFE8 File Offset: 0x000CD1E8
		internal int xFindMergePosition(int mergeOrder)
		{
			int result = 0;
			int num = 0;
			while (num < this.ItemCount && this.items[num].MergeOrder <= mergeOrder)
			{
				if (this.items[num].MergeOrder < mergeOrder)
				{
					result = num + 1;
				}
				else if (mergeOrder == this.items[num].MergeOrder)
				{
					result = num;
					break;
				}
				num++;
			}
			return result;
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000CF044 File Offset: 0x000CD244
		internal void UpdateRtl(bool setRightToLeftBit)
		{
			foreach (object obj in this.MenuItems)
			{
				MenuItem menuItem = (MenuItem)obj;
				menuItem.UpdateItemRtl(setRightToLeftBit);
				menuItem.UpdateRtl(setRightToLeftBit);
			}
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000CF0A4 File Offset: 0x000CD2A4
		public ContextMenu GetContextMenu()
		{
			Menu menu = this;
			while (!(menu is ContextMenu))
			{
				if (!(menu is MenuItem))
				{
					return null;
				}
				menu = ((MenuItem)menu).Menu;
			}
			return (ContextMenu)menu;
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x000CF0DC File Offset: 0x000CD2DC
		public MainMenu GetMainMenu()
		{
			Menu menu = this;
			while (!(menu is MainMenu))
			{
				if (!(menu is MenuItem))
				{
					return null;
				}
				menu = ((MenuItem)menu).Menu;
			}
			return (MainMenu)menu;
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000CF111 File Offset: 0x000CD311
		internal virtual void ItemsChanged(int change)
		{
			if (change <= 1)
			{
				this.DestroyMenuItems();
			}
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000CF120 File Offset: 0x000CD320
		private IntPtr MatchKeyToMenuItem(int startItem, char key, Menu.MenuItemKeyComparer comparer)
		{
			int num = -1;
			bool flag = false;
			int num2 = 0;
			while (num2 < this.items.Length && !flag)
			{
				int num3 = (startItem + num2) % this.items.Length;
				MenuItem menuItem = this.items[num3];
				if (menuItem != null && comparer(menuItem, key))
				{
					if (num < 0)
					{
						num = menuItem.MenuIndex;
					}
					else
					{
						flag = true;
					}
				}
				num2++;
			}
			if (num < 0)
			{
				return IntPtr.Zero;
			}
			int high = flag ? 3 : 2;
			return (IntPtr)NativeMethods.Util.MAKELONG(num, high);
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000CF1A0 File Offset: 0x000CD3A0
		public virtual void MergeMenu(Menu menuSrc)
		{
			if (menuSrc == this)
			{
				throw new ArgumentException(SR.GetString("MenuMergeWithSelf"), "menuSrc");
			}
			if (menuSrc.items != null && this.items == null)
			{
				this.MenuItems.Clear();
			}
			for (int i = 0; i < menuSrc.ItemCount; i++)
			{
				MenuItem menuItem = menuSrc.items[i];
				MenuMerge mergeType = menuItem.MergeType;
				if (mergeType != MenuMerge.Add)
				{
					if (mergeType - MenuMerge.Replace <= 1)
					{
						int mergeOrder = menuItem.MergeOrder;
						int j = this.xFindMergePosition(mergeOrder);
						while (j < this.ItemCount)
						{
							MenuItem menuItem2 = this.items[j];
							if (menuItem2.MergeOrder != mergeOrder)
							{
								this.MenuItems.Add(j, menuItem.MergeMenu());
								goto IL_11D;
							}
							if (menuItem2.MergeType != MenuMerge.Add)
							{
								if (menuItem.MergeType != MenuMerge.MergeItems || menuItem2.MergeType != MenuMerge.MergeItems)
								{
									menuItem2.Dispose();
									this.MenuItems.Add(j, menuItem.MergeMenu());
									goto IL_11D;
								}
								menuItem2.MergeMenu(menuItem);
								goto IL_11D;
							}
							else
							{
								j++;
							}
						}
						this.MenuItems.Add(j, menuItem.MergeMenu());
					}
				}
				else
				{
					this.MenuItems.Add(this.FindMergePosition(menuItem.MergeOrder), menuItem.MergeMenu());
				}
				IL_11D:;
			}
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000CF2DC File Offset: 0x000CD4DC
		internal virtual bool ProcessInitMenuPopup(IntPtr handle)
		{
			MenuItem menuItem = this.FindMenuItemInternal(0, handle);
			if (menuItem != null)
			{
				menuItem._OnInitMenuPopup(EventArgs.Empty);
				menuItem.CreateMenuItems();
				return true;
			}
			return false;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000CF30C File Offset: 0x000CD50C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal virtual bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			MenuItem menuItem = this.FindMenuItemInternal(1, (IntPtr)((int)keyData));
			return menuItem != null && menuItem.ShortcutClick();
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000CF334 File Offset: 0x000CD534
		internal int SelectedMenuItemIndex
		{
			get
			{
				for (int i = 0; i < this.items.Length; i++)
				{
					MenuItem menuItem = this.items[i];
					if (menuItem != null && menuItem.Selected)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000CF36C File Offset: 0x000CD56C
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Items.Count: " + this.ItemCount.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000CF3A0 File Offset: 0x000CD5A0
		internal void WmMenuChar(ref Message m)
		{
			Menu menu = (m.LParam == this.handle) ? this : this.FindMenuItemInternal(0, m.LParam);
			if (menu == null)
			{
				return;
			}
			char key = char.ToUpper((char)NativeMethods.Util.LOWORD(m.WParam), CultureInfo.CurrentCulture);
			m.Result = menu.WmMenuCharInternal(key);
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000CF3FC File Offset: 0x000CD5FC
		internal IntPtr WmMenuCharInternal(char key)
		{
			int startItem = (this.SelectedMenuItemIndex + 1) % this.items.Length;
			IntPtr intPtr = this.MatchKeyToMenuItem(startItem, key, new Menu.MenuItemKeyComparer(this.CheckOwnerDrawItemWithMnemonic));
			if (intPtr == IntPtr.Zero)
			{
				intPtr = this.MatchKeyToMenuItem(startItem, key, new Menu.MenuItemKeyComparer(this.CheckOwnerDrawItemNoMnemonic));
			}
			return intPtr;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000CF453 File Offset: 0x000CD653
		private bool CheckOwnerDrawItemWithMnemonic(MenuItem mi, char key)
		{
			return mi.OwnerDraw && mi.Mnemonic == key;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000CF468 File Offset: 0x000CD668
		private bool CheckOwnerDrawItemNoMnemonic(MenuItem mi, char key)
		{
			return mi.OwnerDraw && mi.Mnemonic == '\0' && mi.Text.Length > 0 && char.ToUpper(mi.Text[0], CultureInfo.CurrentCulture) == key;
		}

		// Token: 0x040012F2 RID: 4850
		internal const int CHANGE_ITEMS = 0;

		// Token: 0x040012F3 RID: 4851
		internal const int CHANGE_VISIBLE = 1;

		// Token: 0x040012F4 RID: 4852
		internal const int CHANGE_MDI = 2;

		// Token: 0x040012F5 RID: 4853
		internal const int CHANGE_MERGE = 3;

		// Token: 0x040012F6 RID: 4854
		internal const int CHANGE_ITEMADDED = 4;

		// Token: 0x040012F7 RID: 4855
		public const int FindHandle = 0;

		// Token: 0x040012F8 RID: 4856
		public const int FindShortcut = 1;

		// Token: 0x040012F9 RID: 4857
		private Menu.MenuItemCollection itemsCollection;

		// Token: 0x040012FA RID: 4858
		internal MenuItem[] items;

		// Token: 0x040012FB RID: 4859
		private int _itemCount;

		// Token: 0x040012FC RID: 4860
		internal IntPtr handle;

		// Token: 0x040012FD RID: 4861
		internal bool created;

		// Token: 0x040012FE RID: 4862
		private object userData;

		// Token: 0x040012FF RID: 4863
		private string name;

		// Token: 0x02000619 RID: 1561
		// (Invoke) Token: 0x06005DF1 RID: 24049
		private delegate bool MenuItemKeyComparer(MenuItem mi, char key);

		// Token: 0x0200061A RID: 1562
		[ListBindable(false)]
		public class MenuItemCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005DF4 RID: 24052 RVA: 0x0018626E File Offset: 0x0018446E
			public MenuItemCollection(Menu owner)
			{
				this.owner = owner;
			}

			// Token: 0x1700168D RID: 5773
			public virtual MenuItem this[int index]
			{
				get
				{
					if (index < 0 || index >= this.owner.ItemCount)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.owner.items[index];
				}
			}

			// Token: 0x1700168E RID: 5774
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x1700168F RID: 5775
			public virtual MenuItem this[string key]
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

			// Token: 0x17001690 RID: 5776
			// (get) Token: 0x06005DF9 RID: 24057 RVA: 0x0018631D File Offset: 0x0018451D
			public int Count
			{
				get
				{
					return this.owner.ItemCount;
				}
			}

			// Token: 0x17001691 RID: 5777
			// (get) Token: 0x06005DFA RID: 24058 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001692 RID: 5778
			// (get) Token: 0x06005DFB RID: 24059 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001693 RID: 5779
			// (get) Token: 0x06005DFC RID: 24060 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001694 RID: 5780
			// (get) Token: 0x06005DFD RID: 24061 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06005DFE RID: 24062 RVA: 0x0018632C File Offset: 0x0018452C
			public virtual MenuItem Add(string caption)
			{
				MenuItem menuItem = new MenuItem(caption);
				this.Add(menuItem);
				return menuItem;
			}

			// Token: 0x06005DFF RID: 24063 RVA: 0x0018634C File Offset: 0x0018454C
			public virtual MenuItem Add(string caption, EventHandler onClick)
			{
				MenuItem menuItem = new MenuItem(caption, onClick);
				this.Add(menuItem);
				return menuItem;
			}

			// Token: 0x06005E00 RID: 24064 RVA: 0x0018636C File Offset: 0x0018456C
			public virtual MenuItem Add(string caption, MenuItem[] items)
			{
				MenuItem menuItem = new MenuItem(caption, items);
				this.Add(menuItem);
				return menuItem;
			}

			// Token: 0x06005E01 RID: 24065 RVA: 0x0018638A File Offset: 0x0018458A
			public virtual int Add(MenuItem item)
			{
				return this.Add(this.owner.ItemCount, item);
			}

			// Token: 0x06005E02 RID: 24066 RVA: 0x001863A0 File Offset: 0x001845A0
			public virtual int Add(int index, MenuItem item)
			{
				if (item.Menu != null)
				{
					if (this.owner is MenuItem)
					{
						for (MenuItem menuItem = (MenuItem)this.owner; menuItem != null; menuItem = (MenuItem)menuItem.Parent)
						{
							if (menuItem.Equals(item))
							{
								throw new ArgumentException(SR.GetString("MenuItemAlreadyExists", new object[]
								{
									item.Text
								}), "item");
							}
							if (!(menuItem.Parent is MenuItem))
							{
								break;
							}
						}
					}
					if (item.Menu.Equals(this.owner) && index > 0)
					{
						index--;
					}
					item.Menu.MenuItems.Remove(item);
				}
				if (index < 0 || index > this.owner.ItemCount)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.owner.items == null || this.owner.items.Length == this.owner.ItemCount)
				{
					MenuItem[] array = new MenuItem[(this.owner.ItemCount < 2) ? 4 : (this.owner.ItemCount * 2)];
					if (this.owner.ItemCount > 0)
					{
						Array.Copy(this.owner.items, 0, array, 0, this.owner.ItemCount);
					}
					this.owner.items = array;
				}
				Array.Copy(this.owner.items, index, this.owner.items, index + 1, this.owner.ItemCount - index);
				this.owner.items[index] = item;
				this.owner._itemCount++;
				item.Menu = this.owner;
				this.owner.ItemsChanged(0);
				if (this.owner is MenuItem)
				{
					((MenuItem)this.owner).ItemsChanged(4, item);
				}
				return index;
			}

			// Token: 0x06005E03 RID: 24067 RVA: 0x00186598 File Offset: 0x00184798
			public virtual void AddRange(MenuItem[] items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				foreach (MenuItem item in items)
				{
					this.Add(item);
				}
			}

			// Token: 0x06005E04 RID: 24068 RVA: 0x001865CF File Offset: 0x001847CF
			int IList.Add(object value)
			{
				if (value is MenuItem)
				{
					return this.Add((MenuItem)value);
				}
				throw new ArgumentException(SR.GetString("MenuBadMenuItem"), "value");
			}

			// Token: 0x06005E05 RID: 24069 RVA: 0x001865FA File Offset: 0x001847FA
			public bool Contains(MenuItem value)
			{
				return this.IndexOf(value) != -1;
			}

			// Token: 0x06005E06 RID: 24070 RVA: 0x00186609 File Offset: 0x00184809
			bool IList.Contains(object value)
			{
				return value is MenuItem && this.Contains((MenuItem)value);
			}

			// Token: 0x06005E07 RID: 24071 RVA: 0x00186621 File Offset: 0x00184821
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x06005E08 RID: 24072 RVA: 0x00186630 File Offset: 0x00184830
			public MenuItem[] Find(string key, bool searchAllChildren)
			{
				if (key == null || key.Length == 0)
				{
					throw new ArgumentNullException("key", SR.GetString("FindKeyMayNotBeEmptyOrNull"));
				}
				ArrayList arrayList = this.FindInternal(key, searchAllChildren, this, new ArrayList());
				MenuItem[] array = new MenuItem[arrayList.Count];
				arrayList.CopyTo(array, 0);
				return array;
			}

			// Token: 0x06005E09 RID: 24073 RVA: 0x00186684 File Offset: 0x00184884
			private ArrayList FindInternal(string key, bool searchAllChildren, Menu.MenuItemCollection menuItemsToLookIn, ArrayList foundMenuItems)
			{
				if (menuItemsToLookIn == null || foundMenuItems == null)
				{
					return null;
				}
				for (int i = 0; i < menuItemsToLookIn.Count; i++)
				{
					if (menuItemsToLookIn[i] != null && WindowsFormsUtils.SafeCompareStrings(menuItemsToLookIn[i].Name, key, true))
					{
						foundMenuItems.Add(menuItemsToLookIn[i]);
					}
				}
				if (searchAllChildren)
				{
					for (int j = 0; j < menuItemsToLookIn.Count; j++)
					{
						if (menuItemsToLookIn[j] != null && menuItemsToLookIn[j].MenuItems != null && menuItemsToLookIn[j].MenuItems.Count > 0)
						{
							foundMenuItems = this.FindInternal(key, searchAllChildren, menuItemsToLookIn[j].MenuItems, foundMenuItems);
						}
					}
				}
				return foundMenuItems;
			}

			// Token: 0x06005E0A RID: 24074 RVA: 0x00186734 File Offset: 0x00184934
			public int IndexOf(MenuItem value)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i] == value)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06005E0B RID: 24075 RVA: 0x0018675F File Offset: 0x0018495F
			int IList.IndexOf(object value)
			{
				if (value is MenuItem)
				{
					return this.IndexOf((MenuItem)value);
				}
				return -1;
			}

			// Token: 0x06005E0C RID: 24076 RVA: 0x00186778 File Offset: 0x00184978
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

			// Token: 0x06005E0D RID: 24077 RVA: 0x001867F5 File Offset: 0x001849F5
			void IList.Insert(int index, object value)
			{
				if (value is MenuItem)
				{
					this.Add(index, (MenuItem)value);
					return;
				}
				throw new ArgumentException(SR.GetString("MenuBadMenuItem"), "value");
			}

			// Token: 0x06005E0E RID: 24078 RVA: 0x00186822 File Offset: 0x00184A22
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06005E0F RID: 24079 RVA: 0x00186834 File Offset: 0x00184A34
			public virtual void Clear()
			{
				if (this.owner.ItemCount > 0)
				{
					for (int i = 0; i < this.owner.ItemCount; i++)
					{
						this.owner.items[i].Menu = null;
					}
					this.owner._itemCount = 0;
					this.owner.items = null;
					this.owner.ItemsChanged(0);
					if (this.owner is MenuItem)
					{
						((MenuItem)this.owner).UpdateMenuItem(true);
					}
				}
			}

			// Token: 0x06005E10 RID: 24080 RVA: 0x001868BA File Offset: 0x00184ABA
			public void CopyTo(Array dest, int index)
			{
				if (this.owner.ItemCount > 0)
				{
					Array.Copy(this.owner.items, 0, dest, index, this.owner.ItemCount);
				}
			}

			// Token: 0x06005E11 RID: 24081 RVA: 0x001868E8 File Offset: 0x00184AE8
			public IEnumerator GetEnumerator()
			{
				return new WindowsFormsUtils.ArraySubsetEnumerator(this.owner.items, this.owner.ItemCount);
			}

			// Token: 0x06005E12 RID: 24082 RVA: 0x00186908 File Offset: 0x00184B08
			public virtual void RemoveAt(int index)
			{
				if (index < 0 || index >= this.owner.ItemCount)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				MenuItem menuItem = this.owner.items[index];
				menuItem.Menu = null;
				this.owner._itemCount--;
				Array.Copy(this.owner.items, index + 1, this.owner.items, index, this.owner.ItemCount - index);
				this.owner.items[this.owner.ItemCount] = null;
				this.owner.ItemsChanged(0);
				if (this.owner.ItemCount == 0)
				{
					this.Clear();
				}
			}

			// Token: 0x06005E13 RID: 24083 RVA: 0x001869E4 File Offset: 0x00184BE4
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x06005E14 RID: 24084 RVA: 0x00186A09 File Offset: 0x00184C09
			public virtual void Remove(MenuItem item)
			{
				if (item.Menu == this.owner)
				{
					this.RemoveAt(item.Index);
				}
			}

			// Token: 0x06005E15 RID: 24085 RVA: 0x00186A25 File Offset: 0x00184C25
			void IList.Remove(object value)
			{
				if (value is MenuItem)
				{
					this.Remove((MenuItem)value);
				}
			}

			// Token: 0x04003A18 RID: 14872
			private Menu owner;

			// Token: 0x04003A19 RID: 14873
			private int lastAccessedIndex = -1;
		}
	}
}
