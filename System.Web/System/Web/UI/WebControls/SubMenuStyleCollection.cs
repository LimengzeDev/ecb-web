using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004DF RID: 1247
	public class SubMenuStyleCollection : StateManagedCollection
	{
		// Token: 0x06003E51 RID: 15953 RVA: 0x00095D5F File Offset: 0x00093F5F
		internal SubMenuStyleCollection()
		{
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x000C905C File Offset: 0x000C725C
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is SubMenuStyle)
			{
				SubMenuStyle subMenuStyle = (SubMenuStyle)value;
				subMenuStyle.Font.Underline = subMenuStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("SubMenuStyleCollection_InvalidArgument"), "value");
		}

		// Token: 0x1700122A RID: 4650
		public SubMenuStyle this[int i]
		{
			get
			{
				return (SubMenuStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(SubMenuStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(SubMenuStyle style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(SubMenuStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(SubMenuStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06003E59 RID: 15961 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, SubMenuStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06003E5A RID: 15962 RVA: 0x000C90B9 File Offset: 0x000C72B9
		protected override object CreateKnownType(int index)
		{
			return new SubMenuStyle();
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x000C90C0 File Offset: 0x000C72C0
		protected override Type[] GetKnownTypes()
		{
			return SubMenuStyleCollection.knownTypes;
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(SubMenuStyle style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x06003E5D RID: 15965 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003E5E RID: 15966 RVA: 0x000C90C7 File Offset: 0x000C72C7
		protected override void SetDirtyObject(object o)
		{
			if (o is SubMenuStyle)
			{
				((SubMenuStyle)o).SetDirty();
			}
		}

		// Token: 0x04002406 RID: 9222
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(SubMenuStyle)
		};
	}
}
