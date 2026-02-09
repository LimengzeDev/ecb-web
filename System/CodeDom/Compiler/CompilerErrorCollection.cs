using System;
using System.Collections;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000674 RID: 1652
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerErrorCollection : CollectionBase
	{
		// Token: 0x06003CC3 RID: 15555 RVA: 0x000FA295 File Offset: 0x000F8495
		public CompilerErrorCollection()
		{
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x000FA29D File Offset: 0x000F849D
		public CompilerErrorCollection(CompilerErrorCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x000FA2AC File Offset: 0x000F84AC
		public CompilerErrorCollection(CompilerError[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E6E RID: 3694
		public CompilerError this[int index]
		{
			get
			{
				return (CompilerError)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x000FA2DD File Offset: 0x000F84DD
		public int Add(CompilerError value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x000FA2EC File Offset: 0x000F84EC
		public void AddRange(CompilerError[] value)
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

		// Token: 0x06003CCA RID: 15562 RVA: 0x000FA320 File Offset: 0x000F8520
		public void AddRange(CompilerErrorCollection value)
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

		// Token: 0x06003CCB RID: 15563 RVA: 0x000FA35C File Offset: 0x000F855C
		public bool Contains(CompilerError value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x000FA36A File Offset: 0x000F856A
		public void CopyTo(CompilerError[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06003CCD RID: 15565 RVA: 0x000FA37C File Offset: 0x000F857C
		public bool HasErrors
		{
			get
			{
				if (base.Count > 0)
				{
					foreach (object obj in this)
					{
						CompilerError compilerError = (CompilerError)obj;
						if (!compilerError.IsWarning)
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x000FA3E4 File Offset: 0x000F85E4
		public bool HasWarnings
		{
			get
			{
				if (base.Count > 0)
				{
					foreach (object obj in this)
					{
						CompilerError compilerError = (CompilerError)obj;
						if (compilerError.IsWarning)
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x000FA44C File Offset: 0x000F864C
		public int IndexOf(CompilerError value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x000FA45A File Offset: 0x000F865A
		public void Insert(int index, CompilerError value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x000FA469 File Offset: 0x000F8669
		public void Remove(CompilerError value)
		{
			base.List.Remove(value);
		}
	}
}
