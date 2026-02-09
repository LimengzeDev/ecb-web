using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200004D RID: 77
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoNode : KeyInfoClause
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000A2F7 File Offset: 0x000084F7
		public KeyInfoNode()
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000ADB0 File Offset: 0x00008FB0
		public KeyInfoNode(XmlElement node)
		{
			this.m_node = node;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000ADBF File Offset: 0x00008FBF
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000ADC7 File Offset: 0x00008FC7
		public XmlElement Value
		{
			get
			{
				return this.m_node;
			}
			set
			{
				this.m_node = value;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000ADD0 File Offset: 0x00008FD0
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000ADF1 File Offset: 0x00008FF1
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			return xmlDocument.ImportNode(this.m_node, true) as XmlElement;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000ADC7 File Offset: 0x00008FC7
		public override void LoadXml(XmlElement value)
		{
			this.m_node = value;
		}

		// Token: 0x040003F5 RID: 1013
		private XmlElement m_node;
	}
}
