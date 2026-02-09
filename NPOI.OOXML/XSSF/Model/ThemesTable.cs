using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.XSSF.UserModel;

namespace NPOI.XSSF.Model
{
	// Token: 0x02000021 RID: 33
	public class ThemesTable : POIXMLDocumentPart
	{
		// Token: 0x06000182 RID: 386 RVA: 0x000093C0 File Offset: 0x000075C0
		internal ThemesTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			try
			{
				this.theme = ThemeDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message, ex);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009414 File Offset: 0x00007614
		internal ThemesTable(ThemeDocument theme)
		{
			this.theme = theme;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00009424 File Offset: 0x00007624
		public XSSFColor GetThemeColor(int idx)
		{
			CT_ColorScheme clrScheme = this.theme.GetTheme().themeElements.clrScheme;
			NPOI.OpenXmlFormats.Dml.CT_Color ct_Color;
			switch (idx)
			{
			case 0:
				ct_Color = clrScheme.lt1;
				break;
			case 1:
				ct_Color = clrScheme.dk1;
				break;
			case 2:
				ct_Color = clrScheme.lt2;
				break;
			case 3:
				ct_Color = clrScheme.dk2;
				break;
			case 4:
				ct_Color = clrScheme.accent1;
				break;
			case 5:
				ct_Color = clrScheme.accent2;
				break;
			case 6:
				ct_Color = clrScheme.accent3;
				break;
			case 7:
				ct_Color = clrScheme.accent4;
				break;
			case 8:
				ct_Color = clrScheme.accent5;
				break;
			case 9:
				ct_Color = clrScheme.accent6;
				break;
			case 10:
				ct_Color = clrScheme.hlink;
				break;
			case 11:
				ct_Color = clrScheme.folHlink;
				break;
			default:
				return null;
			}
			byte[] rgb;
			if (ct_Color.IsSetSrgbClr())
			{
				rgb = ct_Color.srgbClr.val;
			}
			else
			{
				if (!ct_Color.IsSetSysClr())
				{
					return null;
				}
				rgb = ct_Color.sysClr.lastClr;
			}
			return new XSSFColor(rgb);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009528 File Offset: 0x00007728
		public void InheritFromThemeAsRequired(XSSFColor color)
		{
			if (color == null)
			{
				return;
			}
			if (!color.GetCTColor().themeSpecified)
			{
				return;
			}
			XSSFColor themeColor = this.GetThemeColor(color.Theme);
			color.GetCTColor().SetRgb(themeColor.GetCTColor().GetRgb());
		}

		// Token: 0x04000092 RID: 146
		private ThemeDocument theme;
	}
}
