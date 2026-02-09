using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000074 RID: 116
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9MessageDigest : Pkcs9AttributeObject
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x00016953 File Offset: 0x00014B53
		internal Pkcs9MessageDigest(byte[] encodedMessageDigest) : base(Oid.FromOidValue("1.2.840.113549.1.9.4", OidGroup.ExtensionOrAttribute), encodedMessageDigest)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00016967 File Offset: 0x00014B67
		public Pkcs9MessageDigest() : base(Oid.FromOidValue("1.2.840.113549.1.9.4", OidGroup.ExtensionOrAttribute))
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001697A File Offset: 0x00014B7A
		public byte[] MessageDigest
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_messageDigest;
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00016998 File Offset: 0x00014B98
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000169A8 File Offset: 0x00014BA8
		private void Decode()
		{
			this.m_messageDigest = PkcsUtils.DecodeOctetBytes(base.RawData);
			this.m_decoded = true;
		}

		// Token: 0x040004C5 RID: 1221
		private byte[] m_messageDigest;

		// Token: 0x040004C6 RID: 1222
		private bool m_decoded;
	}
}
