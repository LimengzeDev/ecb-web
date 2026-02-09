using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Vml.Office;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Util
{
	// Token: 0x0200067E RID: 1662
	public static class XmlHelper
	{
		// Token: 0x06004639 RID: 17977 RVA: 0x000AAB0C File Offset: 0x000A8D0C
		public static ST_TrueFalseBlank ReadTrueFalseBlank(string attrValue)
		{
			if (string.IsNullOrEmpty(attrValue))
			{
				return ST_TrueFalseBlank.NONE;
			}
			if (string.IsNullOrEmpty(attrValue))
			{
				return ST_TrueFalseBlank.NONE;
			}
			string a = attrValue.ToLower();
			if (a == "t" || a == "true")
			{
				return ST_TrueFalseBlank.@true;
			}
			return ST_TrueFalseBlank.@false;
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x000AAB54 File Offset: 0x000A8D54
		public static ST_TrueFalseBlank ReadTrueFalseBlank(XmlAttribute attr)
		{
			if (attr == null)
			{
				return ST_TrueFalseBlank.NONE;
			}
			if (string.IsNullOrEmpty(attr.Value))
			{
				return ST_TrueFalseBlank.NONE;
			}
			string a = attr.Value.ToLower();
			if (a == "t" || a == "true")
			{
				return ST_TrueFalseBlank.@true;
			}
			return ST_TrueFalseBlank.@false;
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x000AABA0 File Offset: 0x000A8DA0
		public static NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse ReadTrueFalse(XmlAttribute attr)
		{
			if (attr == null)
			{
				return NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@false;
			}
			if (string.IsNullOrEmpty(attr.Value))
			{
				return NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@false;
			}
			string a = attr.Value.ToLower();
			if (a == "t" || a == "true")
			{
				return NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@true;
			}
			return NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@false;
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x000AABEC File Offset: 0x000A8DEC
		public static ST_BorderShadow ReadBorderShadow(XmlAttribute attr)
		{
			if (attr == null)
			{
				return ST_BorderShadow.@false;
			}
			if (string.IsNullOrEmpty(attr.Value))
			{
				return ST_BorderShadow.@false;
			}
			string a = attr.Value.ToLower();
			if (a == "t" || a == "true")
			{
				return ST_BorderShadow.@true;
			}
			return ST_BorderShadow.@false;
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x000AAC38 File Offset: 0x000A8E38
		public static NPOI.OpenXmlFormats.Vml.ST_TrueFalse ReadTrueFalse2(XmlAttribute attr)
		{
			if (attr == null)
			{
				return NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@false;
			}
			if (string.IsNullOrEmpty(attr.Value))
			{
				return NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@false;
			}
			string a = attr.Value.ToLower();
			if (a == "t" || a == "true")
			{
				return NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@true;
			}
			return NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@false;
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x000AAC82 File Offset: 0x000A8E82
		public static void WriteAttribute(StreamWriter sw, string attributeName, NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x000AAC8D File Offset: 0x000A8E8D
		public static void WriteAttribute(StreamWriter sw, string attributeName, NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse value, bool defaultValue)
		{
			if (defaultValue && (value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.t || value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@true))
			{
				return;
			}
			if (!defaultValue && (value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.f || value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@false))
			{
				return;
			}
			if (value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.t || value == NPOI.OpenXmlFormats.Vml.Office.ST_TrueFalse.@true)
			{
				XmlHelper.WriteAttribute(sw, attributeName, "t");
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, "f");
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x000AACC7 File Offset: 0x000A8EC7
		public static void WriteAttribute(StreamWriter sw, string attributeName, ST_BorderShadow value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x000AACD2 File Offset: 0x000A8ED2
		public static void WriteAttribute(StreamWriter sw, string attributeName, ST_BorderShadow value, bool defaultValue)
		{
			if (defaultValue && (value == ST_BorderShadow.t || value == ST_BorderShadow.@true))
			{
				return;
			}
			if (!defaultValue && (value == ST_BorderShadow.f || value == ST_BorderShadow.@false))
			{
				return;
			}
			if (value == ST_BorderShadow.t || value == ST_BorderShadow.@true)
			{
				XmlHelper.WriteAttribute(sw, attributeName, "t");
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, "f");
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x000AAD0B File Offset: 0x000A8F0B
		public static void WriteAttribute(StreamWriter sw, string attributeName, NPOI.OpenXmlFormats.Vml.ST_TrueFalse value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x000AAD16 File Offset: 0x000A8F16
		public static void WriteAttribute(StreamWriter sw, string attributeName, NPOI.OpenXmlFormats.Vml.ST_TrueFalse value, bool defaultValue)
		{
			if (defaultValue && (value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t || value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@true))
			{
				return;
			}
			if (!defaultValue && (value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.f || value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@false))
			{
				return;
			}
			if (value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t || value == NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@true)
			{
				XmlHelper.WriteAttribute(sw, attributeName, "t");
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, "f");
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x000AAD50 File Offset: 0x000A8F50
		public static void WriteAttribute(StreamWriter sw, string attributeName, ST_TrueFalseBlank value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, null);
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x000AAD70 File Offset: 0x000A8F70
		public static void WriteAttribute(StreamWriter sw, string attributeName, ST_TrueFalseBlank value, bool? defaultValue)
		{
			if (defaultValue == null && value == ST_TrueFalseBlank.NONE)
			{
				return;
			}
			if (defaultValue == true && (value == ST_TrueFalseBlank.t || value == ST_TrueFalseBlank.@true))
			{
				return;
			}
			if (defaultValue == false && (value == ST_TrueFalseBlank.f || value == ST_TrueFalseBlank.@false))
			{
				return;
			}
			if (value == ST_TrueFalseBlank.t || value == ST_TrueFalseBlank.@true)
			{
				XmlHelper.WriteAttribute(sw, attributeName, "t");
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, "f");
		}
	}
}
