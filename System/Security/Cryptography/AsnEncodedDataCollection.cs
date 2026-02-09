using System;
using System.Collections;

namespace System.Security.Cryptography
{
	// Token: 0x0200044D RID: 1101
	public sealed class AsnEncodedDataCollection : ICollection, IEnumerable
	{
		// Token: 0x060028BE RID: 10430 RVA: 0x000BA73B File Offset: 0x000B893B
		public AsnEncodedDataCollection()
		{
			this.m_list = new ArrayList();
			this.m_oid = null;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000BA755 File Offset: 0x000B8955
		public AsnEncodedDataCollection(AsnEncodedData asnEncodedData) : this()
		{
			this.m_list.Add(asnEncodedData);
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000BA76C File Offset: 0x000B896C
		public int Add(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			if (this.m_oid != null)
			{
				string value = this.m_oid.Value;
				string value2 = asnEncodedData.Oid.Value;
				if (value != null && value2 != null)
				{
					if (string.Compare(value, value2, StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new CryptographicException(SR.GetString("Cryptography_Asn_MismatchedOidInCollection"));
					}
				}
				else if (value != null || value2 != null)
				{
					throw new CryptographicException(SR.GetString("Cryptography_Asn_MismatchedOidInCollection"));
				}
			}
			return this.m_list.Add(asnEncodedData);
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x000BA7E9 File Offset: 0x000B89E9
		public void Remove(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			this.m_list.Remove(asnEncodedData);
		}

		// Token: 0x170009FE RID: 2558
		public AsnEncodedData this[int index]
		{
			get
			{
				return (AsnEncodedData)this.m_list[index];
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x000BA818 File Offset: 0x000B8A18
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000BA825 File Offset: 0x000B8A25
		public AsnEncodedDataEnumerator GetEnumerator()
		{
			return new AsnEncodedDataEnumerator(this);
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x000BA82D File Offset: 0x000B8A2D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new AsnEncodedDataEnumerator(this);
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x000BA838 File Offset: 0x000B8A38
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

		// Token: 0x060028C7 RID: 10439 RVA: 0x000BA8D2 File Offset: 0x000B8AD2
		public void CopyTo(AsnEncodedData[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060028C8 RID: 10440 RVA: 0x000BA8DC File Offset: 0x000B8ADC
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x000BA8DF File Offset: 0x000B8ADF
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04002262 RID: 8802
		private ArrayList m_list;

		// Token: 0x04002263 RID: 8803
		private Oid m_oid;
	}
}
