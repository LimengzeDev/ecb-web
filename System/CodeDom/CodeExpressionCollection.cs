using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000633 RID: 1587
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeExpressionCollection : CollectionBase
	{
		// Token: 0x060039C1 RID: 14785 RVA: 0x000F26D2 File Offset: 0x000F08D2
		public CodeExpressionCollection()
		{
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x000F26DA File Offset: 0x000F08DA
		public CodeExpressionCollection(CodeExpressionCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x000F26E9 File Offset: 0x000F08E9
		public CodeExpressionCollection(CodeExpression[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DD1 RID: 3537
		public CodeExpression this[int index]
		{
			get
			{
				return (CodeExpression)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x000F271A File Offset: 0x000F091A
		public int Add(CodeExpression value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x000F2728 File Offset: 0x000F0928
		public void AddRange(CodeExpression[] value)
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

		// Token: 0x060039C8 RID: 14792 RVA: 0x000F275C File Offset: 0x000F095C
		public void AddRange(CodeExpressionCollection value)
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

		// Token: 0x060039C9 RID: 14793 RVA: 0x000F2798 File Offset: 0x000F0998
		public bool Contains(CodeExpression value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x000F27A6 File Offset: 0x000F09A6
		public void CopyTo(CodeExpression[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x000F27B5 File Offset: 0x000F09B5
		public int IndexOf(CodeExpression value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x000F27C3 File Offset: 0x000F09C3
		public void Insert(int index, CodeExpression value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x000F27D2 File Offset: 0x000F09D2
		public void Remove(CodeExpression value)
		{
			base.List.Remove(value);
		}
	}
}
