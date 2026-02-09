using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200047A RID: 1146
	public sealed class X509ExtensionCollection : ICollection, IEnumerable
	{
		// Token: 0x06002A76 RID: 10870 RVA: 0x000C17F4 File Offset: 0x000BF9F4
		public X509ExtensionCollection()
		{
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000C1808 File Offset: 0x000BFA08
		internal unsafe X509ExtensionCollection(SafeCertContextHandle safeCertContextHandle)
		{
			using (SafeCertContextHandle safeCertContextHandle2 = CAPI.CertDuplicateCertificateContext(safeCertContextHandle))
			{
				CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle2.DangerousGetHandle());
				CAPIBase.CERT_INFO cert_INFO = (CAPIBase.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPIBase.CERT_INFO));
				uint cExtension = cert_INFO.cExtension;
				IntPtr rgExtension = cert_INFO.rgExtension;
				for (uint num = 0U; num < cExtension; num += 1U)
				{
					X509Extension x509Extension = new X509Extension(new IntPtr((long)rgExtension + (long)((ulong)num * (ulong)((long)Marshal.SizeOf(typeof(CAPIBase.CERT_EXTENSION))))));
					X509Extension x509Extension2 = CryptoConfig.CreateFromName(x509Extension.Oid.Value) as X509Extension;
					if (x509Extension2 != null)
					{
						x509Extension2.CopyFrom(x509Extension);
						x509Extension = x509Extension2;
					}
					this.Add(x509Extension);
				}
			}
		}

		// Token: 0x17000A4C RID: 2636
		public X509Extension this[int index]
		{
			get
			{
				if (index < 0)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumNotStarted"));
				}
				if (index >= this.m_list.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_Index"));
				}
				return (X509Extension)this.m_list[index];
			}
		}

		// Token: 0x17000A4D RID: 2637
		public X509Extension this[string oid]
		{
			get
			{
				string text = X509Utils.FindOidInfoWithFallback(2U, oid, OidGroup.ExtensionOrAttribute);
				if (text == null)
				{
					text = oid;
				}
				foreach (object obj in this.m_list)
				{
					X509Extension x509Extension = (X509Extension)obj;
					if (string.Compare(x509Extension.Oid.Value, text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return x509Extension;
					}
				}
				return null;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x000C19C8 File Offset: 0x000BFBC8
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000C19D5 File Offset: 0x000BFBD5
		public int Add(X509Extension extension)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			return this.m_list.Add(extension);
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000C19F1 File Offset: 0x000BFBF1
		public X509ExtensionEnumerator GetEnumerator()
		{
			return new X509ExtensionEnumerator(this);
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000C19F9 File Offset: 0x000BFBF9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new X509ExtensionEnumerator(this);
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000C1A04 File Offset: 0x000BFC04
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

		// Token: 0x06002A7F RID: 10879 RVA: 0x000C1A9E File Offset: 0x000BFC9E
		public void CopyTo(X509Extension[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x000C1AA8 File Offset: 0x000BFCA8
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000C1AAB File Offset: 0x000BFCAB
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04002623 RID: 9763
		private ArrayList m_list = new ArrayList();
	}
}
