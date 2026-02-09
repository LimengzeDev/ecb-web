using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000481 RID: 1153
	[Serializable]
	public class X509CertificateCollection : CollectionBase
	{
		// Token: 0x06002ABB RID: 10939 RVA: 0x000C2AE3 File Offset: 0x000C0CE3
		public X509CertificateCollection()
		{
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000C2AEB File Offset: 0x000C0CEB
		public X509CertificateCollection(X509CertificateCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000C2AFA File Offset: 0x000C0CFA
		public X509CertificateCollection(X509Certificate[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000A57 RID: 2647
		public X509Certificate this[int index]
		{
			get
			{
				return (X509Certificate)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000C2B2B File Offset: 0x000C0D2B
		public int Add(X509Certificate value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000C2B3C File Offset: 0x000C0D3C
		public void AddRange(X509Certificate[] value)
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

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000C2B70 File Offset: 0x000C0D70
		public void AddRange(X509CertificateCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000C2BAC File Offset: 0x000C0DAC
		public bool Contains(X509Certificate value)
		{
			foreach (object obj in base.List)
			{
				X509Certificate x509Certificate = (X509Certificate)obj;
				if (x509Certificate.Equals(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000C2C10 File Offset: 0x000C0E10
		public void CopyTo(X509Certificate[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000C2C1F File Offset: 0x000C0E1F
		public int IndexOf(X509Certificate value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000C2C2D File Offset: 0x000C0E2D
		public void Insert(int index, X509Certificate value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000C2C3C File Offset: 0x000C0E3C
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return new X509CertificateCollection.X509CertificateEnumerator(this);
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000C2C44 File Offset: 0x000C0E44
		public void Remove(X509Certificate value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000C2C54 File Offset: 0x000C0E54
		public override int GetHashCode()
		{
			int num = 0;
			foreach (X509Certificate x509Certificate in this)
			{
				num += x509Certificate.GetHashCode();
			}
			return num;
		}

		// Token: 0x02000877 RID: 2167
		public class X509CertificateEnumerator : IEnumerator
		{
			// Token: 0x06004547 RID: 17735 RVA: 0x00120A6D File Offset: 0x0011EC6D
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
				this.temp = mappings;
				this.baseEnumerator = this.temp.GetEnumerator();
			}

			// Token: 0x17000FAB RID: 4011
			// (get) Token: 0x06004548 RID: 17736 RVA: 0x00120A8D File Offset: 0x0011EC8D
			public X509Certificate Current
			{
				get
				{
					return (X509Certificate)this.baseEnumerator.Current;
				}
			}

			// Token: 0x17000FAC RID: 4012
			// (get) Token: 0x06004549 RID: 17737 RVA: 0x00120A9F File Offset: 0x0011EC9F
			object IEnumerator.Current
			{
				get
				{
					return this.baseEnumerator.Current;
				}
			}

			// Token: 0x0600454A RID: 17738 RVA: 0x00120AAC File Offset: 0x0011ECAC
			public bool MoveNext()
			{
				return this.baseEnumerator.MoveNext();
			}

			// Token: 0x0600454B RID: 17739 RVA: 0x00120AB9 File Offset: 0x0011ECB9
			bool IEnumerator.MoveNext()
			{
				return this.baseEnumerator.MoveNext();
			}

			// Token: 0x0600454C RID: 17740 RVA: 0x00120AC6 File Offset: 0x0011ECC6
			public void Reset()
			{
				this.baseEnumerator.Reset();
			}

			// Token: 0x0600454D RID: 17741 RVA: 0x00120AD3 File Offset: 0x0011ECD3
			void IEnumerator.Reset()
			{
				this.baseEnumerator.Reset();
			}

			// Token: 0x04003709 RID: 14089
			private IEnumerator baseEnumerator;

			// Token: 0x0400370A RID: 14090
			private IEnumerable temp;
		}
	}
}
