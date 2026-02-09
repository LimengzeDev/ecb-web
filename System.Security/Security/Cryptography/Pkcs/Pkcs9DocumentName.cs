using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000071 RID: 113
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class Pkcs9DocumentName : Pkcs9AttributeObject
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x0001674A File Offset: 0x0001494A
		public Pkcs9DocumentName() : base(new Oid("1.3.6.1.4.1.311.88.2.1"))
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001675C File Offset: 0x0001495C
		public Pkcs9DocumentName(string documentName) : base("1.3.6.1.4.1.311.88.2.1", Pkcs9DocumentName.Encode(documentName))
		{
			this.m_documentName = documentName;
			this.m_decoded = true;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001677D File Offset: 0x0001497D
		public Pkcs9DocumentName(byte[] encodedDocumentName) : base("1.3.6.1.4.1.311.88.2.1", encodedDocumentName)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0001678B File Offset: 0x0001498B
		public string DocumentName
		{
			get
			{
				if (!this.m_decoded && base.RawData != null)
				{
					this.Decode();
				}
				return this.m_documentName;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000167A9 File Offset: 0x000149A9
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000167B9 File Offset: 0x000149B9
		private void Decode()
		{
			this.m_documentName = PkcsUtils.DecodeOctetString(base.RawData);
			this.m_decoded = true;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000167D3 File Offset: 0x000149D3
		private static byte[] Encode(string documentName)
		{
			if (string.IsNullOrEmpty(documentName))
			{
				throw new ArgumentNullException("documentName");
			}
			return PkcsUtils.EncodeOctetString(documentName);
		}

		// Token: 0x040004BF RID: 1215
		private string m_documentName;

		// Token: 0x040004C0 RID: 1216
		private bool m_decoded;
	}
}
