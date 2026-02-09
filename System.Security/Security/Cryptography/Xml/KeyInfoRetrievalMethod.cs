using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000049 RID: 73
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoRetrievalMethod : KeyInfoClause
	{
		// Token: 0x06000245 RID: 581 RVA: 0x0000A2F7 File Offset: 0x000084F7
		public KeyInfoRetrievalMethod()
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000A2FF File Offset: 0x000084FF
		public KeyInfoRetrievalMethod(string strUri)
		{
			this.m_uri = strUri;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000A30E File Offset: 0x0000850E
		public KeyInfoRetrievalMethod(string strUri, string typeName)
		{
			this.m_uri = strUri;
			this.m_type = typeName;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000A324 File Offset: 0x00008524
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000A32C File Offset: 0x0000852C
		public string Uri
		{
			get
			{
				return this.m_uri;
			}
			set
			{
				this.m_uri = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000A335 File Offset: 0x00008535
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000A33D File Offset: 0x0000853D
		[ComVisible(false)]
		public string Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000A348 File Offset: 0x00008548
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000A36C File Offset: 0x0000856C
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			XmlElement xmlElement = xmlDocument.CreateElement("RetrievalMethod", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.m_uri))
			{
				xmlElement.SetAttribute("URI", this.m_uri);
			}
			if (!string.IsNullOrEmpty(this.m_type))
			{
				xmlElement.SetAttribute("Type", this.m_type);
			}
			return xmlElement;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000A3C8 File Offset: 0x000085C8
		public override void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_uri = Utils.GetAttribute(value, "URI", "http://www.w3.org/2000/09/xmldsig#");
			this.m_type = Utils.GetAttribute(value, "Type", "http://www.w3.org/2000/09/xmldsig#");
		}

		// Token: 0x040003EB RID: 1003
		private string m_uri;

		// Token: 0x040003EC RID: 1004
		private string m_type;
	}
}
