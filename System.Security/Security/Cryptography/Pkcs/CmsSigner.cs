using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006E RID: 110
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsSigner
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x00016340 File Offset: 0x00014540
		public CmsSigner() : this(SubjectIdentifierType.IssuerAndSerialNumber, null)
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001634A File Offset: 0x0001454A
		public CmsSigner(SubjectIdentifierType signerIdentifierType) : this(signerIdentifierType, null)
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00016354 File Offset: 0x00014554
		public CmsSigner(X509Certificate2 certificate) : this(SubjectIdentifierType.IssuerAndSerialNumber, certificate)
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001635E File Offset: 0x0001455E
		[SecuritySafeCritical]
		public CmsSigner(CspParameters parameters) : this(SubjectIdentifierType.SubjectKeyIdentifier, PkcsUtils.CreateDummyCertificate(parameters))
		{
			this.m_dummyCert = true;
			this.IncludeOption = X509IncludeOption.None;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001637C File Offset: 0x0001457C
		public CmsSigner(SubjectIdentifierType signerIdentifierType, X509Certificate2 certificate)
		{
			switch (signerIdentifierType)
			{
			case SubjectIdentifierType.Unknown:
				this.SignerIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.IssuerAndSerialNumber:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.SubjectKeyIdentifier:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			case SubjectIdentifierType.NoSignature:
				this.SignerIdentifierType = signerIdentifierType;
				this.IncludeOption = X509IncludeOption.None;
				break;
			default:
				this.SignerIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
				this.IncludeOption = X509IncludeOption.ExcludeRoot;
				break;
			}
			this.Certificate = certificate;
			string oidValue = LocalAppContextSwitches.CmsUseInsecureHashAlgorithms ? "1.3.14.3.2.26" : "2.16.840.1.101.3.4.2.1";
			this.DigestAlgorithm = Oid.FromOidValue(oidValue, OidGroup.HashAlgorithm);
			this.m_signedAttributes = new CryptographicAttributeObjectCollection();
			this.m_unsignedAttributes = new CryptographicAttributeObjectCollection();
			this.m_certificates = new X509Certificate2Collection();
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001643E File Offset: 0x0001463E
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00016448 File Offset: 0x00014648
		public SubjectIdentifierType SignerIdentifierType
		{
			get
			{
				return this.m_signerIdentifierType;
			}
			set
			{
				if (value != SubjectIdentifierType.IssuerAndSerialNumber && value != SubjectIdentifierType.SubjectKeyIdentifier && value != SubjectIdentifierType.NoSignature)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				if (this.m_dummyCert && value != SubjectIdentifierType.SubjectKeyIdentifier)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				this.m_signerIdentifierType = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x000164C4 File Offset: 0x000146C4
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x000164CC File Offset: 0x000146CC
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_certificate;
			}
			set
			{
				this.m_certificate = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000164D5 File Offset: 0x000146D5
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x000164DD File Offset: 0x000146DD
		public Oid DigestAlgorithm
		{
			get
			{
				return this.m_digestAlgorithm;
			}
			set
			{
				this.m_digestAlgorithm = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000164E6 File Offset: 0x000146E6
		public CryptographicAttributeObjectCollection SignedAttributes
		{
			get
			{
				return this.m_signedAttributes;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000164EE File Offset: 0x000146EE
		public CryptographicAttributeObjectCollection UnsignedAttributes
		{
			get
			{
				return this.m_unsignedAttributes;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000164F6 File Offset: 0x000146F6
		public X509Certificate2Collection Certificates
		{
			get
			{
				return this.m_certificates;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000164FE File Offset: 0x000146FE
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00016506 File Offset: 0x00014706
		public X509IncludeOption IncludeOption
		{
			get
			{
				return this.m_includeOption;
			}
			set
			{
				if (value < X509IncludeOption.None || value > X509IncludeOption.WholeChain)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				this.m_includeOption = value;
			}
		}

		// Token: 0x040004B4 RID: 1204
		private SubjectIdentifierType m_signerIdentifierType;

		// Token: 0x040004B5 RID: 1205
		private X509Certificate2 m_certificate;

		// Token: 0x040004B6 RID: 1206
		private Oid m_digestAlgorithm;

		// Token: 0x040004B7 RID: 1207
		private CryptographicAttributeObjectCollection m_signedAttributes;

		// Token: 0x040004B8 RID: 1208
		private CryptographicAttributeObjectCollection m_unsignedAttributes;

		// Token: 0x040004B9 RID: 1209
		private X509Certificate2Collection m_certificates;

		// Token: 0x040004BA RID: 1210
		private X509IncludeOption m_includeOption;

		// Token: 0x040004BB RID: 1211
		private bool m_dummyCert;

		// Token: 0x040004BC RID: 1212
		private const string Sha256Oid = "2.16.840.1.101.3.4.2.1";
	}
}
