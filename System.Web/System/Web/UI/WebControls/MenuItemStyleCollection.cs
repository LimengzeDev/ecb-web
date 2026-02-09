using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000473 RID: 1139
	public sealed class MenuItemStyleCollection : StateManagedCollection
	{
		// Token: 0x0600384F RID: 14415 RVA: 0x00095D5F File Offset: 0x00093F5F
		internal MenuItemStyleCollection()
		{
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x000B793C File Offset: 0x000B5B3C
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is MenuItemStyle)
			{
				MenuItemStyle menuItemStyle = (MenuItemStyle)value;
				menuItemStyle.Font.Underline = menuItemStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("MenuItemStyleCollection_InvalidArgument"), "value");
		}

		// Token: 0x17001082 RID: 4226
		public MenuItemStyle this[int i]
		{
			get
			{
				return (MenuItemStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(MenuItemStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(MenuItemStyle style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(MenuItemStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(MenuItemStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, MenuItemStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x000B79A3 File Offset: 0x000B5BA3
		protected override object CreateKnownType(int index)
		{
			return new MenuItemStyle();
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000B79AA File Offset: 0x000B5BAA
		protected override Type[] GetKnownTypes()
		{
			return MenuItemStyleCollection.knownTypes;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(MenuItemStyle style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x000B79B1 File Offset: 0x000B5BB1
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemStyle)
			{
				((MenuItemStyle)o).SetDirty();
			}
		}

		// Token: 0x0400227B RID: 8827
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(MenuItemStyle)
		};
	}
}
