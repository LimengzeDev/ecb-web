using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004DD RID: 1245
	public class StyleCollection : StateManagedCollection
	{
		// Token: 0x06003E2D RID: 15917 RVA: 0x00095D5F File Offset: 0x00093F5F
		internal StyleCollection()
		{
		}

		// Token: 0x17001227 RID: 4647
		public Style this[int i]
		{
			get
			{
				return (Style)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(Style style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(Style style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(Style[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(Style style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, Style style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x000C8B04 File Offset: 0x000C6D04
		protected override object CreateKnownType(int index)
		{
			return new Style();
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x000C8B0B File Offset: 0x000C6D0B
		protected override Type[] GetKnownTypes()
		{
			return StyleCollection.knownTypes;
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(Style style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x000C8B12 File Offset: 0x000C6D12
		protected override void SetDirtyObject(object o)
		{
			if (o is Style)
			{
				((Style)o).SetDirty();
			}
		}

		// Token: 0x04002403 RID: 9219
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(Style)
		};
	}
}
