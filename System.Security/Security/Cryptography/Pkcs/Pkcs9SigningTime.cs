using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000070 RID: 112
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9SigningTime : Pkcs9AttributeObject
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x00016618 File Offset: 0x00014818
		public Pkcs9SigningTime() : this(DateTime.Now)
		{
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00016625 File Offset: 0x00014825
		public Pkcs9SigningTime(DateTime signingTime) : base("1.2.840.113549.1.9.5", Pkcs9SigningTime.Encode(signingTime))
		{
			this.m_signingTime = signingTime;
			this.m_decoded = true;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00016646 File Offset: 0x00014846
		public Pkcs9SigningTime(byte[] encodedSigningTime) : base("1.2.840.113549.1.9.5", encodedSigningTime)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00016654 File Offset: 0x00014854
		public DateTime SigningTime
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_signingTime;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00016672 File Offset: 0x00014872
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00016684 File Offset: 0x00014884
		[SecuritySafeCritical]
		private void Decode()
		{
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			if (!CAPI.DecodeObject(new IntPtr(17L), base.RawData, out safeLocalAllocHandle, out num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			long fileTime = Marshal.ReadInt64(safeLocalAllocHandle.DangerousGetHandle());
			safeLocalAllocHandle.Dispose();
			this.m_signingTime = DateTime.FromFileTimeUtc(fileTime);
			this.m_decoded = true;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000166E0 File Offset: 0x000148E0
		[SecuritySafeCritical]
		private static byte[] Encode(DateTime signingTime)
		{
			long val = signingTime.ToFileTimeUtc();
			SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(long))));
			Marshal.WriteInt64(safeLocalAllocHandle.DangerousGetHandle(), val);
			byte[] result = new byte[0];
			if (!CAPI.EncodeObject("1.2.840.113549.1.9.5", safeLocalAllocHandle.DangerousGetHandle(), out result))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			safeLocalAllocHandle.Dispose();
			return result;
		}

		// Token: 0x040004BD RID: 1213
		private DateTime m_signingTime;

		// Token: 0x040004BE RID: 1214
		private bool m_decoded;
	}
}
