using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000649 RID: 1609
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeParameterDeclarationExpressionCollection : CollectionBase
	{
		// Token: 0x06003A83 RID: 14979 RVA: 0x000F37E2 File Offset: 0x000F19E2
		public CodeParameterDeclarationExpressionCollection()
		{
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x000F37EA File Offset: 0x000F19EA
		public CodeParameterDeclarationExpressionCollection(CodeParameterDeclarationExpressionCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x000F37F9 File Offset: 0x000F19F9
		public CodeParameterDeclarationExpressionCollection(CodeParameterDeclarationExpression[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E10 RID: 3600
		public CodeParameterDeclarationExpression this[int index]
		{
			get
			{
				return (CodeParameterDeclarationExpression)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x000F382A File Offset: 0x000F1A2A
		public int Add(CodeParameterDeclarationExpression value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x000F3838 File Offset: 0x000F1A38
		public void AddRange(CodeParameterDeclarationExpression[] value)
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

		// Token: 0x06003A8A RID: 14986 RVA: 0x000F386C File Offset: 0x000F1A6C
		public void AddRange(CodeParameterDeclarationExpressionCollection value)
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

		// Token: 0x06003A8B RID: 14987 RVA: 0x000F38A8 File Offset: 0x000F1AA8
		public bool Contains(CodeParameterDeclarationExpression value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x000F38B6 File Offset: 0x000F1AB6
		public void CopyTo(CodeParameterDeclarationExpression[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003A8D RID: 14989 RVA: 0x000F38C5 File Offset: 0x000F1AC5
		public int IndexOf(CodeParameterDeclarationExpression value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x000F38D3 File Offset: 0x000F1AD3
		public void Insert(int index, CodeParameterDeclarationExpression value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x000F38E2 File Offset: 0x000F1AE2
		public void Remove(CodeParameterDeclarationExpression value)
		{
			base.List.Remove(value);
		}
	}
}
