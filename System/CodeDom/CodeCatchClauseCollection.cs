using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000622 RID: 1570
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCatchClauseCollection : CollectionBase
	{
		// Token: 0x06003954 RID: 14676 RVA: 0x000F1F51 File Offset: 0x000F0151
		public CodeCatchClauseCollection()
		{
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x000F1F59 File Offset: 0x000F0159
		public CodeCatchClauseCollection(CodeCatchClauseCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x000F1F68 File Offset: 0x000F0168
		public CodeCatchClauseCollection(CodeCatchClause[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DB4 RID: 3508
		public CodeCatchClause this[int index]
		{
			get
			{
				return (CodeCatchClause)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x000F1F99 File Offset: 0x000F0199
		public int Add(CodeCatchClause value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x000F1FA8 File Offset: 0x000F01A8
		public void AddRange(CodeCatchClause[] value)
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

		// Token: 0x0600395B RID: 14683 RVA: 0x000F1FDC File Offset: 0x000F01DC
		public void AddRange(CodeCatchClauseCollection value)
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

		// Token: 0x0600395C RID: 14684 RVA: 0x000F2018 File Offset: 0x000F0218
		public bool Contains(CodeCatchClause value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000F2026 File Offset: 0x000F0226
		public void CopyTo(CodeCatchClause[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x000F2035 File Offset: 0x000F0235
		public int IndexOf(CodeCatchClause value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x000F2043 File Offset: 0x000F0243
		public void Insert(int index, CodeCatchClause value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x000F2052 File Offset: 0x000F0252
		public void Remove(CodeCatchClause value)
		{
			base.List.Remove(value);
		}
	}
}
