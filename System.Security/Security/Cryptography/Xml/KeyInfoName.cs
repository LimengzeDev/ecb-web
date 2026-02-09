using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000046 RID: 70
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoName : KeyInfoClause
	{
		// Token: 0x06000230 RID: 560 RVA: 0x00009EE5 File Offset: 0x000080E5
		public KeyInfoName() : this(null)
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00009EEE File Offset: 0x000080EE
		public KeyInfoName(string keyName)
		{
			this.Value = keyName;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009EFD File Offset: 0x000080FD
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00009F05 File Offset: 0x00008105
		public string Value
		{
			get
			{
				return this.m_keyName;
			}
			set
			{
				this.m_keyName = value;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009F10 File Offset: 0x00008110
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00009F34 File Offset: 0x00008134
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			XmlElement xmlElement = xmlDocument.CreateElement("KeyName", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement.AppendChild(xmlDocument.CreateTextNode(this.m_keyName));
			return xmlElement;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00009F68 File Offset: 0x00008168
		public override void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_keyName = value.InnerText.Trim();
		}

		// Token: 0x040003E8 RID: 1000
		private string m_keyName;
	}
}
