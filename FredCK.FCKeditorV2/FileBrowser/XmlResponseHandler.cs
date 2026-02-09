using System;
using System.Text;
using System.Web;
using System.Xml;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x02000009 RID: 9
	internal class XmlResponseHandler
	{
		// Token: 0x06000050 RID: 80 RVA: 0x000039B6 File Offset: 0x000029B6
		internal XmlResponseHandler(Connector connector, HttpResponse response)
		{
			this._Connector = connector;
			this._Response = response;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000039CC File Offset: 0x000029CC
		private HttpResponse Response
		{
			get
			{
				return this._Response;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000039D4 File Offset: 0x000029D4
		private Connector Connector
		{
			get
			{
				return this._Connector;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000039DC File Offset: 0x000029DC
		private XmlDocument Xml
		{
			get
			{
				if (this._Xml == null)
				{
					this._Xml = new XmlDocument();
				}
				return this._Xml;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000039F8 File Offset: 0x000029F8
		public XmlNode CreateBaseXml(string command, string resourceType, string currentFolder)
		{
			this.Xml.AppendChild(this.Xml.CreateXmlDeclaration("1.0", "utf-8", null));
			XmlNode xmlNode = XmlUtil.AppendElement(this.Xml, "Connector");
			XmlUtil.SetAttribute(xmlNode, "command", command);
			XmlUtil.SetAttribute(xmlNode, "resourceType", resourceType);
			XmlNode node = XmlUtil.AppendElement(xmlNode, "CurrentFolder");
			XmlUtil.SetAttribute(node, "path", currentFolder);
			XmlUtil.SetAttribute(node, "url", this.Connector.GetUrlFromPath(resourceType, currentFolder));
			return xmlNode;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003A81 File Offset: 0x00002A81
		private void SetupResponse()
		{
			XmlResponseHandler.SetupResponse(this.Response);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003A8E File Offset: 0x00002A8E
		private static void SetupResponse(HttpResponse response)
		{
			response.ClearHeaders();
			response.Clear();
			response.CacheControl = "no-cache";
			response.ContentEncoding = Encoding.UTF8;
			response.ContentType = "text/xml";
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003ABD File Offset: 0x00002ABD
		public void SendResponse()
		{
			this.SetupResponse();
			this.Response.Write(this.Xml.OuterXml);
			this.Response.End();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003AE8 File Offset: 0x00002AE8
		internal static void SendError(HttpResponse response, int errorNumber, string errorText)
		{
			XmlResponseHandler.SetupResponse(response);
			response.Write("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
			response.Write("<Connector>");
			response.Write(string.Concat(new object[]
			{
				"<Error number=\"",
				errorNumber,
				"\" text=\"",
				HttpUtility.HtmlEncode(errorText),
				"\" />"
			}));
			response.Write("</Connector>");
			response.End();
		}

		// Token: 0x04000012 RID: 18
		private Connector _Connector;

		// Token: 0x04000013 RID: 19
		private HttpResponse _Response;

		// Token: 0x04000014 RID: 20
		private XmlDocument _Xml;
	}
}
