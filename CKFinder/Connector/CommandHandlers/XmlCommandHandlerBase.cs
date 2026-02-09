using System;
using System.Text;
using System.Web;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000011 RID: 17
	public abstract class XmlCommandHandlerBase : CommandHandlerBase
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00004318 File Offset: 0x00003318
		public XmlCommandHandlerBase()
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004324 File Offset: 0x00003324
		public override void SendResponse(HttpResponse response)
		{
			response.ClearHeaders();
			response.Clear();
			response.CacheControl = "no-cache";
			response.ContentEncoding = Encoding.UTF8;
			response.ContentType = "text/xml";
			this._Xml = new XmlDocument();
			this._Xml.AppendChild(this._Xml.CreateXmlDeclaration("1.0", "utf-8", null));
			this._ConnectorNode = XmlUtil.AppendElement(this._Xml, "Connector");
			XmlNode node = XmlUtil.AppendElement(this.ConnectorNode, "Error");
			try
			{
				base.CheckConnector();
				if (this.MustCheckRequest())
				{
					base.CheckRequest();
				}
				if (base.CurrentFolder.ResourceTypeName.Length > 0)
				{
					XmlUtil.SetAttribute(this._ConnectorNode, "resourceType", base.CurrentFolder.ResourceTypeName);
				}
				if (this.MustIncludeCurrentFolder())
				{
					XmlNode node2 = XmlUtil.AppendElement(this._ConnectorNode, "CurrentFolder");
					XmlUtil.SetAttribute(node2, "path", base.CurrentFolder.ClientPath);
					try
					{
						XmlUtil.SetAttribute(node2, "url", base.CurrentFolder.Url);
					}
					catch
					{
						XmlUtil.SetAttribute(node2, "url", "");
					}
					XmlUtil.SetAttribute(node2, "acl", base.CurrentFolder.AclMask.ToString());
				}
				this.BuildXml();
				XmlUtil.SetAttribute(node, "number", "0");
			}
			catch (ConnectorException ex)
			{
				XmlUtil.SetAttribute(node, "number", ex.Number.ToString());
			}
			catch
			{
				throw;
			}
			response.Write(this._Xml.OuterXml);
			response.End();
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004514 File Offset: 0x00003514
		protected XmlDocument Xml
		{
			get
			{
				return this._Xml;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000452C File Offset: 0x0000352C
		protected XmlNode ConnectorNode
		{
			get
			{
				return this._ConnectorNode;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004544 File Offset: 0x00003544
		protected virtual bool MustCheckRequest()
		{
			return true;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004558 File Offset: 0x00003558
		protected virtual bool MustIncludeCurrentFolder()
		{
			return true;
		}

		// Token: 0x06000078 RID: 120
		protected abstract void BuildXml();

		// Token: 0x04000061 RID: 97
		private XmlDocument _Xml;

		// Token: 0x04000062 RID: 98
		private XmlNode _ConnectorNode;
	}
}
