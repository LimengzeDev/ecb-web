using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace System.Security.Cryptography
{
	// Token: 0x0200045E RID: 1118
	public sealed class OidCollection : ICollection, IEnumerable
	{
		// Token: 0x06002983 RID: 10627 RVA: 0x000BC451 File Offset: 0x000BA651
		public OidCollection()
		{
			this.m_list = new ArrayList();
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000BC464 File Offset: 0x000BA664
		public int Add(Oid oid)
		{
			return this.m_list.Add(oid);
		}

		// Token: 0x17000A0C RID: 2572
		public Oid this[int index]
		{
			get
			{
				return this.m_list[index] as Oid;
			}
		}

		// Token: 0x17000A0D RID: 2573
		public Oid this[string oid]
		{
			get
			{
				string text = X509Utils.FindOidInfoWithFallback(2U, oid, OidGroup.All);
				if (text == null)
				{
					text = oid;
				}
				foreach (object obj in this.m_list)
				{
					Oid oid2 = (Oid)obj;
					if (oid2.Value == text)
					{
						return oid2;
					}
				}
				return null;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x000BC500 File Offset: 0x000BA700
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000BC50D File Offset: 0x000BA70D
		public OidEnumerator GetEnumerator()
		{
			return new OidEnumerator(this);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000BC515 File Offset: 0x000BA715
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new OidEnumerator(this);
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000BC520 File Offset: 0x000BA720
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_Index"));
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000BC5BA File Offset: 0x000BA7BA
		public void CopyTo(Oid[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x000BC5C4 File Offset: 0x000BA7C4
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600298D RID: 10637 RVA: 0x000BC5C7 File Offset: 0x000BA7C7
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0400257F RID: 9599
		private ArrayList m_list;
	}
}
