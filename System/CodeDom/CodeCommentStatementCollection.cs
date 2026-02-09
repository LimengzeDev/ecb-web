using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000626 RID: 1574
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCommentStatementCollection : CollectionBase
	{
		// Token: 0x06003976 RID: 14710 RVA: 0x000F2174 File Offset: 0x000F0374
		public CodeCommentStatementCollection()
		{
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000F217C File Offset: 0x000F037C
		public CodeCommentStatementCollection(CodeCommentStatementCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x000F218B File Offset: 0x000F038B
		public CodeCommentStatementCollection(CodeCommentStatement[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DBB RID: 3515
		public CodeCommentStatement this[int index]
		{
			get
			{
				return (CodeCommentStatement)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000F21BC File Offset: 0x000F03BC
		public int Add(CodeCommentStatement value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000F21CC File Offset: 0x000F03CC
		public void AddRange(CodeCommentStatement[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x000F2200 File Offset: 0x000F0400
		public void AddRange(CodeCommentStatementCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x000F223C File Offset: 0x000F043C
		public bool Contains(CodeCommentStatement value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000F224A File Offset: 0x000F044A
		public void CopyTo(CodeCommentStatement[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000F2259 File Offset: 0x000F0459
		public int IndexOf(CodeCommentStatement value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x000F2267 File Offset: 0x000F0467
		public void Insert(int index, CodeCommentStatement value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x000F2276 File Offset: 0x000F0476
		public void Remove(CodeCommentStatement value)
		{
			base.List.Remove(value);
		}
	}
}
