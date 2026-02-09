using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200004A RID: 74
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoEncryptedKey : KeyInfoClause
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000A2F7 File Offset: 0x000084F7
		public KeyInfoEncryptedKey()
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000A411 File Offset: 0x00008611
		public KeyInfoEncryptedKey(EncryptedKey encryptedKey)
		{
			this.m_encryptedKey = encryptedKey;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000A420 File Offset: 0x00008620
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000A428 File Offset: 0x00008628
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this.m_encryptedKey;
			}
			set
			{
				this.m_encryptedKey = value;
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000A431 File Offset: 0x00008631
		public override XmlElement GetXml()
		{
			if (this.m_encryptedKey == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "KeyInfoEncryptedKey");
			}
			return this.m_encryptedKey.GetXml();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A45B File Offset: 0x0000865B
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			if (this.m_encryptedKey == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "KeyInfoEncryptedKey");
			}
			return this.m_encryptedKey.GetXml(xmlDocument);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000A486 File Offset: 0x00008686
		public override void LoadXml(XmlElement value)
		{
			this.m_encryptedKey = new EncryptedKey();
			this.m_encryptedKey.LoadXml(value);
		}

		// Token: 0x040003ED RID: 1005
		private EncryptedKey m_encryptedKey;
	}
}
