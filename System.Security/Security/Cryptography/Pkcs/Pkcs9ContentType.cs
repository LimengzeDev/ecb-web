using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000073 RID: 115
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9ContentType : Pkcs9AttributeObject
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00016892 File Offset: 0x00014A92
		internal Pkcs9ContentType(byte[] encodedContentType) : base(Oid.FromOidValue("1.2.840.113549.1.9.3", OidGroup.ExtensionOrAttribute), encodedContentType)
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000168A6 File Offset: 0x00014AA6
		public Pkcs9ContentType() : base(Oid.FromOidValue("1.2.840.113549.1.9.3", OidGroup.ExtensionOrAttribute))
		{
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000168B9 File Offset: 0x00014AB9
		public Oid ContentType
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_contentType;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000168D7 File Offset: 0x00014AD7
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000168E8 File Offset: 0x00014AE8
		private void Decode()
		{
			if (base.RawData.Length < 2 || (int)base.RawData[1] != base.RawData.Length - 2)
			{
				throw new CryptographicException(-2146885630);
			}
			if (base.RawData[0] != 6)
			{
				throw new CryptographicException(-2146881269);
			}
			this.m_contentType = new Oid(PkcsUtils.DecodeObjectIdentifier(base.RawData, 2));
			this.m_decoded = true;
		}

		// Token: 0x040004C3 RID: 1219
		private Oid m_contentType;

		// Token: 0x040004C4 RID: 1220
		private bool m_decoded;
	}
}
