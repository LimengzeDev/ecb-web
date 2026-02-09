using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000655 RID: 1621
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeStatementCollection : CollectionBase
	{
		// Token: 0x06003ABF RID: 15039 RVA: 0x000F3B79 File Offset: 0x000F1D79
		public CodeStatementCollection()
		{
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x000F3B81 File Offset: 0x000F1D81
		public CodeStatementCollection(CodeStatementCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x000F3B90 File Offset: 0x000F1D90
		public CodeStatementCollection(CodeStatement[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E20 RID: 3616
		public CodeStatement this[int index]
		{
			get
			{
				return (CodeStatement)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x000F3BC1 File Offset: 0x000F1DC1
		public int Add(CodeStatement value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000F3BCF File Offset: 0x000F1DCF
		public int Add(CodeExpression value)
		{
			return this.Add(new CodeExpressionStatement(value));
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000F3BE0 File Offset: 0x000F1DE0
		public void AddRange(CodeStatement[] value)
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

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000F3C14 File Offset: 0x000F1E14
		public void AddRange(CodeStatementCollection value)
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

		// Token: 0x06003AC8 RID: 15048 RVA: 0x000F3C50 File Offset: 0x000F1E50
		public bool Contains(CodeStatement value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000F3C5E File Offset: 0x000F1E5E
		public void CopyTo(CodeStatement[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000F3C6D File Offset: 0x000F1E6D
		public int IndexOf(CodeStatement value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000F3C7B File Offset: 0x000F1E7B
		public void Insert(int index, CodeStatement value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x000F3C8A File Offset: 0x000F1E8A
		public void Remove(CodeStatement value)
		{
			base.List.Remove(value);
		}
	}
}
