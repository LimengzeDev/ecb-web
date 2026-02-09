using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000072 RID: 114
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9DocumentDescription : Pkcs9AttributeObject
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x000167EE File Offset: 0x000149EE
		public Pkcs9DocumentDescription() : base(new Oid("1.3.6.1.4.1.311.88.2.2"))
		{
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00016800 File Offset: 0x00014A00
		public Pkcs9DocumentDescription(string documentDescription) : base("1.3.6.1.4.1.311.88.2.2", Pkcs9DocumentDescription.Encode(documentDescription))
		{
			this.m_documentDescription = documentDescription;
			this.m_decoded = true;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00016821 File Offset: 0x00014A21
		public Pkcs9DocumentDescription(byte[] encodedDocumentDescription) : base("1.3.6.1.4.1.311.88.2.2", encodedDocumentDescription)
		{
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0001682F File Offset: 0x00014A2F
		public string DocumentDescription
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_documentDescription;
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001684D File Offset: 0x00014A4D
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001685D File Offset: 0x00014A5D
		private void Decode()
		{
			this.m_documentDescription = PkcsUtils.DecodeOctetString(base.RawData);
			this.m_decoded = true;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00016877 File Offset: 0x00014A77
		private static byte[] Encode(string documentDescription)
		{
			if (string.IsNullOrEmpty(documentDescription))
			{
				throw new ArgumentNullException("documentDescription");
			}
			return PkcsUtils.EncodeOctetString(documentDescription);
		}

		// Token: 0x040004C1 RID: 1217
		private string m_documentDescription;

		// Token: 0x040004C2 RID: 1218
		private bool m_decoded;
	}
}
