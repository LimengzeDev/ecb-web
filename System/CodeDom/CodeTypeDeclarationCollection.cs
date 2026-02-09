using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200065B RID: 1627
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeDeclarationCollection : CollectionBase
	{
		// Token: 0x06003AEE RID: 15086 RVA: 0x000F40B1 File Offset: 0x000F22B1
		public CodeTypeDeclarationCollection()
		{
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x000F40B9 File Offset: 0x000F22B9
		public CodeTypeDeclarationCollection(CodeTypeDeclarationCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x000F40C8 File Offset: 0x000F22C8
		public CodeTypeDeclarationCollection(CodeTypeDeclaration[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E2E RID: 3630
		public CodeTypeDeclaration this[int index]
		{
			get
			{
				return (CodeTypeDeclaration)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x000F40F9 File Offset: 0x000F22F9
		public int Add(CodeTypeDeclaration value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x000F4108 File Offset: 0x000F2308
		public void AddRange(CodeTypeDeclaration[] value)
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

		// Token: 0x06003AF5 RID: 15093 RVA: 0x000F413C File Offset: 0x000F233C
		public void AddRange(CodeTypeDeclarationCollection value)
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

		// Token: 0x06003AF6 RID: 15094 RVA: 0x000F4178 File Offset: 0x000F2378
		public bool Contains(CodeTypeDeclaration value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x000F4186 File Offset: 0x000F2386
		public void CopyTo(CodeTypeDeclaration[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x000F4195 File Offset: 0x000F2395
		public int IndexOf(CodeTypeDeclaration value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x000F41A3 File Offset: 0x000F23A3
		public void Insert(int index, CodeTypeDeclaration value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x000F41B2 File Offset: 0x000F23B2
		public void Remove(CodeTypeDeclaration value)
		{
			base.List.Remove(value);
		}
	}
}
