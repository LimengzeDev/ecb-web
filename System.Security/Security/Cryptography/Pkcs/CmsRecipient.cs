using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006B RID: 107
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsRecipient
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x000044A9 File Offset: 0x000026A9
		private CmsRecipient()
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00016004 File Offset: 0x00014204
		public CmsRecipient(X509Certificate2 certificate) : this(SubjectIdentifierType.IssuerAndSerialNumber, certificate)
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001600E File Offset: 0x0001420E
		public CmsRecipient(SubjectIdentifierType recipientIdentifierType, X509Certificate2 certificate)
		{
			this.Reset(recipientIdentifierType, certificate);
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001601E File Offset: 0x0001421E
		public SubjectIdentifierType RecipientIdentifierType
		{
			get
			{
				return this.m_recipientIdentifierType;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00016026 File Offset: 0x00014226
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_certificate;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00016030 File Offset: 0x00014230
		private void Reset(SubjectIdentifierType recipientIdentifierType, X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			switch (recipientIdentifierType)
			{
			case SubjectIdentifierType.Unknown:
				recipientIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				break;
			case SubjectIdentifierType.IssuerAndSerialNumber:
				break;
			case SubjectIdentifierType.SubjectKeyIdentifier:
				if (!PkcsUtils.CmsSupported())
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Not_Supported"));
				}
				break;
			default:
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type"), recipientIdentifierType.ToString());
			}
			this.m_recipientIdentifierType = recipientIdentifierType;
			this.m_certificate = certificate;
		}

		// Token: 0x040004AF RID: 1199
		private SubjectIdentifierType m_recipientIdentifierType;

		// Token: 0x040004B0 RID: 1200
		private X509Certificate2 m_certificate;
	}
}
