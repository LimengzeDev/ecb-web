using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000080 RID: 128
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class PublicKeyInfo
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x000044A9 File Offset: 0x000026A9
		private PublicKeyInfo()
		{
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000177BC File Offset: 0x000159BC
		[SecurityCritical]
		internal PublicKeyInfo(CAPI.CERT_PUBLIC_KEY_INFO keyInfo)
		{
			this.m_algorithm = new AlgorithmIdentifier(keyInfo);
			this.m_keyValue = new byte[keyInfo.PublicKey.cbData];
			if (this.m_keyValue.Length != 0)
			{
				Marshal.Copy(keyInfo.PublicKey.pbData, this.m_keyValue, 0, this.m_keyValue.Length);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00017819 File Offset: 0x00015A19
		public AlgorithmIdentifier Algorithm
		{
			get
			{
				return this.m_algorithm;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00017821 File Offset: 0x00015A21
		public byte[] KeyValue
		{
			get
			{
				return this.m_keyValue;
			}
		}

		// Token: 0x040004F9 RID: 1273
		private AlgorithmIdentifier m_algorithm;

		// Token: 0x040004FA RID: 1274
		private byte[] m_keyValue;
	}
}
