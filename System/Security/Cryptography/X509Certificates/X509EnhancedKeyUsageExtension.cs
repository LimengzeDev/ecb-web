using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000477 RID: 1143
	public sealed class X509EnhancedKeyUsageExtension : X509Extension
	{
		// Token: 0x06002A62 RID: 10850 RVA: 0x000C1155 File Offset: 0x000BF355
		public X509EnhancedKeyUsageExtension() : base("2.5.29.37")
		{
			this.m_enhancedKeyUsages = new OidCollection();
			this.m_decoded = true;
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000C1174 File Offset: 0x000BF374
		public X509EnhancedKeyUsageExtension(OidCollection enhancedKeyUsages, bool critical) : base("2.5.29.37", X509EnhancedKeyUsageExtension.EncodeExtension(enhancedKeyUsages), critical)
		{
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000C1188 File Offset: 0x000BF388
		public X509EnhancedKeyUsageExtension(AsnEncodedData encodedEnhancedKeyUsages, bool critical) : base("2.5.29.37", encodedEnhancedKeyUsages.RawData, critical)
		{
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x000C119C File Offset: 0x000BF39C
		public OidCollection EnhancedKeyUsages
		{
			get
			{
				if (!this.m_decoded)
				{
					this.DecodeExtension();
				}
				OidCollection oidCollection = new OidCollection();
				foreach (Oid oid in this.m_enhancedKeyUsages)
				{
					oidCollection.Add(oid);
				}
				return oidCollection;
			}
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000C11E3 File Offset: 0x000BF3E3
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000C11F4 File Offset: 0x000BF3F4
		private void DecodeExtension()
		{
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			if (!CAPI.DecodeObject(new IntPtr(36L), this.m_rawData, out safeLocalAllocHandle, out num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			CAPIBase.CERT_ENHKEY_USAGE cert_ENHKEY_USAGE = (CAPIBase.CERT_ENHKEY_USAGE)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CERT_ENHKEY_USAGE));
			this.m_enhancedKeyUsages = new OidCollection();
			int num2 = 0;
			while ((long)num2 < (long)((ulong)cert_ENHKEY_USAGE.cUsageIdentifier))
			{
				IntPtr ptr = Marshal.ReadIntPtr(new IntPtr((long)cert_ENHKEY_USAGE.rgpszUsageIdentifier + (long)(num2 * Marshal.SizeOf(typeof(IntPtr)))));
				string oid = Marshal.PtrToStringAnsi(ptr);
				Oid oid2 = new Oid(oid, OidGroup.ExtensionOrAttribute, false);
				this.m_enhancedKeyUsages.Add(oid2);
				num2++;
			}
			this.m_decoded = true;
			safeLocalAllocHandle.Dispose();
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000C12C4 File Offset: 0x000BF4C4
		private unsafe static byte[] EncodeExtension(OidCollection enhancedKeyUsages)
		{
			if (enhancedKeyUsages == null)
			{
				throw new ArgumentNullException("enhancedKeyUsages");
			}
			SafeLocalAllocHandle safeLocalAllocHandle = X509Utils.CopyOidsToUnmanagedMemory(enhancedKeyUsages);
			byte[] result = null;
			using (safeLocalAllocHandle)
			{
				CAPIBase.CERT_ENHKEY_USAGE cert_ENHKEY_USAGE = default(CAPIBase.CERT_ENHKEY_USAGE);
				cert_ENHKEY_USAGE.cUsageIdentifier = (uint)enhancedKeyUsages.Count;
				cert_ENHKEY_USAGE.rgpszUsageIdentifier = safeLocalAllocHandle.DangerousGetHandle();
				if (!CAPI.EncodeObject("2.5.29.37", new IntPtr((void*)(&cert_ENHKEY_USAGE)), out result))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			return result;
		}

		// Token: 0x0400261B RID: 9755
		private OidCollection m_enhancedKeyUsages;

		// Token: 0x0400261C RID: 9756
		private bool m_decoded;
	}
}
