using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000470 RID: 1136
	public sealed class MenuItemBindingCollection : StateManagedCollection
	{
		// Token: 0x06003816 RID: 14358 RVA: 0x00095D5F File Offset: 0x00093F5F
		private MenuItemBindingCollection()
		{
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000B6B15 File Offset: 0x000B4D15
		internal MenuItemBindingCollection(Menu owner)
		{
			this._owner = owner;
		}

		// Token: 0x17001077 RID: 4215
		public MenuItemBinding this[int i]
		{
			get
			{
				return (MenuItemBinding)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(MenuItemBinding binding)
		{
			return ((IList)this).Add(binding);
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(MenuItemBinding binding)
		{
			return ((IList)this).Contains(binding);
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(MenuItemBinding[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000B6B3C File Offset: 0x000B4D3C
		protected override object CreateKnownType(int index)
		{
			return new MenuItemBinding();
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000B6B44 File Offset: 0x000B4D44
		private void FindDefaultBinding()
		{
			this._defaultBinding = null;
			foreach (object obj in this)
			{
				MenuItemBinding menuItemBinding = (MenuItemBinding)obj;
				if (menuItemBinding.Depth == -1 && menuItemBinding.DataMember.Length == 0)
				{
					this._defaultBinding = menuItemBinding;
					break;
				}
			}
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000B6BB8 File Offset: 0x000B4DB8
		internal MenuItemBinding GetBinding(string dataMember, int depth)
		{
			MenuItemBinding menuItemBinding = null;
			int num = 0;
			if (dataMember != null && dataMember.Length == 0)
			{
				dataMember = null;
			}
			foreach (object obj in this)
			{
				MenuItemBinding menuItemBinding2 = (MenuItemBinding)obj;
				if (menuItemBinding2.Depth == depth)
				{
					if (string.Equals(menuItemBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase))
					{
						return menuItemBinding2;
					}
					if (num < 1 && menuItemBinding2.DataMember.Length == 0)
					{
						menuItemBinding = menuItemBinding2;
						num = 1;
					}
				}
				else if (string.Equals(menuItemBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase) && num < 2 && menuItemBinding2.Depth == -1)
				{
					menuItemBinding = menuItemBinding2;
					num = 2;
				}
			}
			if (menuItemBinding == null && this._defaultBinding != null)
			{
				if (this._defaultBinding.Depth != -1 || this._defaultBinding.DataMember.Length != 0)
				{
					this.FindDefaultBinding();
				}
				menuItemBinding = this._defaultBinding;
			}
			return menuItemBinding;
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000B6CB0 File Offset: 0x000B4EB0
		protected override Type[] GetKnownTypes()
		{
			return MenuItemBindingCollection.knownTypes;
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(MenuItemBinding value)
		{
			return ((IList)this).IndexOf(value);
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, MenuItemBinding binding)
		{
			((IList)this).Insert(index, binding);
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000B6CB7 File Offset: 0x000B4EB7
		protected override void OnClear()
		{
			this._defaultBinding = null;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x000B6CC0 File Offset: 0x000B4EC0
		protected override void OnRemoveComplete(int index, object value)
		{
			if (value == this._defaultBinding)
			{
				this.FindDefaultBinding();
			}
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000B6CD4 File Offset: 0x000B4ED4
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			MenuItemBinding menuItemBinding = value as MenuItemBinding;
			if (menuItemBinding != null && menuItemBinding.DataMember.Length == 0 && menuItemBinding.Depth == -1)
			{
				this._defaultBinding = menuItemBinding;
			}
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(MenuItemBinding binding)
		{
			((IList)this).Remove(binding);
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000B6D0F File Offset: 0x000B4F0F
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemBinding)
			{
				((MenuItemBinding)o).SetDirty();
			}
		}

		// Token: 0x0400226F RID: 8815
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(MenuItemBinding)
		};

		// Token: 0x04002270 RID: 8816
		private Menu _owner;

		// Token: 0x04002271 RID: 8817
		private MenuItemBinding _defaultBinding;
	}
}
