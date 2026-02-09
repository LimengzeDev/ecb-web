using System;
using System.Collections.Generic;
using System.Text;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.OpenXmlFormats;

namespace NPOI
{
	// Token: 0x0200000B RID: 11
	public class POIXMLPropertiesTextExtractor : POIXMLTextExtractor
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00003540 File Offset: 0x00001740
		public POIXMLPropertiesTextExtractor(POIXMLDocument doc) : base(doc)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003549 File Offset: 0x00001749
		public POIXMLPropertiesTextExtractor(POIXMLTextExtractor otherExtractor) : base(otherExtractor.Document)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003557 File Offset: 0x00001757
		private void AppendIfPresent(StringBuilder text, string thing, bool value)
		{
			this.AppendIfPresent(text, thing, value.ToString());
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003568 File Offset: 0x00001768
		private void AppendIfPresent(StringBuilder text, string thing, int value)
		{
			this.AppendIfPresent(text, thing, value.ToString());
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003579 File Offset: 0x00001779
		private void AppendIfPresent(StringBuilder text, string thing, DateTime? value)
		{
			if (value == null)
			{
				return;
			}
			this.AppendIfPresent(text, thing, value.ToString());
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000359A File Offset: 0x0000179A
		private void AppendIfPresent(StringBuilder text, string thing, string value)
		{
			if (value == null)
			{
				return;
			}
			text.Append(thing);
			text.Append(" = ");
			text.Append(value);
			text.Append("\n");
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000035C8 File Offset: 0x000017C8
		public string GetCorePropertiesText()
		{
			if (base.Document == null)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			PackagePropertiesPart underlyingProperties = base.Document.GetProperties().CoreProperties.GetUnderlyingProperties();
			this.AppendIfPresent(stringBuilder, "Category", underlyingProperties.GetCategoryProperty());
			this.AppendIfPresent(stringBuilder, "Category", underlyingProperties.GetCategoryProperty());
			this.AppendIfPresent(stringBuilder, "ContentStatus", underlyingProperties.GetContentStatusProperty());
			this.AppendIfPresent(stringBuilder, "ContentType", underlyingProperties.GetContentTypeProperty());
			this.AppendIfPresent(stringBuilder, "Created", new DateTime?(underlyingProperties.GetCreatedProperty().Value));
			this.AppendIfPresent(stringBuilder, "CreatedString", underlyingProperties.GetCreatedPropertyString());
			this.AppendIfPresent(stringBuilder, "Creator", underlyingProperties.GetCreatorProperty());
			this.AppendIfPresent(stringBuilder, "Description", underlyingProperties.GetDescriptionProperty());
			this.AppendIfPresent(stringBuilder, "Identifier", underlyingProperties.GetIdentifierProperty());
			this.AppendIfPresent(stringBuilder, "Keywords", underlyingProperties.GetKeywordsProperty());
			this.AppendIfPresent(stringBuilder, "Language", underlyingProperties.GetLanguageProperty());
			this.AppendIfPresent(stringBuilder, "LastModifiedBy", underlyingProperties.GetLastModifiedByProperty());
			this.AppendIfPresent(stringBuilder, "LastPrinted", underlyingProperties.GetLastPrintedProperty());
			this.AppendIfPresent(stringBuilder, "LastPrintedString", underlyingProperties.GetLastPrintedPropertyString());
			this.AppendIfPresent(stringBuilder, "Modified", underlyingProperties.GetModifiedProperty());
			this.AppendIfPresent(stringBuilder, "ModifiedString", underlyingProperties.GetModifiedPropertyString());
			this.AppendIfPresent(stringBuilder, "Revision", underlyingProperties.GetRevisionProperty());
			this.AppendIfPresent(stringBuilder, "Subject", underlyingProperties.GetSubjectProperty());
			this.AppendIfPresent(stringBuilder, "Title", underlyingProperties.GetTitleProperty());
			this.AppendIfPresent(stringBuilder, "Version", underlyingProperties.GetVersionProperty());
			return stringBuilder.ToString();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000377C File Offset: 0x0000197C
		public string GetExtendedPropertiesText()
		{
			if (base.Document == null)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			CT_ExtendedProperties underlyingProperties = base.Document.GetProperties().ExtendedProperties.GetUnderlyingProperties();
			this.AppendIfPresent(stringBuilder, "Application", underlyingProperties.Application);
			this.AppendIfPresent(stringBuilder, "AppVersion", underlyingProperties.AppVersion);
			this.AppendIfPresent(stringBuilder, "Characters", underlyingProperties.Characters);
			this.AppendIfPresent(stringBuilder, "CharactersWithSpaces", underlyingProperties.CharactersWithSpaces);
			this.AppendIfPresent(stringBuilder, "Company", underlyingProperties.Company);
			this.AppendIfPresent(stringBuilder, "HyperlinkBase", underlyingProperties.HyperlinkBase);
			this.AppendIfPresent(stringBuilder, "HyperlinksChanged", underlyingProperties.HyperlinksChanged);
			this.AppendIfPresent(stringBuilder, "Lines", underlyingProperties.Lines);
			this.AppendIfPresent(stringBuilder, "LinksUpToDate", underlyingProperties.LinksUpToDate);
			this.AppendIfPresent(stringBuilder, "Manager", underlyingProperties.Manager);
			this.AppendIfPresent(stringBuilder, "Pages", underlyingProperties.Pages);
			this.AppendIfPresent(stringBuilder, "Paragraphs", underlyingProperties.Paragraphs);
			this.AppendIfPresent(stringBuilder, "PresentationFormat", underlyingProperties.PresentationFormat);
			this.AppendIfPresent(stringBuilder, "Template", underlyingProperties.Template);
			this.AppendIfPresent(stringBuilder, "TotalTime", underlyingProperties.TotalTime);
			return stringBuilder.ToString();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000038C8 File Offset: 0x00001AC8
		public string GetCustomPropertiesText()
		{
			if (base.Document == null)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			CT_CustomProperties underlyingProperties = base.Document.GetProperties().CustomProperties.GetUnderlyingProperties();
			List<CT_Property> propertyList = underlyingProperties.GetPropertyList();
			foreach (CT_Property ct_Property in propertyList)
			{
				string str = "(not implemented!)";
				stringBuilder.Append(ct_Property.name + " = " + str + "\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000396C File Offset: 0x00001B6C
		public override string Text
		{
			get
			{
				return this.GetCorePropertiesText() + this.GetExtendedPropertiesText() + this.GetCustomPropertiesText();
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003985 File Offset: 0x00001B85
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				throw new InvalidOperationException("You already have the Metadata Text Extractor, not recursing!");
			}
		}
	}
}
