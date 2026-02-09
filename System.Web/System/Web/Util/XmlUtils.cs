using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace System.Web.Util
{
	// Token: 0x0200020A RID: 522
	internal static class XmlUtils
	{
		// Token: 0x06001990 RID: 6544 RVA: 0x0004FD50 File Offset: 0x0004DF50
		public static XmlDocument CreateXmlDocumentFromContent(string content)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (AppSettings.RestrictXmlControls)
			{
				using (StringReader stringReader = new StringReader(content))
				{
					xmlDocument.Load(XmlUtils.CreateXmlReader(stringReader));
					return xmlDocument;
				}
			}
			xmlDocument.LoadXml(content);
			return xmlDocument;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0004FDA4 File Offset: 0x0004DFA4
		public static XPathDocument CreateXPathDocumentFromContent(string content)
		{
			StringReader stringReader = new StringReader(content);
			if (AppSettings.RestrictXmlControls)
			{
				return new XPathDocument(XmlUtils.CreateXmlReader(stringReader));
			}
			return new XPathDocument(stringReader);
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x0004FDD4 File Offset: 0x0004DFD4
		public static XmlReaderSettings CreateXmlReaderSettings()
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			if (AppSettings.RestrictXmlControls)
			{
				xmlReaderSettings.MaxCharactersFromEntities = XmlUtils.MaxEntityExpansion;
				xmlReaderSettings.XmlResolver = null;
				xmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
			}
			return xmlReaderSettings;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0004FE08 File Offset: 0x0004E008
		public static XmlReader CreateXmlReader(string filepath)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader reader = new XmlUtils.NoEntitiesXmlTextReader(filepath);
				return XmlReader.Create(reader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(filepath);
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0004FE38 File Offset: 0x0004E038
		public static XmlReader CreateXmlReader(Stream datastream)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader reader = new XmlUtils.NoEntitiesXmlTextReader(datastream);
				return XmlReader.Create(reader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(datastream);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0004FE68 File Offset: 0x0004E068
		public static XmlReader CreateXmlReader(TextReader reader)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader reader2 = new XmlUtils.NoEntitiesXmlTextReader(reader);
				return XmlReader.Create(reader2, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(reader);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x0004FE98 File Offset: 0x0004E098
		public static XmlReader CreateXmlReader(Stream contentStream, string baseURI)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader reader = new XmlUtils.NoEntitiesXmlTextReader(baseURI, contentStream);
				return XmlReader.Create(reader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(baseURI, contentStream);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x0004FEC9 File Offset: 0x0004E0C9
		public static XmlReader CreateXmlReader(TextReader reader, string baseURI, XmlReaderSettings settings)
		{
			if (settings == null)
			{
				settings = XmlUtils.CreateXmlReaderSettings();
			}
			return XmlReader.Create(reader, settings, baseURI);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0004FEE0 File Offset: 0x0004E0E0
		public static XslCompiledTransform CreateXslCompiledTransform(XmlReader xmlReader)
		{
			XmlReader stylesheet = xmlReader;
			if (AppSettings.RestrictXmlControls)
			{
				XmlTextReader xmlTextReader = xmlReader as XmlTextReader;
				if (xmlTextReader != null)
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
				}
				else
				{
					XmlReaderSettings xmlReaderSettings = xmlReader.Settings;
					if (xmlReaderSettings == null)
					{
						xmlReaderSettings = XmlUtils.CreateXmlReaderSettings();
					}
					xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
					stylesheet = XmlReader.Create(xmlReader, xmlReaderSettings);
				}
			}
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(stylesheet, null, null);
			return xslCompiledTransform;
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0004FF38 File Offset: 0x0004E138
		public static XslTransform CreateXslTransform(XmlReader reader)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				XslTransform xslTransform = new XslTransform();
				xslTransform.Load(reader);
				return xslTransform;
			}
			return null;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0004FF5C File Offset: 0x0004E15C
		public static XslTransform CreateXslTransform(XmlReader reader, XmlResolver resolver)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				XslTransform xslTransform = new XslTransform();
				xslTransform.Load(reader, resolver, null);
				return xslTransform;
			}
			return null;
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0004FF82 File Offset: 0x0004E182
		public static XslTransform GetXslTransform(XslTransform xform)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				return xform;
			}
			return null;
		}

		// Token: 0x040017DC RID: 6108
		public static readonly long MaxEntityExpansion = 1048576L;

		// Token: 0x0200094B RID: 2379
		private sealed class NoEntitiesXmlTextReader : XmlTextReader
		{
			// Token: 0x0600698F RID: 27023 RVA: 0x001775FD File Offset: 0x001757FD
			public NoEntitiesXmlTextReader()
			{
				this.Restrict();
			}

			// Token: 0x06006990 RID: 27024 RVA: 0x0017760B File Offset: 0x0017580B
			public NoEntitiesXmlTextReader(string filepath) : base(filepath)
			{
				this.Restrict();
			}

			// Token: 0x06006991 RID: 27025 RVA: 0x0017761A File Offset: 0x0017581A
			public NoEntitiesXmlTextReader(TextReader reader) : base(reader)
			{
				this.Restrict();
			}

			// Token: 0x06006992 RID: 27026 RVA: 0x00177629 File Offset: 0x00175829
			public NoEntitiesXmlTextReader(Stream datastream) : base(datastream)
			{
				this.Restrict();
			}

			// Token: 0x06006993 RID: 27027 RVA: 0x00177638 File Offset: 0x00175838
			public NoEntitiesXmlTextReader(string baseURI, Stream contentStream) : base(baseURI, contentStream)
			{
				this.Restrict();
			}

			// Token: 0x06006994 RID: 27028 RVA: 0x00003A85 File Offset: 0x00001C85
			public override void ResolveEntity()
			{
			}

			// Token: 0x06006995 RID: 27029 RVA: 0x00177648 File Offset: 0x00175848
			private void Restrict()
			{
				base.EntityHandling = EntityHandling.ExpandCharEntities;
				base.XmlResolver = null;
			}
		}
	}
}
