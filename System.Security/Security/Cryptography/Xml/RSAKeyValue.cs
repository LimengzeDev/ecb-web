using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000048 RID: 72
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class RSAKeyValue : KeyInfoClause
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0000A1D4 File Offset: 0x000083D4
		public RSAKeyValue()
		{
			this.m_key = RSA.Create();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000A1E7 File Offset: 0x000083E7
		public RSAKeyValue(RSA key)
		{
			this.m_key = key;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000A1F6 File Offset: 0x000083F6
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000A1FE File Offset: 0x000083FE
		public RSA Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000A208 File Offset: 0x00008408
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000A22C File Offset: 0x0000842C
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			RSAParameters rsaparameters = this.m_key.ExportParameters(false);
			XmlElement xmlElement = xmlDocument.CreateElement("KeyValue", "http://www.w3.org/2000/09/xmldsig#");
			XmlElement xmlElement2 = xmlDocument.CreateElement("RSAKeyValue", "http://www.w3.org/2000/09/xmldsig#");
			XmlElement xmlElement3 = xmlDocument.CreateElement("Modulus", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement3.AppendChild(xmlDocument.CreateTextNode(Convert.ToBase64String(rsaparameters.Modulus)));
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = xmlDocument.CreateElement("Exponent", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement4.AppendChild(xmlDocument.CreateTextNode(Convert.ToBase64String(rsaparameters.Exponent)));
			xmlElement2.AppendChild(xmlElement4);
			xmlElement.AppendChild(xmlElement2);
			return xmlElement;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000A2D6 File Offset: 0x000084D6
		public override void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_key.FromXmlString(value.OuterXml);
		}

		// Token: 0x040003EA RID: 1002
		private RSA m_key;
	}
}
