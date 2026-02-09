using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004FB RID: 1275
	public sealed class TreeNodeBindingCollection : StateManagedCollection
	{
		// Token: 0x06003FE8 RID: 16360 RVA: 0x00095D5F File Offset: 0x00093F5F
		internal TreeNodeBindingCollection()
		{
		}

		// Token: 0x170012B2 RID: 4786
		public TreeNodeBinding this[int i]
		{
			get
			{
				return (TreeNodeBinding)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(TreeNodeBinding binding)
		{
			return ((IList)this).Add(binding);
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(TreeNodeBinding binding)
		{
			return ((IList)this).Contains(binding);
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(TreeNodeBinding[] bindingArray, int index)
		{
			base.CopyTo(bindingArray, index);
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x000CE693 File Offset: 0x000CC893
		protected override object CreateKnownType(int index)
		{
			return new TreeNodeBinding();
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x000CE69C File Offset: 0x000CC89C
		private void FindDefaultBinding()
		{
			this._defaultBinding = null;
			foreach (object obj in this)
			{
				TreeNodeBinding treeNodeBinding = (TreeNodeBinding)obj;
				if (treeNodeBinding.Depth == -1 && treeNodeBinding.DataMember.Length == 0)
				{
					this._defaultBinding = treeNodeBinding;
					break;
				}
			}
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x000CE710 File Offset: 0x000CC910
		internal TreeNodeBinding GetBinding(string dataMember, int depth)
		{
			TreeNodeBinding treeNodeBinding = null;
			int num = 0;
			if (dataMember != null && dataMember.Length == 0)
			{
				dataMember = null;
			}
			foreach (object obj in this)
			{
				TreeNodeBinding treeNodeBinding2 = (TreeNodeBinding)obj;
				if (treeNodeBinding2.Depth == depth)
				{
					if (string.Equals(treeNodeBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase))
					{
						return treeNodeBinding2;
					}
					if (num < 1 && treeNodeBinding2.DataMember.Length == 0)
					{
						treeNodeBinding = treeNodeBinding2;
						num = 1;
					}
				}
				else if (string.Equals(treeNodeBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase) && num < 2 && treeNodeBinding2.Depth == -1)
				{
					treeNodeBinding = treeNodeBinding2;
					num = 2;
				}
			}
			if (treeNodeBinding == null && this._defaultBinding != null)
			{
				if (this._defaultBinding.Depth != -1 || this._defaultBinding.DataMember.Length != 0)
				{
					this.FindDefaultBinding();
				}
				treeNodeBinding = this._defaultBinding;
			}
			return treeNodeBinding;
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x000CE808 File Offset: 0x000CCA08
		protected override Type[] GetKnownTypes()
		{
			return TreeNodeBindingCollection.knownTypes;
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(TreeNodeBinding binding)
		{
			return ((IList)this).IndexOf(binding);
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, TreeNodeBinding binding)
		{
			((IList)this).Insert(index, binding);
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x000CE80F File Offset: 0x000CCA0F
		protected override void OnClear()
		{
			base.OnClear();
			this._defaultBinding = null;
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x000CE81E File Offset: 0x000CCA1E
		protected override void OnRemoveComplete(int index, object value)
		{
			if (value == this._defaultBinding)
			{
				this.FindDefaultBinding();
			}
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x000CE830 File Offset: 0x000CCA30
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			TreeNodeBinding treeNodeBinding = value as TreeNodeBinding;
			if (treeNodeBinding != null && treeNodeBinding.DataMember.Length == 0 && treeNodeBinding.Depth == -1)
			{
				this._defaultBinding = treeNodeBinding;
			}
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(TreeNodeBinding binding)
		{
			((IList)this).Remove(binding);
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x000CE86B File Offset: 0x000CCA6B
		protected override void SetDirtyObject(object o)
		{
			if (o is TreeNodeBinding)
			{
				((TreeNodeBinding)o).SetDirty();
			}
		}

		// Token: 0x04002460 RID: 9312
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(TreeNodeBinding)
		};

		// Token: 0x04002461 RID: 9313
		private TreeNodeBinding _defaultBinding;
	}
}
