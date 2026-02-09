using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200005D RID: 93
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class XmlDsigXsltTransform : Transform
	{
		// Token: 0x0600036E RID: 878 RVA: 0x000105FC File Offset: 0x0000E7FC
		public XmlDsigXsltTransform()
		{
			base.Algorithm = "http://www.w3.org/TR/1999/REC-xslt-19991116";
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00010668 File Offset: 0x0000E868
		public XmlDsigXsltTransform(bool includeComments)
		{
			this._includeComments = includeComments;
			base.Algorithm = "http://www.w3.org/TR/1999/REC-xslt-19991116";
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000106D9 File Offset: 0x0000E8D9
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000106E1 File Offset: 0x0000E8E1
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000106EC File Offset: 0x0000E8EC
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
			}
			XmlElement xmlElement = null;
			int num = 0;
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!(xmlNode is XmlWhitespace))
				{
					if (xmlNode is XmlElement)
					{
						if (num != 0)
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
						}
						xmlElement = (xmlNode as XmlElement);
						num++;
					}
					else
					{
						num++;
					}
				}
			}
			if (num != 1 || xmlElement == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
			}
			this._xslNodes = nodeList;
			this._xslFragment = xmlElement.OuterXml.Trim(null);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000107B8 File Offset: 0x0000E9B8
		protected override XmlNodeList GetInnerXml()
		{
			return this._xslNodes;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000107C0 File Offset: 0x0000E9C0
		public override void LoadInput(object obj)
		{
			if (this._inputStream != null)
			{
				this._inputStream.Close();
			}
			this._inputStream = new MemoryStream();
			if (obj is Stream)
			{
				this._inputStream = (Stream)obj;
				return;
			}
			if (!(obj is XmlNodeList))
			{
				if (obj is XmlDocument)
				{
					CanonicalXml canonicalXml = new CanonicalXml((XmlDocument)obj, null, this._includeComments);
					byte[] bytes = canonicalXml.GetBytes();
					if (bytes == null)
					{
						return;
					}
					this._inputStream.Write(bytes, 0, bytes.Length);
					this._inputStream.Flush();
					this._inputStream.Position = 0L;
				}
				return;
			}
			CanonicalXml canonicalXml2 = new CanonicalXml((XmlNodeList)obj, null, this._includeComments);
			byte[] bytes2 = canonicalXml2.GetBytes();
			if (bytes2 == null)
			{
				return;
			}
			this._inputStream.Write(bytes2, 0, bytes2.Length);
			this._inputStream.Flush();
			this._inputStream.Position = 0L;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000108A0 File Offset: 0x0000EAA0
		public override object GetOutput()
		{
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.MaxCharactersFromEntities = Utils.GetMaxCharactersFromEntities();
			xmlReaderSettings.MaxCharactersInDocument = Utils.GetMaxCharactersInDocument();
			object result;
			using (StringReader stringReader = new StringReader(this._xslFragment))
			{
				XmlReader stylesheet = XmlReader.Create(stringReader, xmlReaderSettings, null);
				xslCompiledTransform.Load(stylesheet, XsltSettings.Default, null);
				XmlReader reader = XmlReader.Create(this._inputStream, xmlReaderSettings, base.BaseURI);
				XPathDocument input = new XPathDocument(reader, XmlSpace.Preserve);
				MemoryStream memoryStream = new MemoryStream();
				XmlWriter results = new XmlTextWriter(memoryStream, null);
				xslCompiledTransform.Transform(input, null, results);
				memoryStream.Position = 0L;
				result = memoryStream;
			}
			return result;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00010960 File Offset: 0x0000EB60
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_TransformIncorrectInputType"), "type");
			}
			return (Stream)this.GetOutput();
		}

		// Token: 0x0400046A RID: 1130
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList)
		};

		// Token: 0x0400046B RID: 1131
		private Type[] _outputTypes = new Type[]
		{
			typeof(Stream)
		};

		// Token: 0x0400046C RID: 1132
		private XmlNodeList _xslNodes;

		// Token: 0x0400046D RID: 1133
		private string _xslFragment;

		// Token: 0x0400046E RID: 1134
		private Stream _inputStream;

		// Token: 0x0400046F RID: 1135
		private bool _includeComments;
	}
}
