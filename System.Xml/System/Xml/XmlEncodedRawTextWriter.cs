using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000CE RID: 206
	internal class XmlEncodedRawTextWriter : XmlRawWriter
	{
		// Token: 0x0600082C RID: 2092 RVA: 0x0001AFDC File Offset: 0x000191DC
		protected XmlEncodedRawTextWriter(XmlWriterSettings settings)
		{
			this.useAsync = settings.Async;
			this.newLineHandling = settings.NewLineHandling;
			this.omitXmlDeclaration = settings.OmitXmlDeclaration;
			this.newLineChars = settings.NewLineChars;
			this.checkCharacters = settings.CheckCharacters;
			this.closeOutput = settings.CloseOutput;
			this.standalone = settings.Standalone;
			this.outputMethod = settings.OutputMethod;
			this.mergeCDataSections = settings.MergeCDataSections;
			if (this.checkCharacters && this.newLineHandling == NewLineHandling.Replace)
			{
				this.ValidateContentChars(this.newLineChars, "NewLineChars", false);
			}
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0001B0A4 File Offset: 0x000192A4
		public XmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) : this(settings)
		{
			this.writer = writer;
			this.encoding = writer.Encoding;
			if (settings.Async)
			{
				this.bufLen = 65536;
			}
			this.bufChars = new char[this.bufLen + 32];
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this.standalone);
				this.autoXmlDeclaration = true;
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0001B110 File Offset: 0x00019310
		public XmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) : this(settings)
		{
			this.stream = stream;
			this.encoding = settings.Encoding;
			if (settings.Async)
			{
				this.bufLen = 65536;
			}
			this.bufChars = new char[this.bufLen + 32];
			this.bufBytes = new byte[this.bufChars.Length];
			this.bufBytesUsed = 0;
			this.trackTextContent = true;
			this.inTextContent = false;
			this.lastMarkPos = 0;
			this.textContentMarks = new int[64];
			this.textContentMarks[0] = 1;
			this.charEntityFallback = new CharEntityEncoderFallback();
			this.encoding = (Encoding)settings.Encoding.Clone();
			this.encoding.EncoderFallback = this.charEntityFallback;
			this.encoder = this.encoding.GetEncoder();
			if (!stream.CanSeek || stream.Position == 0L)
			{
				byte[] preamble = this.encoding.GetPreamble();
				if (preamble.Length != 0)
				{
					this.stream.Write(preamble, 0, preamble.Length);
				}
			}
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this.standalone);
				this.autoXmlDeclaration = true;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x0001B234 File Offset: 0x00019434
		public override XmlWriterSettings Settings
		{
			get
			{
				return new XmlWriterSettings
				{
					Encoding = this.encoding,
					OmitXmlDeclaration = this.omitXmlDeclaration,
					NewLineHandling = this.newLineHandling,
					NewLineChars = this.newLineChars,
					CloseOutput = this.closeOutput,
					ConformanceLevel = ConformanceLevel.Auto,
					CheckCharacters = this.checkCharacters,
					AutoXmlDeclaration = this.autoXmlDeclaration,
					Standalone = this.standalone,
					OutputMethod = this.outputMethod,
					ReadOnly = true
				};
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0001B2C4 File Offset: 0x000194C4
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					this.ChangeTextContentMark(false);
				}
				this.RawText("<?xml version=\"");
				this.RawText("1.0");
				if (this.encoding != null)
				{
					this.RawText("\" encoding=\"");
					this.RawText(this.encoding.WebName);
				}
				if (standalone != XmlStandalone.Omit)
				{
					this.RawText("\" standalone=\"");
					this.RawText((standalone == XmlStandalone.Yes) ? "yes" : "no");
				}
				this.RawText("\"?>");
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0001B367 File Offset: 0x00019567
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				this.WriteProcessingInstruction("xml", xmldecl);
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001B388 File Offset: 0x00019588
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			this.RawText("<!DOCTYPE ");
			this.RawText(name);
			int num;
			if (pubid != null)
			{
				this.RawText(" PUBLIC \"");
				this.RawText(pubid);
				this.RawText("\" \"");
				if (sysid != null)
				{
					this.RawText(sysid);
				}
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 34;
			}
			else if (sysid != null)
			{
				this.RawText(" SYSTEM \"");
				this.RawText(sysid);
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			else
			{
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
			}
			if (subset != null)
			{
				char[] array4 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 91;
				this.RawText(subset);
				char[] array5 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 93;
			}
			char[] array6 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 62;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001B4AC File Offset: 0x000196AC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 58;
			}
			this.RawText(localName);
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001B52C File Offset: 0x0001972C
		internal override void StartElementContent()
		{
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 62;
			this.contentPos = this.bufPos;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001B560 File Offset: 0x00019760
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num;
			if (this.contentPos != this.bufPos)
			{
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 47;
				if (prefix != null && prefix.Length != 0)
				{
					this.RawText(prefix);
					char[] array3 = this.bufChars;
					num = this.bufPos;
					this.bufPos = num + 1;
					array3[num] = 58;
				}
				this.RawText(localName);
				char[] array4 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 62;
				return;
			}
			this.bufPos--;
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 32;
			char[] array6 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 47;
			char[] array7 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001B674 File Offset: 0x00019874
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 58;
			}
			this.RawText(localName);
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 62;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001B71C File Offset: 0x0001991C
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num;
			if (this.attrEndPos == this.bufPos)
			{
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
			}
			if (prefix != null && prefix.Length > 0)
			{
				this.RawText(prefix);
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 58;
			}
			this.RawText(localName);
			char[] array3 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 61;
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 34;
			this.inAttributeValue = true;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001B7D8 File Offset: 0x000199D8
		public override void WriteEndAttribute()
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0001B829 File Offset: 0x00019A29
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(namespaceName);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x0001B83F File Offset: 0x00019A3F
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0001B844 File Offset: 0x00019A44
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (prefix.Length == 0)
			{
				this.RawText(" xmlns=\"");
			}
			else
			{
				this.RawText(" xmlns:");
				this.RawText(prefix);
				char[] array = this.bufChars;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 61;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			this.inAttributeValue = true;
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0001B8E4 File Offset: 0x00019AE4
		internal override void WriteEndNamespaceDeclaration()
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			this.inAttributeValue = false;
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0001B938 File Offset: 0x00019B38
		public override void WriteCData(string text)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num;
			if (this.mergeCDataSections && this.bufPos == this.cdataPos)
			{
				this.bufPos -= 3;
			}
			else
			{
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 33;
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 91;
				char[] array4 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 67;
				char[] array5 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 68;
				char[] array6 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array6[num] = 65;
				char[] array7 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array7[num] = 84;
				char[] array8 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array8[num] = 65;
				char[] array9 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array9[num] = 91;
			}
			this.WriteCDataSection(text);
			char[] array10 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array10[num] = 93;
			char[] array11 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array11[num] = 93;
			char[] array12 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array12[num] = 62;
			this.textPos = this.bufPos;
			this.cdataPos = this.bufPos;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0001BADC File Offset: 0x00019CDC
		public override void WriteComment(string text)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 33;
			char[] array3 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 45;
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 45;
			this.WriteCommentOrPi(text, 45);
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 45;
			char[] array6 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 45;
			char[] array7 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0001BBC0 File Offset: 0x00019DC0
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 63;
			this.RawText(name);
			if (text.Length > 0)
			{
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
				this.WriteCommentOrPi(text, 63);
			}
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 63;
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 62;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0001BC80 File Offset: 0x00019E80
		public override void WriteEntityRef(string name)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			this.RawText(name);
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0001BD00 File Offset: 0x00019F00
		public override void WriteCharEntity(char ch)
		{
			int num = (int)ch;
			string s = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this.checkCharacters && !this.xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 35;
			char[] array3 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 120;
			this.RawText(s);
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0001BDE8 File Offset: 0x00019FE8
		public unsafe override void WriteWhitespace(string ws)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			fixed (string text = ws)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* pSrcEnd = ptr + ws.Length;
				if (this.inAttributeValue)
				{
					this.WriteAttributeTextBlock(ptr, pSrcEnd);
				}
				else
				{
					this.WriteElementTextBlock(ptr, pSrcEnd);
				}
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0001BE44 File Offset: 0x0001A044
		public unsafe override void WriteString(string text)
		{
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* pSrcEnd = ptr + text.Length;
				if (this.inAttributeValue)
				{
					this.WriteAttributeTextBlock(ptr, pSrcEnd);
				}
				else
				{
					this.WriteElementTextBlock(ptr, pSrcEnd);
				}
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0001BEA0 File Offset: 0x0001A0A0
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			char[] array = this.bufChars;
			int num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array[num2] = 38;
			char[] array2 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array2[num2] = 35;
			char[] array3 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array3[num2] = 120;
			this.RawText(num.ToString("X", NumberFormatInfo.InvariantInfo));
			char[] array4 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array4[num2] = 59;
			this.textPos = this.bufPos;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0001BF58 File Offset: 0x0001A158
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			fixed (char* ptr = &buffer[index])
			{
				if (this.inAttributeValue)
				{
					this.WriteAttributeTextBlock(ptr, ptr + count);
				}
				else
				{
					this.WriteElementTextBlock(ptr, ptr + count);
				}
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0001BFB0 File Offset: 0x0001A1B0
		public unsafe override void WriteRaw(char[] buffer, int index, int count)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			fixed (char* ptr = &buffer[index])
			{
				this.WriteRawWithCharChecking(ptr, ptr + count);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0001BFFC File Offset: 0x0001A1FC
		public unsafe override void WriteRaw(string data)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			fixed (string text = data)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				this.WriteRawWithCharChecking(ptr, ptr + data.Length);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0001C050 File Offset: 0x0001A250
		public override void Close()
		{
			try
			{
				this.FlushBuffer();
				this.FlushEncoder();
			}
			finally
			{
				this.writeToNull = true;
				if (this.stream != null)
				{
					try
					{
						this.stream.Flush();
						goto IL_7D;
					}
					finally
					{
						try
						{
							if (this.closeOutput)
							{
								this.stream.Close();
							}
						}
						finally
						{
							this.stream = null;
						}
					}
				}
				if (this.writer != null)
				{
					try
					{
						this.writer.Flush();
					}
					finally
					{
						try
						{
							if (this.closeOutput)
							{
								this.writer.Close();
							}
						}
						finally
						{
							this.writer = null;
						}
					}
				}
				IL_7D:;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0001C11C File Offset: 0x0001A31C
		public override void Flush()
		{
			this.FlushBuffer();
			this.FlushEncoder();
			if (this.stream != null)
			{
				this.stream.Flush();
				return;
			}
			if (this.writer != null)
			{
				this.writer.Flush();
			}
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0001C154 File Offset: 0x0001A354
		protected virtual void FlushBuffer()
		{
			try
			{
				if (!this.writeToNull)
				{
					if (this.stream != null)
					{
						if (this.trackTextContent)
						{
							this.charEntityFallback.Reset(this.textContentMarks, this.lastMarkPos);
							if ((this.lastMarkPos & 1) != 0)
							{
								this.textContentMarks[1] = 1;
								this.lastMarkPos = 1;
							}
							else
							{
								this.lastMarkPos = 0;
							}
						}
						this.EncodeChars(1, this.bufPos, true);
					}
					else
					{
						this.writer.Write(this.bufChars, 1, this.bufPos - 1);
					}
				}
			}
			catch
			{
				this.writeToNull = true;
				throw;
			}
			finally
			{
				this.bufChars[0] = this.bufChars[this.bufPos - 1];
				this.textPos = ((this.textPos == this.bufPos) ? 1 : 0);
				this.attrEndPos = ((this.attrEndPos == this.bufPos) ? 1 : 0);
				this.contentPos = 0;
				this.cdataPos = 0;
				this.bufPos = 1;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0001C264 File Offset: 0x0001A464
		private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream)
		{
			while (startOffset < endOffset)
			{
				if (this.charEntityFallback != null)
				{
					this.charEntityFallback.StartOffset = startOffset;
				}
				int num;
				int num2;
				bool flag;
				this.encoder.Convert(this.bufChars, startOffset, endOffset - startOffset, this.bufBytes, this.bufBytesUsed, this.bufBytes.Length - this.bufBytesUsed, false, out num, out num2, out flag);
				startOffset += num;
				this.bufBytesUsed += num2;
				if (this.bufBytesUsed >= this.bufBytes.Length - 16)
				{
					this.stream.Write(this.bufBytes, 0, this.bufBytesUsed);
					this.bufBytesUsed = 0;
				}
			}
			if (writeAllToStream && this.bufBytesUsed > 0)
			{
				this.stream.Write(this.bufBytes, 0, this.bufBytesUsed);
				this.bufBytesUsed = 0;
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001C338 File Offset: 0x0001A538
		private void FlushEncoder()
		{
			if (this.stream != null)
			{
				int num;
				int num2;
				bool flag;
				this.encoder.Convert(this.bufChars, 1, 0, this.bufBytes, 0, this.bufBytes.Length, true, out num, out num2, out flag);
				if (num2 != 0)
				{
					this.stream.Write(this.bufBytes, 0, num2);
				}
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0001C38C File Offset: 0x0001A58C
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr3 != ptr + this.bufLen)
					{
						ptr3 = ptr + this.bufLen;
					}
					while (ptr2 < ptr3 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0)
					{
						*ptr2 = (char)num;
						ptr2++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						break;
					}
					if (ptr2 >= ptr3)
					{
						this.bufPos = (int)((long)(ptr2 - ptr));
						this.FlushBuffer();
						ptr2 = ptr + 1;
					}
					else
					{
						if (num <= 38)
						{
							switch (num)
							{
							case 9:
								if (this.newLineHandling == NewLineHandling.None)
								{
									*ptr2 = (char)num;
									ptr2++;
									goto IL_1D8;
								}
								ptr2 = XmlEncodedRawTextWriter.TabEntity(ptr2);
								goto IL_1D8;
							case 10:
								if (this.newLineHandling == NewLineHandling.None)
								{
									*ptr2 = (char)num;
									ptr2++;
									goto IL_1D8;
								}
								ptr2 = XmlEncodedRawTextWriter.LineFeedEntity(ptr2);
								goto IL_1D8;
							case 11:
							case 12:
								break;
							case 13:
								if (this.newLineHandling == NewLineHandling.None)
								{
									*ptr2 = (char)num;
									ptr2++;
									goto IL_1D8;
								}
								ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
								goto IL_1D8;
							default:
								if (num == 34)
								{
									ptr2 = XmlEncodedRawTextWriter.QuoteEntity(ptr2);
									goto IL_1D8;
								}
								if (num == 38)
								{
									ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
									goto IL_1D8;
								}
								break;
							}
						}
						else
						{
							if (num == 39)
							{
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1D8;
							}
							if (num == 60)
							{
								ptr2 = XmlEncodedRawTextWriter.LtEntity(ptr2);
								goto IL_1D8;
							}
							if (num == 62)
							{
								ptr2 = XmlEncodedRawTextWriter.GtEntity(ptr2);
								goto IL_1D8;
							}
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
							pSrc += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr2 = this.InvalidXmlChar(num, ptr2, true);
							pSrc++;
							continue;
						}
						*ptr2 = (char)num;
						ptr2++;
						pSrc++;
						continue;
						IL_1D8:
						pSrc++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0001C58C File Offset: 0x0001A78C
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr3 = ptr2 + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr3 != ptr + this.bufLen)
					{
						ptr3 = ptr + this.bufLen;
					}
					while (ptr2 < ptr3 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0)
					{
						*ptr2 = (char)num;
						ptr2++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						break;
					}
					if (ptr2 < ptr3)
					{
						if (num <= 38)
						{
							switch (num)
							{
							case 9:
								goto IL_114;
							case 10:
								if (this.newLineHandling == NewLineHandling.Replace)
								{
									ptr2 = this.WriteNewLine(ptr2);
									goto IL_1DB;
								}
								*ptr2 = (char)num;
								ptr2++;
								goto IL_1DB;
							case 11:
							case 12:
								break;
							case 13:
								switch (this.newLineHandling)
								{
								case NewLineHandling.Replace:
									if (pSrc[1] == '\n')
									{
										pSrc++;
									}
									ptr2 = this.WriteNewLine(ptr2);
									goto IL_1DB;
								case NewLineHandling.Entitize:
									ptr2 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr2);
									goto IL_1DB;
								case NewLineHandling.None:
									*ptr2 = (char)num;
									ptr2++;
									goto IL_1DB;
								default:
									goto IL_1DB;
								}
								break;
							default:
								if (num == 34)
								{
									goto IL_114;
								}
								if (num == 38)
								{
									ptr2 = XmlEncodedRawTextWriter.AmpEntity(ptr2);
									goto IL_1DB;
								}
								break;
							}
						}
						else
						{
							if (num == 39)
							{
								goto IL_114;
							}
							if (num == 60)
							{
								ptr2 = XmlEncodedRawTextWriter.LtEntity(ptr2);
								goto IL_1DB;
							}
							if (num == 62)
							{
								ptr2 = XmlEncodedRawTextWriter.GtEntity(ptr2);
								goto IL_1DB;
							}
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
							pSrc += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr2 = this.InvalidXmlChar(num, ptr2, true);
							pSrc++;
							continue;
						}
						*ptr2 = (char)num;
						ptr2++;
						pSrc++;
						continue;
						IL_1DB:
						pSrc++;
						continue;
						IL_114:
						*ptr2 = (char)num;
						ptr2++;
						goto IL_1DB;
					}
					this.bufPos = (int)((long)(ptr2 - ptr));
					this.FlushBuffer();
					ptr2 = ptr + 1;
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
				this.textPos = this.bufPos;
				this.contentPos = 0;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0001C7A4 File Offset: 0x0001A9A4
		protected unsafe void RawText(string s)
		{
			fixed (string text = s)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				this.RawText(ptr, ptr + s.Length);
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = ptr + this.bufPos;
				char* ptr3 = pSrcBegin;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr2 + (long)(pSrcEnd - ptr3) * 2L / 2L;
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr2 < ptr4 && (num = (int)(*ptr3)) < 55296)
					{
						ptr3++;
						*ptr2 = (char)num;
						ptr2++;
					}
					if (ptr3 >= pSrcEnd)
					{
						break;
					}
					if (ptr2 >= ptr4)
					{
						this.bufPos = (int)((long)(ptr2 - ptr));
						this.FlushBuffer();
						ptr2 = ptr + 1;
					}
					else if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
						ptr3 += 2;
					}
					else if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, false);
						ptr3++;
					}
					else
					{
						*ptr2 = (char)num;
						ptr2++;
						ptr3++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0001C8E8 File Offset: 0x0001AAE8
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = pSrcBegin;
				char* ptr3 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr3 + (long)(pSrcEnd - ptr2) * 2L / 2L;
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*ptr2)] & 64) != 0)
					{
						*ptr3 = (char)num;
						ptr3++;
						ptr2++;
					}
					if (ptr2 >= pSrcEnd)
					{
						break;
					}
					if (ptr3 < ptr4)
					{
						if (num <= 38)
						{
							switch (num)
							{
							case 9:
								goto IL_E4;
							case 10:
								if (this.newLineHandling == NewLineHandling.Replace)
								{
									ptr3 = this.WriteNewLine(ptr3);
									goto IL_18B;
								}
								*ptr3 = (char)num;
								ptr3++;
								goto IL_18B;
							case 11:
							case 12:
								break;
							case 13:
								if (this.newLineHandling == NewLineHandling.Replace)
								{
									if (ptr2[1] == '\n')
									{
										ptr2++;
									}
									ptr3 = this.WriteNewLine(ptr3);
									goto IL_18B;
								}
								*ptr3 = (char)num;
								ptr3++;
								goto IL_18B;
							default:
								if (num == 38)
								{
									goto IL_E4;
								}
								break;
							}
						}
						else if (num == 60 || num == 93)
						{
							goto IL_E4;
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
							ptr2 += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr3 = this.InvalidXmlChar(num, ptr3, false);
							ptr2++;
							continue;
						}
						*ptr3 = (char)num;
						ptr3++;
						ptr2++;
						continue;
						IL_18B:
						ptr2++;
						continue;
						IL_E4:
						*ptr3 = (char)num;
						ptr3++;
						goto IL_18B;
					}
					this.bufPos = (int)((long)(ptr3 - ptr));
					this.FlushBuffer();
					ptr3 = ptr + 1;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		protected unsafe void WriteCommentOrPi(string text, int stopChar)
		{
			if (text.Length == 0)
			{
				if (this.bufPos >= this.bufLen)
				{
					this.FlushBuffer();
				}
				return;
			}
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				fixed (char* ptr2 = this.bufChars)
				{
					char* ptr3 = ptr;
					char* ptr4 = ptr + text.Length;
					char* ptr5 = ptr2 + this.bufPos;
					int num = 0;
					for (;;)
					{
						char* ptr6 = ptr5 + (long)(ptr4 - ptr3) * 2L / 2L;
						if (ptr6 != ptr2 + this.bufLen)
						{
							ptr6 = ptr2 + this.bufLen;
						}
						while (ptr5 < ptr6 && (this.xmlCharType.charProperties[num = (int)(*ptr3)] & 64) != 0 && num != stopChar)
						{
							*ptr5 = (char)num;
							ptr5++;
							ptr3++;
						}
						if (ptr3 >= ptr4)
						{
							break;
						}
						if (ptr5 < ptr6)
						{
							if (num <= 45)
							{
								switch (num)
								{
								case 9:
									goto IL_22B;
								case 10:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_29B;
									}
									*ptr5 = (char)num;
									ptr5++;
									goto IL_29B;
								case 11:
								case 12:
									break;
								case 13:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										if (ptr3[1] == '\n')
										{
											ptr3++;
										}
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_29B;
									}
									*ptr5 = (char)num;
									ptr5++;
									goto IL_29B;
								default:
									if (num == 38)
									{
										goto IL_22B;
									}
									if (num == 45)
									{
										*ptr5 = '-';
										ptr5++;
										if (num == stopChar && (ptr3 + 1 == ptr4 || ptr3[1] == '-'))
										{
											*ptr5 = ' ';
											ptr5++;
											goto IL_29B;
										}
										goto IL_29B;
									}
									break;
								}
							}
							else
							{
								if (num == 60)
								{
									goto IL_22B;
								}
								if (num != 63)
								{
									if (num == 93)
									{
										*ptr5 = ']';
										ptr5++;
										goto IL_29B;
									}
								}
								else
								{
									*ptr5 = '?';
									ptr5++;
									if (num == stopChar && ptr3 + 1 < ptr4 && ptr3[1] == '>')
									{
										*ptr5 = ' ';
										ptr5++;
										goto IL_29B;
									}
									goto IL_29B;
								}
							}
							if (XmlCharType.IsSurrogate(num))
							{
								ptr5 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, ptr4, ptr5);
								ptr3 += 2;
								continue;
							}
							if (num <= 127 || num >= 65534)
							{
								ptr5 = this.InvalidXmlChar(num, ptr5, false);
								ptr3++;
								continue;
							}
							*ptr5 = (char)num;
							ptr5++;
							ptr3++;
							continue;
							IL_29B:
							ptr3++;
							continue;
							IL_22B:
							*ptr5 = (char)num;
							ptr5++;
							goto IL_29B;
						}
						this.bufPos = (int)((long)(ptr5 - ptr2));
						this.FlushBuffer();
						ptr5 = ptr2 + 1;
					}
					this.bufPos = (int)((long)(ptr5 - ptr2));
				}
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001CD64 File Offset: 0x0001AF64
		protected unsafe void WriteCDataSection(string text)
		{
			if (text.Length == 0)
			{
				if (this.bufPos >= this.bufLen)
				{
					this.FlushBuffer();
				}
				return;
			}
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				fixed (char* ptr2 = this.bufChars)
				{
					char* ptr3 = ptr;
					char* ptr4 = ptr + text.Length;
					char* ptr5 = ptr2 + this.bufPos;
					int num = 0;
					for (;;)
					{
						char* ptr6 = ptr5 + (long)(ptr4 - ptr3) * 2L / 2L;
						if (ptr6 != ptr2 + this.bufLen)
						{
							ptr6 = ptr2 + this.bufLen;
						}
						while (ptr5 < ptr6 && (this.xmlCharType.charProperties[num = (int)(*ptr3)] & 128) != 0 && num != 93)
						{
							*ptr5 = (char)num;
							ptr5++;
							ptr3++;
						}
						if (ptr3 >= ptr4)
						{
							break;
						}
						if (ptr5 < ptr6)
						{
							if (num <= 39)
							{
								switch (num)
								{
								case 9:
									goto IL_215;
								case 10:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_285;
									}
									*ptr5 = (char)num;
									ptr5++;
									goto IL_285;
								case 11:
								case 12:
									break;
								case 13:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										if (ptr3[1] == '\n')
										{
											ptr3++;
										}
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_285;
									}
									*ptr5 = (char)num;
									ptr5++;
									goto IL_285;
								default:
									if (num == 34 || num - 38 <= 1)
									{
										goto IL_215;
									}
									break;
								}
							}
							else
							{
								if (num == 60)
								{
									goto IL_215;
								}
								if (num == 62)
								{
									if (this.hadDoubleBracket && ptr5[-1] == ']')
									{
										ptr5 = XmlEncodedRawTextWriter.RawEndCData(ptr5);
										ptr5 = XmlEncodedRawTextWriter.RawStartCData(ptr5);
									}
									*ptr5 = '>';
									ptr5++;
									goto IL_285;
								}
								if (num == 93)
								{
									if (ptr5[-1] == ']')
									{
										this.hadDoubleBracket = true;
									}
									else
									{
										this.hadDoubleBracket = false;
									}
									*ptr5 = ']';
									ptr5++;
									goto IL_285;
								}
							}
							if (XmlCharType.IsSurrogate(num))
							{
								ptr5 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, ptr4, ptr5);
								ptr3 += 2;
								continue;
							}
							if (num <= 127 || num >= 65534)
							{
								ptr5 = this.InvalidXmlChar(num, ptr5, false);
								ptr3++;
								continue;
							}
							*ptr5 = (char)num;
							ptr5++;
							ptr3++;
							continue;
							IL_285:
							ptr3++;
							continue;
							IL_215:
							*ptr5 = (char)num;
							ptr5++;
							goto IL_285;
						}
						this.bufPos = (int)((long)(ptr5 - ptr2));
						this.FlushBuffer();
						ptr5 = ptr2 + 1;
					}
					this.bufPos = (int)((long)(ptr5 - ptr2));
				}
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0001D018 File Offset: 0x0001B218
		private unsafe static char* EncodeSurrogate(char* pSrc, char* pSrcEnd, char* pDst)
		{
			int num = (int)(*pSrc);
			if (num > 56319)
			{
				throw XmlConvert.CreateInvalidHighSurrogateCharException((char)num);
			}
			if (pSrc + 1 >= pSrcEnd)
			{
				throw new ArgumentException(Res.GetString("Xml_InvalidSurrogateMissingLowChar"));
			}
			int num2 = (int)pSrc[1];
			if (num2 >= 56320 && (LocalAppContextSwitches.DontThrowOnInvalidSurrogatePairs || num2 <= 57343))
			{
				*pDst = (char)num;
				pDst[1] = (char)num2;
				pDst += 2;
				return pDst;
			}
			throw XmlConvert.CreateInvalidSurrogatePairException((char)num2, (char)num);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0001D087 File Offset: 0x0001B287
		private unsafe char* InvalidXmlChar(int ch, char* pDst, bool entitize)
		{
			if (this.checkCharacters)
			{
				throw XmlConvert.CreateInvalidCharException((char)ch, '\0');
			}
			if (entitize)
			{
				return XmlEncodedRawTextWriter.CharEntity(pDst, (char)ch);
			}
			*pDst = (char)ch;
			pDst++;
			return pDst;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref char* pDst)
		{
			int num = (int)(*pSrc);
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			if (num <= 127 || num >= 65534)
			{
				pDst = this.InvalidXmlChar(num, pDst, false);
				pSrc += 2;
				return;
			}
			*pDst = (short)((ushort)num);
			pDst += 2;
			pSrc += 2;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0001D110 File Offset: 0x0001B310
		protected void ChangeTextContentMark(bool value)
		{
			this.inTextContent = value;
			if (this.lastMarkPos + 1 == this.textContentMarks.Length)
			{
				this.GrowTextContentMarks();
			}
			int[] array = this.textContentMarks;
			int num = this.lastMarkPos + 1;
			this.lastMarkPos = num;
			array[num] = this.bufPos;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0001D15C File Offset: 0x0001B35C
		private void GrowTextContentMarks()
		{
			int[] destinationArray = new int[this.textContentMarks.Length * 2];
			Array.Copy(this.textContentMarks, destinationArray, this.textContentMarks.Length);
			this.textContentMarks = destinationArray;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0001D194 File Offset: 0x0001B394
		protected unsafe char* WriteNewLine(char* pDst)
		{
			fixed (char* ptr = this.bufChars)
			{
				this.bufPos = (int)((long)(pDst - ptr));
				this.RawText(this.newLineChars);
				return ptr + this.bufPos;
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0001D1E3 File Offset: 0x0001B3E3
		protected unsafe static char* LtEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'l';
			pDst[2] = 't';
			pDst[3] = ';';
			return pDst + 4;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0001D207 File Offset: 0x0001B407
		protected unsafe static char* GtEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'g';
			pDst[2] = 't';
			pDst[3] = ';';
			return pDst + 4;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0001D22B File Offset: 0x0001B42B
		protected unsafe static char* AmpEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'a';
			pDst[2] = 'm';
			pDst[3] = 'p';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0001D258 File Offset: 0x0001B458
		protected unsafe static char* QuoteEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = 'q';
			pDst[2] = 'u';
			pDst[3] = 'o';
			pDst[4] = 't';
			pDst[5] = ';';
			return pDst + 6;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001D28E File Offset: 0x0001B48E
		protected unsafe static char* TabEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = '9';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001D2BB File Offset: 0x0001B4BB
		protected unsafe static char* LineFeedEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = 'A';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		protected unsafe static char* CarriageReturnEntity(char* pDst)
		{
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst[3] = 'D';
			pDst[4] = ';';
			return pDst + 5;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0001D318 File Offset: 0x0001B518
		private unsafe static char* CharEntity(char* pDst, char ch)
		{
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			*pDst = '&';
			pDst[1] = '#';
			pDst[2] = 'x';
			pDst += 3;
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = ptr;
				while ((*(pDst++) = *(ptr2++)) != '\0')
				{
				}
			}
			pDst[-1] = ';';
			return pDst;
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0001D38C File Offset: 0x0001B58C
		protected unsafe static char* RawStartCData(char* pDst)
		{
			*pDst = '<';
			pDst[1] = '!';
			pDst[2] = '[';
			pDst[3] = 'C';
			pDst[4] = 'D';
			pDst[5] = 'A';
			pDst[6] = 'T';
			pDst[7] = 'A';
			pDst[8] = '[';
			return pDst + 9;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0001D3E9 File Offset: 0x0001B5E9
		protected unsafe static char* RawEndCData(char* pDst)
		{
			*pDst = ']';
			pDst[1] = ']';
			pDst[2] = '>';
			return pDst + 3;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0001D404 File Offset: 0x0001B604
		protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace)
		{
			if (!allowOnlyWhitespace)
			{
				for (int i = 0; i < chars.Length; i++)
				{
					if (!this.xmlCharType.IsTextChar(chars[i]))
					{
						char c = chars[i];
						if (c <= '&')
						{
							switch (c)
							{
							case '\t':
							case '\n':
							case '\r':
								goto IL_119;
							case '\v':
							case '\f':
								goto IL_A0;
							default:
								if (c != '&')
								{
									goto IL_A0;
								}
								break;
							}
						}
						else if (c != '<' && c != ']')
						{
							goto IL_A0;
						}
						string @string = Res.GetString("Xml_InvalidCharacter", XmlException.BuildCharExceptionArgs(chars, i));
						goto IL_12A;
						IL_A0:
						if (XmlCharType.IsHighSurrogate((int)chars[i]))
						{
							if (i + 1 < chars.Length && XmlCharType.IsLowSurrogate((int)chars[i + 1]))
							{
								i++;
								goto IL_119;
							}
							@string = Res.GetString("Xml_InvalidSurrogateMissingLowChar");
						}
						else
						{
							if (!XmlCharType.IsLowSurrogate((int)chars[i]))
							{
								goto IL_119;
							}
							@string = Res.GetString("Xml_InvalidSurrogateHighChar", new object[]
							{
								((uint)chars[i]).ToString("X", CultureInfo.InvariantCulture)
							});
						}
						IL_12A:
						throw new ArgumentException(Res.GetString("Xml_InvalidCharsInIndent", new string[]
						{
							propertyName,
							@string
						}));
					}
					IL_119:;
				}
				return;
			}
			if (!this.xmlCharType.IsOnlyWhitespace(chars))
			{
				throw new ArgumentException(Res.GetString("Xml_IndentCharsNotWhitespace", new object[]
				{
					propertyName
				}));
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0001D559 File Offset: 0x0001B759
		protected void CheckAsyncCall()
		{
			if (!this.useAsync)
			{
				throw new InvalidOperationException(Res.GetString("Xml_WriterAsyncNotSetException"));
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0001D574 File Offset: 0x0001B774
		internal override async Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			this.CheckAsyncCall();
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					this.ChangeTextContentMark(false);
				}
				await this.RawTextAsync("<?xml version=\"").ConfigureAwait(false);
				await this.RawTextAsync("1.0").ConfigureAwait(false);
				if (this.encoding != null)
				{
					await this.RawTextAsync("\" encoding=\"").ConfigureAwait(false);
					await this.RawTextAsync(this.encoding.WebName).ConfigureAwait(false);
				}
				if (standalone != XmlStandalone.Omit)
				{
					await this.RawTextAsync("\" standalone=\"").ConfigureAwait(false);
					await this.RawTextAsync((standalone == XmlStandalone.Yes) ? "yes" : "no").ConfigureAwait(false);
				}
				await this.RawTextAsync("\"?>").ConfigureAwait(false);
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0001D5C1 File Offset: 0x0001B7C1
		internal override Task WriteXmlDeclarationAsync(string xmldecl)
		{
			this.CheckAsyncCall();
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				return this.WriteProcessingInstructionAsync("xml", xmldecl);
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		public override async Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			await this.RawTextAsync("<!DOCTYPE ").ConfigureAwait(false);
			await this.RawTextAsync(name).ConfigureAwait(false);
			int num;
			if (pubid != null)
			{
				await this.RawTextAsync(" PUBLIC \"").ConfigureAwait(false);
				await this.RawTextAsync(pubid).ConfigureAwait(false);
				await this.RawTextAsync("\" \"").ConfigureAwait(false);
				if (sysid != null)
				{
					await this.RawTextAsync(sysid).ConfigureAwait(false);
				}
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 34;
			}
			else if (sysid != null)
			{
				await this.RawTextAsync(" SYSTEM \"").ConfigureAwait(false);
				await this.RawTextAsync(sysid).ConfigureAwait(false);
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			else
			{
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
			}
			if (subset != null)
			{
				char[] array4 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 91;
				await this.RawTextAsync(subset).ConfigureAwait(false);
				char[] array5 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 93;
			}
			char[] array6 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 62;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001D654 File Offset: 0x0001B854
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			Task task;
			if (prefix != null && prefix.Length != 0)
			{
				task = this.RawTextAsync(prefix + ":" + localName);
			}
			else
			{
				task = this.RawTextAsync(localName);
			}
			return task.CallVoidFuncWhenFinish(new Action(this.WriteStartElementAsync_SetAttEndPos));
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0001D6D2 File Offset: 0x0001B8D2
		private void WriteStartElementAsync_SetAttEndPos()
		{
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num;
			if (this.contentPos == this.bufPos)
			{
				this.bufPos--;
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 47;
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 62;
				return AsyncHelper.DoneTask;
			}
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 60;
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix + ":" + localName + ">");
			}
			return this.RawTextAsync(localName + ">");
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0001D7E4 File Offset: 0x0001B9E4
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix + ":" + localName + ">");
			}
			return this.RawTextAsync(localName + ">");
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0001D878 File Offset: 0x0001BA78
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (this.attrEndPos == this.bufPos)
			{
				char[] array = this.bufChars;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
			}
			Task task;
			if (prefix != null && prefix.Length > 0)
			{
				task = this.RawTextAsync(prefix + ":" + localName);
			}
			else
			{
				task = this.RawTextAsync(localName);
			}
			return task.CallVoidFuncWhenFinish(new Action(this.WriteStartAttribute_SetInAttribute));
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0001D908 File Offset: 0x0001BB08
		private void WriteStartAttribute_SetInAttribute()
		{
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 61;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 34;
			this.inAttributeValue = true;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0001D950 File Offset: 0x0001BB50
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0001D9AC File Offset: 0x0001BBAC
		internal override async Task WriteNamespaceDeclarationAsync(string prefix, string namespaceName)
		{
			this.CheckAsyncCall();
			await this.WriteStartNamespaceDeclarationAsync(prefix).ConfigureAwait(false);
			await this.WriteStringAsync(namespaceName).ConfigureAwait(false);
			await this.WriteEndNamespaceDeclarationAsync().ConfigureAwait(false);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0001DA04 File Offset: 0x0001BC04
		internal override async Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (prefix.Length == 0)
			{
				await this.RawTextAsync(" xmlns=\"").ConfigureAwait(false);
			}
			else
			{
				await this.RawTextAsync(" xmlns:").ConfigureAwait(false);
				await this.RawTextAsync(prefix).ConfigureAwait(false);
				char[] array = this.bufChars;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 61;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			this.inAttributeValue = true;
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0001DA54 File Offset: 0x0001BC54
		internal override Task WriteEndNamespaceDeclarationAsync()
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			this.inAttributeValue = false;
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.attrEndPos = this.bufPos;
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
		public override async Task WriteCDataAsync(string text)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num;
			if (this.mergeCDataSections && this.bufPos == this.cdataPos)
			{
				this.bufPos -= 3;
			}
			else
			{
				char[] array = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				char[] array2 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 33;
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 91;
				char[] array4 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 67;
				char[] array5 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 68;
				char[] array6 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array6[num] = 65;
				char[] array7 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array7[num] = 84;
				char[] array8 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array8[num] = 65;
				char[] array9 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array9[num] = 91;
			}
			await this.WriteCDataSectionAsync(text).ConfigureAwait(false);
			char[] array10 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array10[num] = 93;
			char[] array11 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array11[num] = 93;
			char[] array12 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array12[num] = 62;
			this.textPos = this.bufPos;
			this.cdataPos = this.bufPos;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001DB00 File Offset: 0x0001BD00
		public override async Task WriteCommentAsync(string text)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 33;
			char[] array3 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 45;
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 45;
			await this.WriteCommentOrPiAsync(text, 45).ConfigureAwait(false);
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 45;
			char[] array6 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 45;
			char[] array7 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001DB50 File Offset: 0x0001BD50
		public override async Task WriteProcessingInstructionAsync(string name, string text)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 63;
			await this.RawTextAsync(name).ConfigureAwait(false);
			if (text.Length > 0)
			{
				char[] array3 = this.bufChars;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
				await this.WriteCommentOrPiAsync(text, 63).ConfigureAwait(false);
			}
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 63;
			char[] array5 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 62;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001DBA8 File Offset: 0x0001BDA8
		public override async Task WriteEntityRefAsync(string name)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			await this.RawTextAsync(name).ConfigureAwait(false);
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				await this.FlushBufferAsync().ConfigureAwait(false);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		public override async Task WriteCharEntityAsync(char ch)
		{
			this.CheckAsyncCall();
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this.checkCharacters && !this.xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			char[] array = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			char[] array2 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 35;
			char[] array3 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 120;
			await this.RawTextAsync(text).ConfigureAwait(false);
			char[] array4 = this.bufChars;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				await this.FlushBufferAsync().ConfigureAwait(false);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001DC45 File Offset: 0x0001BE45
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(ws);
			}
			return this.WriteElementTextBlockAsync(ws);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001DC7B File Offset: 0x0001BE7B
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(text);
			}
			return this.WriteElementTextBlockAsync(text);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001DCB4 File Offset: 0x0001BEB4
		public override async Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			char[] array = this.bufChars;
			int num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array[num2] = 38;
			char[] array2 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array2[num2] = 35;
			char[] array3 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array3[num2] = 120;
			await this.RawTextAsync(num.ToString("X", NumberFormatInfo.InvariantInfo)).ConfigureAwait(false);
			char[] array4 = this.bufChars;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array4[num2] = 59;
			this.textPos = this.bufPos;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001DD09 File Offset: 0x0001BF09
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && !this.inTextContent)
			{
				this.ChangeTextContentMark(true);
			}
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(buffer, index, count);
			}
			return this.WriteElementTextBlockAsync(buffer, index, count);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001DD44 File Offset: 0x0001BF44
		public override async Task WriteRawAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			await this.WriteRawWithCharCheckingAsync(buffer, index, count).ConfigureAwait(false);
			this.textPos = this.bufPos;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
		public override async Task WriteRawAsync(string data)
		{
			this.CheckAsyncCall();
			if (this.trackTextContent && this.inTextContent)
			{
				this.ChangeTextContentMark(false);
			}
			await this.WriteRawWithCharCheckingAsync(data).ConfigureAwait(false);
			this.textPos = this.bufPos;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0001DDF4 File Offset: 0x0001BFF4
		public override async Task FlushAsync()
		{
			this.CheckAsyncCall();
			await this.FlushBufferAsync().ConfigureAwait(false);
			await this.FlushEncoderAsync().ConfigureAwait(false);
			if (this.stream != null)
			{
				await this.stream.FlushAsync().ConfigureAwait(false);
			}
			else if (this.writer != null)
			{
				await this.writer.FlushAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001DE3C File Offset: 0x0001C03C
		protected virtual async Task FlushBufferAsync()
		{
			try
			{
				if (!this.writeToNull)
				{
					if (this.stream != null)
					{
						if (this.trackTextContent)
						{
							this.charEntityFallback.Reset(this.textContentMarks, this.lastMarkPos);
							if ((this.lastMarkPos & 1) != 0)
							{
								this.textContentMarks[1] = 1;
								this.lastMarkPos = 1;
							}
							else
							{
								this.lastMarkPos = 0;
							}
						}
						await this.EncodeCharsAsync(1, this.bufPos, true).ConfigureAwait(false);
					}
					else
					{
						await this.writer.WriteAsync(this.bufChars, 1, this.bufPos - 1).ConfigureAwait(false);
					}
				}
			}
			catch
			{
				this.writeToNull = true;
				throw;
			}
			finally
			{
				this.bufChars[0] = this.bufChars[this.bufPos - 1];
				this.textPos = ((this.textPos == this.bufPos) ? 1 : 0);
				this.attrEndPos = ((this.attrEndPos == this.bufPos) ? 1 : 0);
				this.contentPos = 0;
				this.cdataPos = 0;
				this.bufPos = 1;
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001DE84 File Offset: 0x0001C084
		private async Task EncodeCharsAsync(int startOffset, int endOffset, bool writeAllToStream)
		{
			while (startOffset < endOffset)
			{
				if (this.charEntityFallback != null)
				{
					this.charEntityFallback.StartOffset = startOffset;
				}
				int num;
				int num2;
				bool flag;
				this.encoder.Convert(this.bufChars, startOffset, endOffset - startOffset, this.bufBytes, this.bufBytesUsed, this.bufBytes.Length - this.bufBytesUsed, false, out num, out num2, out flag);
				startOffset += num;
				this.bufBytesUsed += num2;
				if (this.bufBytesUsed >= this.bufBytes.Length - 16)
				{
					await this.stream.WriteAsync(this.bufBytes, 0, this.bufBytesUsed).ConfigureAwait(false);
					this.bufBytesUsed = 0;
				}
			}
			if (writeAllToStream && this.bufBytesUsed > 0)
			{
				await this.stream.WriteAsync(this.bufBytes, 0, this.bufBytesUsed).ConfigureAwait(false);
				this.bufBytesUsed = 0;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
		private Task FlushEncoderAsync()
		{
			if (this.stream != null)
			{
				int num;
				int num2;
				bool flag;
				this.encoder.Convert(this.bufChars, 1, 0, this.bufBytes, 0, this.bufBytes.Length, true, out num, out num2, out flag);
				if (num2 != 0)
				{
					return this.stream.WriteAsync(this.bufBytes, 0, num2);
				}
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001DF40 File Offset: 0x0001C140
		[SecuritySafeCritical]
		protected unsafe int WriteAttributeTextBlockNoFlush(char* pSrc, char* pSrcEnd)
		{
			char* ptr = pSrc;
			fixed (char* ptr2 = this.bufChars)
			{
				char* ptr3 = ptr2 + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr3 + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr4 != ptr2 + this.bufLen)
					{
						ptr4 = ptr2 + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0)
					{
						*ptr3 = (char)num;
						ptr3++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						goto IL_1F2;
					}
					if (ptr3 >= ptr4)
					{
						break;
					}
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							if (this.newLineHandling == NewLineHandling.None)
							{
								*ptr3 = (char)num;
								ptr3++;
								goto IL_1E8;
							}
							ptr3 = XmlEncodedRawTextWriter.TabEntity(ptr3);
							goto IL_1E8;
						case 10:
							if (this.newLineHandling == NewLineHandling.None)
							{
								*ptr3 = (char)num;
								ptr3++;
								goto IL_1E8;
							}
							ptr3 = XmlEncodedRawTextWriter.LineFeedEntity(ptr3);
							goto IL_1E8;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.None)
							{
								*ptr3 = (char)num;
								ptr3++;
								goto IL_1E8;
							}
							ptr3 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr3);
							goto IL_1E8;
						default:
							if (num == 34)
							{
								ptr3 = XmlEncodedRawTextWriter.QuoteEntity(ptr3);
								goto IL_1E8;
							}
							if (num == 38)
							{
								ptr3 = XmlEncodedRawTextWriter.AmpEntity(ptr3);
								goto IL_1E8;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1E8;
						}
						if (num == 60)
						{
							ptr3 = XmlEncodedRawTextWriter.LtEntity(ptr3);
							goto IL_1E8;
						}
						if (num == 62)
						{
							ptr3 = XmlEncodedRawTextWriter.GtEntity(ptr3);
							goto IL_1E8;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, true);
						pSrc++;
						continue;
					}
					*ptr3 = (char)num;
					ptr3++;
					pSrc++;
					continue;
					IL_1E8:
					pSrc++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				return (int)((long)(pSrc - ptr));
				IL_1F2:
				this.bufPos = (int)((long)(ptr3 - ptr2));
			}
			return -1;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001E154 File Offset: 0x0001C354
		[SecuritySafeCritical]
		protected unsafe int WriteAttributeTextBlockNoFlush(char[] chars, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* pSrcEnd = ptr2 + count;
				return this.WriteAttributeTextBlockNoFlush(ptr2, pSrcEnd);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001E180 File Offset: 0x0001C380
		[SecuritySafeCritical]
		protected unsafe int WriteAttributeTextBlockNoFlush(string text, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			char* pSrcEnd = ptr2 + count;
			return this.WriteAttributeTextBlockNoFlush(ptr2, pSrcEnd);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001E1B8 File Offset: 0x0001C3B8
		protected async Task WriteAttributeTextBlockAsync(char[] chars, int index, int count)
		{
			int writeLen = 0;
			int curIndex = index;
			int leftCount = count;
			do
			{
				writeLen = this.WriteAttributeTextBlockNoFlush(chars, curIndex, leftCount);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001E218 File Offset: 0x0001C418
		protected Task WriteAttributeTextBlockAsync(string text)
		{
			int num = 0;
			int num2 = text.Length;
			int num3 = this.WriteAttributeTextBlockNoFlush(text, num, num2);
			num += num3;
			num2 -= num3;
			if (num3 >= 0)
			{
				return this._WriteAttributeTextBlockAsync(text, num, num2);
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001E258 File Offset: 0x0001C458
		private async Task _WriteAttributeTextBlockAsync(string text, int curIndex, int leftCount)
		{
			await this.FlushBufferAsync().ConfigureAwait(false);
			int writeLen;
			do
			{
				writeLen = this.WriteAttributeTextBlockNoFlush(text, curIndex, leftCount);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001E2B8 File Offset: 0x0001C4B8
		[SecuritySafeCritical]
		protected unsafe int WriteElementTextBlockNoFlush(char* pSrc, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			char* ptr = pSrc;
			fixed (char* ptr2 = this.bufChars)
			{
				char* ptr3 = ptr2 + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr3 + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr4 != ptr2 + this.bufLen)
					{
						ptr4 = ptr2 + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0)
					{
						*ptr3 = (char)num;
						ptr3++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						goto IL_215;
					}
					if (ptr3 >= ptr4)
					{
						break;
					}
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							goto IL_11E;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_13;
							}
							*ptr3 = (char)num;
							ptr3++;
							goto IL_20B;
						case 11:
						case 12:
							break;
						case 13:
							switch (this.newLineHandling)
							{
							case NewLineHandling.Replace:
								goto IL_17B;
							case NewLineHandling.Entitize:
								ptr3 = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr3);
								goto IL_20B;
							case NewLineHandling.None:
								*ptr3 = (char)num;
								ptr3++;
								goto IL_20B;
							default:
								goto IL_20B;
							}
							break;
						default:
							if (num == 34)
							{
								goto IL_11E;
							}
							if (num == 38)
							{
								ptr3 = XmlEncodedRawTextWriter.AmpEntity(ptr3);
								goto IL_20B;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							goto IL_11E;
						}
						if (num == 60)
						{
							ptr3 = XmlEncodedRawTextWriter.LtEntity(ptr3);
							goto IL_20B;
						}
						if (num == 62)
						{
							ptr3 = XmlEncodedRawTextWriter.GtEntity(ptr3);
							goto IL_20B;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, true);
						pSrc++;
						continue;
					}
					*ptr3 = (char)num;
					ptr3++;
					pSrc++;
					continue;
					IL_20B:
					pSrc++;
					continue;
					IL_11E:
					*ptr3 = (char)num;
					ptr3++;
					goto IL_20B;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				return (int)((long)(pSrc - ptr));
				Block_13:
				this.bufPos = (int)((long)(ptr3 - ptr2));
				needWriteNewLine = true;
				return (int)((long)(pSrc - ptr));
				IL_17B:
				if (pSrc[1] == '\n')
				{
					pSrc++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				needWriteNewLine = true;
				return (int)((long)(pSrc - ptr));
				IL_215:
				this.bufPos = (int)((long)(ptr3 - ptr2));
				this.textPos = this.bufPos;
				this.contentPos = 0;
			}
			return -1;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001E500 File Offset: 0x0001C700
		[SecuritySafeCritical]
		protected unsafe int WriteElementTextBlockNoFlush(char[] chars, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				this.contentPos = 0;
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* pSrcEnd = ptr2 + count;
				return this.WriteElementTextBlockNoFlush(ptr2, pSrcEnd, out needWriteNewLine);
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001E53C File Offset: 0x0001C73C
		[SecuritySafeCritical]
		protected unsafe int WriteElementTextBlockNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				this.contentPos = 0;
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			char* pSrcEnd = ptr2 + count;
			return this.WriteElementTextBlockNoFlush(ptr2, pSrcEnd, out needWriteNewLine);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001E584 File Offset: 0x0001C784
		protected async Task WriteElementTextBlockAsync(char[] chars, int index, int count)
		{
			int writeLen = 0;
			int curIndex = index;
			int leftCount = count;
			bool needWriteNewLine = false;
			do
			{
				writeLen = this.WriteElementTextBlockNoFlush(chars, curIndex, leftCount, out needWriteNewLine);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (needWriteNewLine)
				{
					await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
					curIndex++;
					leftCount--;
				}
				else if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0 || needWriteNewLine);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001E5E4 File Offset: 0x0001C7E4
		protected Task WriteElementTextBlockAsync(string text)
		{
			int num = 0;
			int num2 = text.Length;
			bool flag = false;
			int num3 = this.WriteElementTextBlockNoFlush(text, num, num2, out flag);
			num += num3;
			num2 -= num3;
			if (flag)
			{
				return this._WriteElementTextBlockAsync(true, text, num, num2);
			}
			if (num3 >= 0)
			{
				return this._WriteElementTextBlockAsync(false, text, num, num2);
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001E634 File Offset: 0x0001C834
		private async Task _WriteElementTextBlockAsync(bool newLine, string text, int curIndex, int leftCount)
		{
			int writeLen = 0;
			bool needWriteNewLine = false;
			if (newLine)
			{
				await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
				curIndex++;
				leftCount--;
			}
			else
			{
				await this.FlushBufferAsync().ConfigureAwait(false);
			}
			do
			{
				writeLen = this.WriteElementTextBlockNoFlush(text, curIndex, leftCount, out needWriteNewLine);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (needWriteNewLine)
				{
					await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
					curIndex++;
					leftCount--;
				}
				else if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0 || needWriteNewLine);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001E69C File Offset: 0x0001C89C
		[SecuritySafeCritical]
		protected unsafe int RawTextNoFlush(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = ptr + this.bufPos;
				char* ptr3 = pSrcBegin;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr2 + (long)(pSrcEnd - ptr3) * 2L / 2L;
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr2 < ptr4 && (num = (int)(*ptr3)) < 55296)
					{
						ptr3++;
						*ptr2 = (char)num;
						ptr2++;
					}
					if (ptr3 >= pSrcEnd)
					{
						goto IL_FC;
					}
					if (ptr2 >= ptr4)
					{
						break;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
						ptr3 += 2;
					}
					else if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, false);
						ptr3++;
					}
					else
					{
						*ptr2 = (char)num;
						ptr2++;
						ptr3++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
				return (int)((long)(ptr3 - pSrcBegin));
				IL_FC:
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
			return -1;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001E7B8 File Offset: 0x0001C9B8
		[SecuritySafeCritical]
		protected unsafe int RawTextNoFlush(string text, int index, int count)
		{
			if (count == 0)
			{
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			char* pSrcEnd = ptr2 + count;
			return this.RawTextNoFlush(ptr2, pSrcEnd);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001E7F0 File Offset: 0x0001C9F0
		protected Task RawTextAsync(string text)
		{
			int num = 0;
			int num2 = text.Length;
			int num3 = this.RawTextNoFlush(text, num, num2);
			num += num3;
			num2 -= num3;
			if (num3 >= 0)
			{
				return this._RawTextAsync(text, num, num2);
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001E830 File Offset: 0x0001CA30
		private async Task _RawTextAsync(string text, int curIndex, int leftCount)
		{
			await this.FlushBufferAsync().ConfigureAwait(false);
			int writeLen = 0;
			do
			{
				writeLen = this.RawTextNoFlush(text, curIndex, leftCount);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001E890 File Offset: 0x0001CA90
		[SecuritySafeCritical]
		protected unsafe int WriteRawWithCharCheckingNoFlush(char* pSrcBegin, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			fixed (char* ptr = this.bufChars)
			{
				char* ptr2 = pSrcBegin;
				char* ptr3 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr4 = ptr3 + (long)(pSrcEnd - ptr2) * 2L / 2L;
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*ptr2)] & 64) != 0)
					{
						*ptr3 = (char)num;
						ptr3++;
						ptr2++;
					}
					if (ptr2 >= pSrcEnd)
					{
						goto IL_1D5;
					}
					if (ptr3 >= ptr4)
					{
						break;
					}
					if (num <= 38)
					{
						switch (num)
						{
						case 9:
							goto IL_F2;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_12;
							}
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1CC;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_10;
							}
							*ptr3 = (char)num;
							ptr3++;
							goto IL_1CC;
						default:
							if (num == 38)
							{
								goto IL_F2;
							}
							break;
						}
					}
					else if (num == 60 || num == 93)
					{
						goto IL_F2;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
						ptr2 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, false);
						ptr2++;
						continue;
					}
					*ptr3 = (char)num;
					ptr3++;
					ptr2++;
					continue;
					IL_1CC:
					ptr2++;
					continue;
					IL_F2:
					*ptr3 = (char)num;
					ptr3++;
					goto IL_1CC;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
				return (int)((long)(ptr2 - pSrcBegin));
				Block_10:
				if (ptr2[1] == '\n')
				{
					ptr2++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
				needWriteNewLine = true;
				return (int)((long)(ptr2 - pSrcBegin));
				Block_12:
				this.bufPos = (int)((long)(ptr3 - ptr));
				needWriteNewLine = true;
				return (int)((long)(ptr2 - pSrcBegin));
				IL_1D5:
				this.bufPos = (int)((long)(ptr3 - ptr));
			}
			return -1;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001EA88 File Offset: 0x0001CC88
		[SecuritySafeCritical]
		protected unsafe int WriteRawWithCharCheckingNoFlush(char[] chars, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			fixed (char* ptr = &chars[index])
			{
				char* ptr2 = ptr;
				char* pSrcEnd = ptr2 + count;
				return this.WriteRawWithCharCheckingNoFlush(ptr2, pSrcEnd, out needWriteNewLine);
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001EABC File Offset: 0x0001CCBC
		[SecuritySafeCritical]
		protected unsafe int WriteRawWithCharCheckingNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			char* pSrcEnd = ptr2 + count;
			return this.WriteRawWithCharCheckingNoFlush(ptr2, pSrcEnd, out needWriteNewLine);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001EAFC File Offset: 0x0001CCFC
		protected async Task WriteRawWithCharCheckingAsync(char[] chars, int index, int count)
		{
			int writeLen = 0;
			int curIndex = index;
			int leftCount = count;
			bool needWriteNewLine = false;
			do
			{
				writeLen = this.WriteRawWithCharCheckingNoFlush(chars, curIndex, leftCount, out needWriteNewLine);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (needWriteNewLine)
				{
					await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
					curIndex++;
					leftCount--;
				}
				else if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0 || needWriteNewLine);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		protected async Task WriteRawWithCharCheckingAsync(string text)
		{
			int writeLen = 0;
			int curIndex = 0;
			int leftCount = text.Length;
			bool needWriteNewLine = false;
			do
			{
				writeLen = this.WriteRawWithCharCheckingNoFlush(text, curIndex, leftCount, out needWriteNewLine);
				curIndex += writeLen;
				leftCount -= writeLen;
				if (needWriteNewLine)
				{
					await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
					curIndex++;
					leftCount--;
				}
				else if (writeLen >= 0)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			while (writeLen >= 0 || needWriteNewLine);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001EBAC File Offset: 0x0001CDAC
		[SecuritySafeCritical]
		protected unsafe int WriteCommentOrPiNoFlush(string text, int index, int count, int stopChar, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			fixed (char* ptr3 = this.bufChars)
			{
				char* ptr4 = ptr2;
				char* ptr5 = ptr4;
				char* ptr6 = ptr2 + count;
				char* ptr7 = ptr3 + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr8 = ptr7 + (long)(ptr6 - ptr4) * 2L / 2L;
					if (ptr8 != ptr3 + this.bufLen)
					{
						ptr8 = ptr3 + this.bufLen;
					}
					while (ptr7 < ptr8 && (this.xmlCharType.charProperties[num = (int)(*ptr4)] & 64) != 0 && num != stopChar)
					{
						*ptr7 = (char)num;
						ptr7++;
						ptr4++;
					}
					if (ptr4 >= ptr6)
					{
						goto IL_2B6;
					}
					if (ptr7 >= ptr8)
					{
						break;
					}
					if (num <= 45)
					{
						switch (num)
						{
						case 9:
							goto IL_23B;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_23;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_2AB;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_21;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_2AB;
						default:
							if (num == 38)
							{
								goto IL_23B;
							}
							if (num == 45)
							{
								*ptr7 = '-';
								ptr7++;
								if (num == stopChar && (ptr4 + 1 == ptr6 || ptr4[1] == '-'))
								{
									*ptr7 = ' ';
									ptr7++;
									goto IL_2AB;
								}
								goto IL_2AB;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_23B;
						}
						if (num != 63)
						{
							if (num == 93)
							{
								*ptr7 = ']';
								ptr7++;
								goto IL_2AB;
							}
						}
						else
						{
							*ptr7 = '?';
							ptr7++;
							if (num == stopChar && ptr4 + 1 < ptr6 && ptr4[1] == '>')
							{
								*ptr7 = ' ';
								ptr7++;
								goto IL_2AB;
							}
							goto IL_2AB;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr4, ptr6, ptr7);
						ptr4 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr4++;
						continue;
					}
					*ptr7 = (char)num;
					ptr7++;
					ptr4++;
					continue;
					IL_2AB:
					ptr4++;
					continue;
					IL_23B:
					*ptr7 = (char)num;
					ptr7++;
					goto IL_2AB;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				return (int)((long)(ptr4 - ptr5));
				Block_21:
				if (ptr4[1] == '\n')
				{
					ptr4++;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr5));
				Block_23:
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr5));
				IL_2B6:
				this.bufPos = (int)((long)(ptr7 - ptr3));
			}
			return -1;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0001EE84 File Offset: 0x0001D084
		protected async Task WriteCommentOrPiAsync(string text, int stopChar)
		{
			if (text.Length == 0)
			{
				if (this.bufPos >= this.bufLen)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			else
			{
				int writeLen = 0;
				int curIndex = 0;
				int leftCount = text.Length;
				bool needWriteNewLine = false;
				do
				{
					writeLen = this.WriteCommentOrPiNoFlush(text, curIndex, leftCount, stopChar, out needWriteNewLine);
					curIndex += writeLen;
					leftCount -= writeLen;
					if (needWriteNewLine)
					{
						await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
						curIndex++;
						leftCount--;
					}
					else if (writeLen >= 0)
					{
						await this.FlushBufferAsync().ConfigureAwait(false);
					}
				}
				while (writeLen >= 0 || needWriteNewLine);
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0001EEDC File Offset: 0x0001D0DC
		[SecuritySafeCritical]
		protected unsafe int WriteCDataSectionNoFlush(string text, int index, int count, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			if (count == 0)
			{
				return -1;
			}
			char* ptr = text;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			char* ptr2 = ptr + index;
			fixed (char* ptr3 = this.bufChars)
			{
				char* ptr4 = ptr2;
				char* ptr5 = ptr2 + count;
				char* ptr6 = ptr4;
				char* ptr7 = ptr3 + this.bufPos;
				int num = 0;
				for (;;)
				{
					char* ptr8 = ptr7 + (long)(ptr5 - ptr4) * 2L / 2L;
					if (ptr8 != ptr3 + this.bufLen)
					{
						ptr8 = ptr3 + this.bufLen;
					}
					while (ptr7 < ptr8 && (this.xmlCharType.charProperties[num = (int)(*ptr4)] & 128) != 0 && num != 93)
					{
						*ptr7 = (char)num;
						ptr7++;
						ptr4++;
					}
					if (ptr4 >= ptr5)
					{
						goto IL_29D;
					}
					if (ptr7 >= ptr8)
					{
						break;
					}
					if (num <= 39)
					{
						switch (num)
						{
						case 9:
							goto IL_222;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_21;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_292;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_19;
							}
							*ptr7 = (char)num;
							ptr7++;
							goto IL_292;
						default:
							if (num == 34 || num - 38 <= 1)
							{
								goto IL_222;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_222;
						}
						if (num == 62)
						{
							if (this.hadDoubleBracket && ptr7[-1] == ']')
							{
								ptr7 = XmlEncodedRawTextWriter.RawEndCData(ptr7);
								ptr7 = XmlEncodedRawTextWriter.RawStartCData(ptr7);
							}
							*ptr7 = '>';
							ptr7++;
							goto IL_292;
						}
						if (num == 93)
						{
							if (ptr7[-1] == ']')
							{
								this.hadDoubleBracket = true;
							}
							else
							{
								this.hadDoubleBracket = false;
							}
							*ptr7 = ']';
							ptr7++;
							goto IL_292;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlEncodedRawTextWriter.EncodeSurrogate(ptr4, ptr5, ptr7);
						ptr4 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr4++;
						continue;
					}
					*ptr7 = (char)num;
					ptr7++;
					ptr4++;
					continue;
					IL_292:
					ptr4++;
					continue;
					IL_222:
					*ptr7 = (char)num;
					ptr7++;
					goto IL_292;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				return (int)((long)(ptr4 - ptr6));
				Block_19:
				if (ptr4[1] == '\n')
				{
					ptr4++;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr6));
				Block_21:
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr6));
				IL_29D:
				this.bufPos = (int)((long)(ptr7 - ptr3));
			}
			return -1;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0001F19C File Offset: 0x0001D39C
		protected async Task WriteCDataSectionAsync(string text)
		{
			if (text.Length == 0)
			{
				if (this.bufPos >= this.bufLen)
				{
					await this.FlushBufferAsync().ConfigureAwait(false);
				}
			}
			else
			{
				int writeLen = 0;
				int curIndex = 0;
				int leftCount = text.Length;
				bool needWriteNewLine = false;
				do
				{
					writeLen = this.WriteCDataSectionNoFlush(text, curIndex, leftCount, out needWriteNewLine);
					curIndex += writeLen;
					leftCount -= writeLen;
					if (needWriteNewLine)
					{
						await this.RawTextAsync(this.newLineChars).ConfigureAwait(false);
						curIndex++;
						leftCount--;
					}
					else if (writeLen >= 0)
					{
						await this.FlushBufferAsync().ConfigureAwait(false);
					}
				}
				while (writeLen >= 0 || needWriteNewLine);
			}
		}

		// Token: 0x040002F7 RID: 759
		private readonly bool useAsync;

		// Token: 0x040002F8 RID: 760
		protected byte[] bufBytes;

		// Token: 0x040002F9 RID: 761
		protected Stream stream;

		// Token: 0x040002FA RID: 762
		protected Encoding encoding;

		// Token: 0x040002FB RID: 763
		protected XmlCharType xmlCharType = XmlCharType.Instance;

		// Token: 0x040002FC RID: 764
		protected int bufPos = 1;

		// Token: 0x040002FD RID: 765
		protected int textPos = 1;

		// Token: 0x040002FE RID: 766
		protected int contentPos;

		// Token: 0x040002FF RID: 767
		protected int cdataPos;

		// Token: 0x04000300 RID: 768
		protected int attrEndPos;

		// Token: 0x04000301 RID: 769
		protected int bufLen = 6144;

		// Token: 0x04000302 RID: 770
		protected bool writeToNull;

		// Token: 0x04000303 RID: 771
		protected bool hadDoubleBracket;

		// Token: 0x04000304 RID: 772
		protected bool inAttributeValue;

		// Token: 0x04000305 RID: 773
		protected int bufBytesUsed;

		// Token: 0x04000306 RID: 774
		protected char[] bufChars;

		// Token: 0x04000307 RID: 775
		protected Encoder encoder;

		// Token: 0x04000308 RID: 776
		protected TextWriter writer;

		// Token: 0x04000309 RID: 777
		protected bool trackTextContent;

		// Token: 0x0400030A RID: 778
		protected bool inTextContent;

		// Token: 0x0400030B RID: 779
		private int lastMarkPos;

		// Token: 0x0400030C RID: 780
		private int[] textContentMarks;

		// Token: 0x0400030D RID: 781
		private CharEntityEncoderFallback charEntityFallback;

		// Token: 0x0400030E RID: 782
		protected NewLineHandling newLineHandling;

		// Token: 0x0400030F RID: 783
		protected bool closeOutput;

		// Token: 0x04000310 RID: 784
		protected bool omitXmlDeclaration;

		// Token: 0x04000311 RID: 785
		protected string newLineChars;

		// Token: 0x04000312 RID: 786
		protected bool checkCharacters;

		// Token: 0x04000313 RID: 787
		protected XmlStandalone standalone;

		// Token: 0x04000314 RID: 788
		protected XmlOutputMethod outputMethod;

		// Token: 0x04000315 RID: 789
		protected bool autoXmlDeclaration;

		// Token: 0x04000316 RID: 790
		protected bool mergeCDataSections;

		// Token: 0x04000317 RID: 791
		private const int BUFSIZE = 6144;

		// Token: 0x04000318 RID: 792
		private const int ASYNCBUFSIZE = 65536;

		// Token: 0x04000319 RID: 793
		private const int OVERFLOW = 32;

		// Token: 0x0400031A RID: 794
		private const int INIT_MARKS_COUNT = 64;
	}
}
