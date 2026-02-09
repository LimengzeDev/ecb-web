using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXml4Net.Util
{
	// Token: 0x0200002C RID: 44
	public static class XmlHelper
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x000091FC File Offset: 0x000073FC
		public static string GetEnumValue(Enum e)
		{
			Type type = e.GetType();
			FieldInfo field = type.GetField(e.ToString("G"));
			if (!field.IsDefined(typeof(XmlEnumAttribute), false))
			{
				return e.ToString("G");
			}
			object[] customAttributes = field.GetCustomAttributes(typeof(XmlEnumAttribute), false);
			XmlEnumAttribute xmlEnumAttribute = (XmlEnumAttribute)customAttributes[0];
			return xmlEnumAttribute.Name;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00009264 File Offset: 0x00007464
		public static string GetXmlAttrNameFromEnumValue<T>(T pEnumVal)
		{
			Type type = pEnumVal.GetType();
			FieldInfo field = type.GetField(Enum.GetName(typeof(T), pEnumVal));
			XmlEnumAttribute xmlEnumAttribute = (XmlEnumAttribute)field.GetCustomAttributes(typeof(XmlEnumAttribute), false)[0];
			return xmlEnumAttribute.Name;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000092BC File Offset: 0x000074BC
		public static T GetEnumValueFromString<T>(string value)
		{
			foreach (object obj in Enum.GetValues(typeof(T)))
			{
				T pEnumVal = (T)((object)obj);
				if (XmlHelper.GetXmlAttrNameFromEnumValue<T>(pEnumVal).Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return (T)((object)obj);
				}
			}
			throw new ArgumentException("No XmlEnumAttribute code exists for type " + typeof(T).ToString() + " corresponding to value of " + value);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000935C File Offset: 0x0000755C
		public static int ReadInt(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0;
			}
			int result;
			if (int.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00009380 File Offset: 0x00007580
		public static long ReadLong(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0L;
			}
			long result;
			if (long.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0L;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000093A8 File Offset: 0x000075A8
		public static int? ReadIntNull(XmlAttribute attr)
		{
			if (attr == null)
			{
				return null;
			}
			string value = attr.Value;
			int value2;
			if (value != "" && int.TryParse(value, out value2))
			{
				return new int?(value2);
			}
			return null;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000093F0 File Offset: 0x000075F0
		public static string ReadString(XmlAttribute attr)
		{
			if (attr == null)
			{
				return null;
			}
			return attr.Value;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00009400 File Offset: 0x00007600
		public static decimal ReadDecimal(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0m;
			}
			decimal result;
			if (decimal.TryParse(attr.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return 0m;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00009438 File Offset: 0x00007638
		public static uint ReadUInt(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0U;
			}
			uint result;
			if (uint.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0U;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000945C File Offset: 0x0000765C
		public static ulong ReadULong(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0UL;
			}
			ulong result;
			if (ulong.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0UL;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00009482 File Offset: 0x00007682
		public static bool ReadBool(XmlAttribute attr)
		{
			return XmlHelper.ReadBool(attr, false);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000948C File Offset: 0x0000768C
		public static double ReadDouble(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0.0;
			}
			string value = attr.Value;
			if (value == "")
			{
				return 0.0;
			}
			double result;
			if (double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return 0.0;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000094E0 File Offset: 0x000076E0
		public static double? ReadDoubleNull(XmlAttribute attr)
		{
			if (attr == null)
			{
				return null;
			}
			string value = attr.Value;
			if (value == "")
			{
				return null;
			}
			double value2;
			if (double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out value2))
			{
				return new double?(value2);
			}
			return null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000953C File Offset: 0x0000773C
		public static bool ReadBool(XmlAttribute attr, bool blankValue)
		{
			if (attr == null)
			{
				return blankValue;
			}
			string value = attr.Value;
			return value == "1" || value == "-1" || value.ToLower() == "true" || value.ToLower() == "on" || (value == "" && blankValue);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000095A8 File Offset: 0x000077A8
		public static DateTime? ReadDateTime(XmlAttribute attr)
		{
			if (attr == null)
			{
				return null;
			}
			return new DateTime?(DateTime.Parse(attr.Value));
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000095D4 File Offset: 0x000077D4
		public static string ExcelEncodeString(string t)
		{
			StringWriter stringWriter = new StringWriter();
			for (int i = 0; i < t.Length; i++)
			{
				if (t[i] <= '\u001f' && t[i] != '\t' && t[i] != '\n' && t[i] != '\r')
				{
					stringWriter.Write('?');
				}
				else if (t[i] == '￾')
				{
					stringWriter.Write('?');
				}
				else
				{
					stringWriter.Write(t[i]);
				}
			}
			return stringWriter.ToString();
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000965C File Offset: 0x0000785C
		public static string ExcelDecodeString(string t)
		{
			Match match = Regex.Match(t, "(_x005F|_x[0-9A-F]{4,4}_)");
			if (!match.Success)
			{
				return t;
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			while (match.Success)
			{
				if (num < match.Index)
				{
					stringBuilder.Append(t.Substring(num, match.Index - num));
				}
				if (!flag && match.Value == "_x005F")
				{
					flag = true;
				}
				else if (flag)
				{
					stringBuilder.Append(match.Value);
					flag = false;
				}
				else
				{
					stringBuilder.Append((char)int.Parse(match.Value.Substring(2, 4)));
				}
				num = match.Index + match.Length;
				match = match.NextMatch();
			}
			stringBuilder.Append(t.Substring(num, t.Length - num));
			return stringBuilder.ToString();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000972D File Offset: 0x0000792D
		public static string EncodeXml(string xml)
		{
			return xml.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000976C File Offset: 0x0000796C
		public static void WriteAttribute(StreamWriter sw, string attributeName, bool value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, true);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00009777 File Offset: 0x00007977
		public static void WriteAttribute(StreamWriter sw, string attributeName, bool value, bool writeIfBlank)
		{
			if (!value && !writeIfBlank)
			{
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, value ? "1" : "0");
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00009796 File Offset: 0x00007996
		public static void WriteAttribute(StreamWriter sw, string attributeName, double value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000097A1 File Offset: 0x000079A1
		public static void WriteAttribute(StreamWriter sw, string attributeName, double value, bool writeIfBlank)
		{
			if (value == 0.0 && !writeIfBlank)
			{
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, (value == 0.0) ? "0" : value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000097D9 File Offset: 0x000079D9
		public static void WriteAttribute(StreamWriter sw, string attributeName, int value, bool writeIfBlank)
		{
			if (value == 0 && !writeIfBlank)
			{
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000097F5 File Offset: 0x000079F5
		public static void WriteAttribute(StreamWriter sw, string attributeName, int value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00009800 File Offset: 0x00007A00
		public static void WriteAttribute(StreamWriter sw, string attributeName, string value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, value, false);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000980B File Offset: 0x00007A0B
		public static void WriteAttribute(StreamWriter sw, string attributeName, string value, bool writeIfBlank)
		{
			if (string.IsNullOrEmpty(value) && !writeIfBlank)
			{
				return;
			}
			sw.Write(string.Format(" {0}=\"{1}\"", attributeName, (value == null) ? string.Empty : XmlHelper.EncodeXml(value)));
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000983A File Offset: 0x00007A3A
		public static void WriteAttribute(StreamWriter sw, string attributeName, byte[] value)
		{
			if (value == null)
			{
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, BitConverter.ToString(value).Replace("-", ""), false);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000985D File Offset: 0x00007A5D
		public static void WriteAttribute(StreamWriter sw, string attributeName, uint value)
		{
			XmlHelper.WriteAttribute(sw, attributeName, (int)value, false);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009868 File Offset: 0x00007A68
		public static void WriteAttribute(StreamWriter sw, string attributeName, DateTime? value)
		{
			if (value == null)
			{
				return;
			}
			XmlHelper.WriteAttribute(sw, attributeName, value.ToString(), false);
			throw new NotImplementedException();
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009890 File Offset: 0x00007A90
		public static void LoadXmlSafe(XmlDocument xmlDoc, Stream stream)
		{
			XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings
			{
				XmlResolver = null,
				ProhibitDtd = true
			});
			xmlDoc.Load(reader);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000098C0 File Offset: 0x00007AC0
		public static void LoadXmlSafe(XmlDocument xmlDoc, string xml, Encoding encoding)
		{
			MemoryStream stream = new MemoryStream(encoding.GetBytes(xml));
			XmlHelper.LoadXmlSafe(xmlDoc, stream);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000098E4 File Offset: 0x00007AE4
		public static byte[] ReadBytes(XmlAttribute attr)
		{
			if (attr == null || string.IsNullOrEmpty(attr.Value))
			{
				return null;
			}
			int length = attr.Value.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = Convert.ToByte(attr.Value.Substring(i, 2), 16);
			}
			return array;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009940 File Offset: 0x00007B40
		public static sbyte ReadSByte(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0;
			}
			sbyte result;
			if (sbyte.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009964 File Offset: 0x00007B64
		public static ushort ReadUShort(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0;
			}
			ushort result;
			if (ushort.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00009988 File Offset: 0x00007B88
		public static byte ReadByte(XmlAttribute attr)
		{
			if (attr == null)
			{
				return 0;
			}
			byte result;
			if (byte.TryParse(attr.Value, out result))
			{
				return result;
			}
			return 0;
		}
	}
}
