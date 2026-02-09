using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000475 RID: 1141
	public sealed class X509KeyUsageExtension : X509Extension
	{
		// Token: 0x06002A52 RID: 10834 RVA: 0x000C0DA4 File Offset: 0x000BEFA4
		public X509KeyUsageExtension() : base("2.5.29.15")
		{
			this.m_decoded = true;
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000C0DB8 File Offset: 0x000BEFB8
		public X509KeyUsageExtension(X509KeyUsageFlags keyUsages, bool critical) : base("2.5.29.15", X509KeyUsageExtension.EncodeExtension(keyUsages), critical)
		{
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x000C0DCC File Offset: 0x000BEFCC
		public X509KeyUsageExtension(AsnEncodedData encodedKeyUsage, bool critical) : base("2.5.29.15", encodedKeyUsage.RawData, critical)
		{
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x000C0DE0 File Offset: 0x000BEFE0
		public X509KeyUsageFlags KeyUsages
		{
			get
			{
				if (!this.m_decoded)
				{
					this.DecodeExtension();
				}
				return (X509KeyUsageFlags)this.m_keyUsages;
			}
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000C0DF6 File Offset: 0x000BEFF6
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x000C0E08 File Offset: 0x000BF008
		private void DecodeExtension()
		{
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			if (!CAPI.DecodeObject(new IntPtr(14L), this.m_rawData, out safeLocalAllocHandle, out num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			CAPIBase.CRYPTOAPI_BLOB cryptoapi_BLOB = (CAPIBase.CRYPTOAPI_BLOB)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CRYPTOAPI_BLOB));
			if (cryptoapi_BLOB.cbData > 4U)
			{
				cryptoapi_BLOB.cbData = 4U;
			}
			byte[] array = new byte[4];
			if (cryptoapi_BLOB.pbData != IntPtr.Zero)
			{
				Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, (int)cryptoapi_BLOB.cbData);
			}
			this.m_keyUsages = BitConverter.ToUInt32(array, 0);
			this.m_decoded = true;
			safeLocalAllocHandle.Dispose();
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000C0EB4 File Offset: 0x000BF0B4
		private unsafe static byte[] EncodeExtension(X509KeyUsageFlags keyUsages)
		{
			CAPIBase.CRYPT_BIT_BLOB crypt_BIT_BLOB = default(CAPIBase.CRYPT_BIT_BLOB);
			crypt_BIT_BLOB.cbData = 2U;
			crypt_BIT_BLOB.pbData = new IntPtr((void*)(&keyUsages));
			crypt_BIT_BLOB.cUnusedBits = 0U;
			byte[] result = null;
			if (!CAPI.EncodeObject("2.5.29.15", new IntPtr((void*)(&crypt_BIT_BLOB)), out result))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return result;
		}

		// Token: 0x04002615 RID: 9749
		private uint m_keyUsages;

		// Token: 0x04002616 RID: 9750
		private bool m_decoded;
	}
}
