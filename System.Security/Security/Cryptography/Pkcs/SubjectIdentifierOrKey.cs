using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000081 RID: 129
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SubjectIdentifierOrKey
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x000044A9 File Offset: 0x000026A9
		private SubjectIdentifierOrKey()
		{
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017829 File Offset: 0x00015A29
		internal SubjectIdentifierOrKey(SubjectIdentifierOrKeyType type, object value)
		{
			this.Reset(type, value);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001783C File Offset: 0x00015A3C
		[SecurityCritical]
		internal SubjectIdentifierOrKey(CAPI.CERT_ID certId)
		{
			uint dwIdChoice = certId.dwIdChoice;
			if (dwIdChoice == 1U)
			{
				X509IssuerSerial x509IssuerSerial = PkcsUtils.DecodeIssuerSerial(certId.Value.IssuerSerialNumber);
				this.Reset(SubjectIdentifierOrKeyType.IssuerAndSerialNumber, x509IssuerSerial);
				return;
			}
			if (dwIdChoice != 2U)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type"), certId.dwIdChoice.ToString(CultureInfo.InvariantCulture));
			}
			byte[] array = new byte[certId.Value.KeyId.cbData];
			Marshal.Copy(certId.Value.KeyId.pbData, array, 0, array.Length);
			this.Reset(SubjectIdentifierOrKeyType.SubjectKeyIdentifier, X509Utils.EncodeHexString(array));
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000178DD File Offset: 0x00015ADD
		[SecurityCritical]
		internal SubjectIdentifierOrKey(CAPI.CERT_PUBLIC_KEY_INFO publicKeyInfo)
		{
			this.Reset(SubjectIdentifierOrKeyType.PublicKeyInfo, new PublicKeyInfo(publicKeyInfo));
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x000178F2 File Offset: 0x00015AF2
		public SubjectIdentifierOrKeyType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x000178FA File Offset: 0x00015AFA
		public object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017904 File Offset: 0x00015B04
		internal void Reset(SubjectIdentifierOrKeyType type, object value)
		{
			switch (type)
			{
			case SubjectIdentifierOrKeyType.Unknown:
				break;
			case SubjectIdentifierOrKeyType.IssuerAndSerialNumber:
				if (value.GetType() != typeof(X509IssuerSerial))
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type_Value_Mismatch"), value.GetType().ToString());
				}
				break;
			case SubjectIdentifierOrKeyType.SubjectKeyIdentifier:
				if (!PkcsUtils.CmsSupported())
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Not_Supported"));
				}
				if (value.GetType() != typeof(string))
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type_Value_Mismatch"), value.GetType().ToString());
				}
				break;
			case SubjectIdentifierOrKeyType.PublicKeyInfo:
				if (!PkcsUtils.CmsSupported())
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Not_Supported"));
				}
				if (value.GetType() != typeof(PublicKeyInfo))
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type_Value_Mismatch"), value.GetType().ToString());
				}
				break;
			default:
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Subject_Identifier_Type"), type.ToString());
			}
			this.m_type = type;
			this.m_value = value;
		}

		// Token: 0x040004FB RID: 1275
		private SubjectIdentifierOrKeyType m_type;

		// Token: 0x040004FC RID: 1276
		private object m_value;
	}
}
