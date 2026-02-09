using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000501 RID: 1281
	public sealed class TreeNodeStyleCollection : StateManagedCollection
	{
		// Token: 0x0600402C RID: 16428 RVA: 0x00095D5F File Offset: 0x00093F5F
		internal TreeNodeStyleCollection()
		{
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x000CF6C0 File Offset: 0x000CD8C0
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is TreeNodeStyle)
			{
				TreeNodeStyle treeNodeStyle = (TreeNodeStyle)value;
				treeNodeStyle.Font.Underline = treeNodeStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("TreeNodeStyleCollection_InvalidArgument"), "value");
		}

		// Token: 0x170012C0 RID: 4800
		public TreeNodeStyle this[int i]
		{
			get
			{
				return (TreeNodeStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(TreeNodeStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(TreeNodeStyle style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(TreeNodeStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(TreeNodeStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, TreeNodeStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x000CF71D File Offset: 0x000CD91D
		protected override object CreateKnownType(int index)
		{
			return new TreeNodeStyle();
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x000CF724 File Offset: 0x000CD924
		protected override Type[] GetKnownTypes()
		{
			return TreeNodeStyleCollection.knownTypes;
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(TreeNodeStyle style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x000CF72B File Offset: 0x000CD92B
		protected override void SetDirtyObject(object o)
		{
			if (o is TreeNodeStyle)
			{
				((TreeNodeStyle)o).SetDirty();
			}
		}

		// Token: 0x04002474 RID: 9332
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(TreeNodeStyle)
		};
	}
}
