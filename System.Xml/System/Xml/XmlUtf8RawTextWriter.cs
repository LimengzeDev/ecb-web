using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000DD RID: 221
	internal class XmlUtf8RawTextWriter : XmlRawWriter
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x000369AC File Offset: 0x00034BAC
		protected XmlUtf8RawTextWriter(XmlWriterSettings settings)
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

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00036A74 File Offset: 0x00034C74
		public XmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) : this(settings)
		{
			this.stream = stream;
			this.encoding = settings.Encoding;
			if (settings.Async)
			{
				this.bufLen = 65536;
			}
			this.bufBytes = new byte[this.bufLen + 32];
			if (!stream.CanSeek || stream.Position == 0L)
			{
				byte[] preamble = this.encoding.GetPreamble();
				if (preamble.Length != 0)
				{
					Buffer.BlockCopy(preamble, 0, this.bufBytes, 1, preamble.Length);
					this.bufPos += preamble.Length;
					this.textPos += preamble.Length;
				}
			}
			if (settings.AutoXmlDeclaration)
			{
				this.WriteXmlDeclaration(this.standalone);
				this.autoXmlDeclaration = true;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00036B30 File Offset: 0x00034D30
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

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00036BC0 File Offset: 0x00034DC0
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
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

		// Token: 0x06000CEA RID: 3306 RVA: 0x00036C46 File Offset: 0x00034E46
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				this.WriteProcessingInstruction("xml", xmldecl);
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00036C64 File Offset: 0x00034E64
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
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
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 34;
			}
			else if (sysid != null)
			{
				this.RawText(" SYSTEM \"");
				this.RawText(sysid);
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			else
			{
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
			}
			if (subset != null)
			{
				byte[] array4 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 91;
				this.RawText(subset);
				byte[] array5 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 93;
			}
			byte[] array6 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 62;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00036D70 File Offset: 0x00034F70
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 58;
			}
			this.RawText(localName);
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00036DD8 File Offset: 0x00034FD8
		internal override void StartElementContent()
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 62;
			this.contentPos = this.bufPos;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00036E0C File Offset: 0x0003500C
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			int num;
			if (this.contentPos != this.bufPos)
			{
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 47;
				if (prefix != null && prefix.Length != 0)
				{
					this.RawText(prefix);
					byte[] array3 = this.bufBytes;
					num = this.bufPos;
					this.bufPos = num + 1;
					array3[num] = 58;
				}
				this.RawText(localName);
				byte[] array4 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 62;
				return;
			}
			this.bufPos--;
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 32;
			byte[] array6 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 47;
			byte[] array7 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00036F08 File Offset: 0x00035108
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				this.RawText(prefix);
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 58;
			}
			this.RawText(localName);
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 62;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00036F98 File Offset: 0x00035198
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			int num;
			if (this.attrEndPos == this.bufPos)
			{
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
			}
			if (prefix != null && prefix.Length > 0)
			{
				this.RawText(prefix);
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 58;
			}
			this.RawText(localName);
			byte[] array3 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 61;
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 34;
			this.inAttributeValue = true;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003703C File Offset: 0x0003523C
		public override void WriteEndAttribute()
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00037076 File Offset: 0x00035276
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(namespaceName);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0003708C File Offset: 0x0003528C
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00037090 File Offset: 0x00035290
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			if (prefix.Length == 0)
			{
				this.RawText(" xmlns=\"");
			}
			else
			{
				this.RawText(" xmlns:");
				this.RawText(prefix);
				byte[] array = this.bufBytes;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 61;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			this.inAttributeValue = true;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00037100 File Offset: 0x00035300
		internal override void WriteEndNamespaceDeclaration()
		{
			this.inAttributeValue = false;
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003713C File Offset: 0x0003533C
		public override void WriteCData(string text)
		{
			int num;
			if (this.mergeCDataSections && this.bufPos == this.cdataPos)
			{
				this.bufPos -= 3;
			}
			else
			{
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 33;
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 91;
				byte[] array4 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 67;
				byte[] array5 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 68;
				byte[] array6 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array6[num] = 65;
				byte[] array7 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array7[num] = 84;
				byte[] array8 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array8[num] = 65;
				byte[] array9 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array9[num] = 91;
			}
			this.WriteCDataSection(text);
			byte[] array10 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array10[num] = 93;
			byte[] array11 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array11[num] = 93;
			byte[] array12 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array12[num] = 62;
			this.textPos = this.bufPos;
			this.cdataPos = this.bufPos;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000372CC File Offset: 0x000354CC
		public override void WriteComment(string text)
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 33;
			byte[] array3 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 45;
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 45;
			this.WriteCommentOrPi(text, 45);
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 45;
			byte[] array6 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 45;
			byte[] array7 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00037398 File Offset: 0x00035598
		public override void WriteProcessingInstruction(string name, string text)
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 63;
			this.RawText(name);
			if (text.Length > 0)
			{
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
				this.WriteCommentOrPi(text, 63);
			}
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 63;
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 62;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00037440 File Offset: 0x00035640
		public override void WriteEntityRef(string name)
		{
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			this.RawText(name);
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000374A8 File Offset: 0x000356A8
		public override void WriteCharEntity(char ch)
		{
			int num = (int)ch;
			string s = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this.checkCharacters && !this.xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			byte[] array = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 35;
			byte[] array3 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 120;
			this.RawText(s);
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00037578 File Offset: 0x00035778
		public unsafe override void WriteWhitespace(string ws)
		{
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

		// Token: 0x06000CFC RID: 3324 RVA: 0x000375C0 File Offset: 0x000357C0
		public unsafe override void WriteString(string text)
		{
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

		// Token: 0x06000CFD RID: 3325 RVA: 0x00037608 File Offset: 0x00035808
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			byte[] array = this.bufBytes;
			int num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array[num2] = 38;
			byte[] array2 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array2[num2] = 35;
			byte[] array3 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array3[num2] = 120;
			this.RawText(num.ToString("X", NumberFormatInfo.InvariantInfo));
			byte[] array4 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array4[num2] = 59;
			this.textPos = this.bufPos;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x000376A8 File Offset: 0x000358A8
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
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

		// Token: 0x06000CFF RID: 3327 RVA: 0x000376E8 File Offset: 0x000358E8
		public unsafe override void WriteRaw(char[] buffer, int index, int count)
		{
			fixed (char* ptr = &buffer[index])
			{
				this.WriteRawWithCharChecking(ptr, ptr + count);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0003771C File Offset: 0x0003591C
		public unsafe override void WriteRaw(string data)
		{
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

		// Token: 0x06000D01 RID: 3329 RVA: 0x0003775C File Offset: 0x0003595C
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
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000377DC File Offset: 0x000359DC
		public override void Flush()
		{
			this.FlushBuffer();
			this.FlushEncoder();
			if (this.stream != null)
			{
				this.stream.Flush();
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00037800 File Offset: 0x00035A00
		protected virtual void FlushBuffer()
		{
			try
			{
				if (!this.writeToNull)
				{
					this.stream.Write(this.bufBytes, 1, this.bufPos - 1);
				}
			}
			catch
			{
				this.writeToNull = true;
				throw;
			}
			finally
			{
				this.bufBytes[0] = this.bufBytes[this.bufPos - 1];
				if (XmlUtf8RawTextWriter.IsSurrogateByte(this.bufBytes[0]))
				{
					this.bufBytes[1] = this.bufBytes[this.bufPos];
					this.bufBytes[2] = this.bufBytes[this.bufPos + 1];
					this.bufBytes[3] = this.bufBytes[this.bufPos + 2];
				}
				this.textPos = ((this.textPos == this.bufPos) ? 1 : 0);
				this.attrEndPos = ((this.attrEndPos == this.bufPos) ? 1 : 0);
				this.contentPos = 0;
				this.cdataPos = 0;
				this.bufPos = 1;
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003790C File Offset: 0x00035B0C
		private void FlushEncoder()
		{
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00037910 File Offset: 0x00035B10
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				byte* ptr2 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
					if (ptr3 != ptr + this.bufLen)
					{
						ptr3 = ptr + this.bufLen;
					}
					while (ptr2 < ptr3 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0 && num <= 127)
					{
						*ptr2 = (byte)num;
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
									*ptr2 = (byte)num;
									ptr2++;
									goto IL_1D1;
								}
								ptr2 = XmlUtf8RawTextWriter.TabEntity(ptr2);
								goto IL_1D1;
							case 10:
								if (this.newLineHandling == NewLineHandling.None)
								{
									*ptr2 = (byte)num;
									ptr2++;
									goto IL_1D1;
								}
								ptr2 = XmlUtf8RawTextWriter.LineFeedEntity(ptr2);
								goto IL_1D1;
							case 11:
							case 12:
								break;
							case 13:
								if (this.newLineHandling == NewLineHandling.None)
								{
									*ptr2 = (byte)num;
									ptr2++;
									goto IL_1D1;
								}
								ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
								goto IL_1D1;
							default:
								if (num == 34)
								{
									ptr2 = XmlUtf8RawTextWriter.QuoteEntity(ptr2);
									goto IL_1D1;
								}
								if (num == 38)
								{
									ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
									goto IL_1D1;
								}
								break;
							}
						}
						else
						{
							if (num == 39)
							{
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1D1;
							}
							if (num == 60)
							{
								ptr2 = XmlUtf8RawTextWriter.LtEntity(ptr2);
								goto IL_1D1;
							}
							if (num == 62)
							{
								ptr2 = XmlUtf8RawTextWriter.GtEntity(ptr2);
								goto IL_1D1;
							}
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
							pSrc += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr2 = this.InvalidXmlChar(num, ptr2, true);
							pSrc++;
							continue;
						}
						ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
						pSrc++;
						continue;
						IL_1D1:
						pSrc++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00037B0C File Offset: 0x00035D0C
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				byte* ptr2 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr3 = ptr2 + (long)(pSrcEnd - pSrc);
					if (ptr3 != ptr + this.bufLen)
					{
						ptr3 = ptr + this.bufLen;
					}
					while (ptr2 < ptr3 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0 && num <= 127)
					{
						*ptr2 = (byte)num;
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
								goto IL_10D;
							case 10:
								if (this.newLineHandling == NewLineHandling.Replace)
								{
									ptr2 = this.WriteNewLine(ptr2);
									goto IL_1D4;
								}
								*ptr2 = (byte)num;
								ptr2++;
								goto IL_1D4;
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
									goto IL_1D4;
								case NewLineHandling.Entitize:
									ptr2 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr2);
									goto IL_1D4;
								case NewLineHandling.None:
									*ptr2 = (byte)num;
									ptr2++;
									goto IL_1D4;
								default:
									goto IL_1D4;
								}
								break;
							default:
								if (num == 34)
								{
									goto IL_10D;
								}
								if (num == 38)
								{
									ptr2 = XmlUtf8RawTextWriter.AmpEntity(ptr2);
									goto IL_1D4;
								}
								break;
							}
						}
						else
						{
							if (num == 39)
							{
								goto IL_10D;
							}
							if (num == 60)
							{
								ptr2 = XmlUtf8RawTextWriter.LtEntity(ptr2);
								goto IL_1D4;
							}
							if (num == 62)
							{
								ptr2 = XmlUtf8RawTextWriter.GtEntity(ptr2);
								goto IL_1D4;
							}
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr2);
							pSrc += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr2 = this.InvalidXmlChar(num, ptr2, true);
							pSrc++;
							continue;
						}
						ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
						pSrc++;
						continue;
						IL_1D4:
						pSrc++;
						continue;
						IL_10D:
						*ptr2 = (byte)num;
						ptr2++;
						goto IL_1D4;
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

		// Token: 0x06000D07 RID: 3335 RVA: 0x00037D1C File Offset: 0x00035F1C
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

		// Token: 0x06000D08 RID: 3336 RVA: 0x00037D50 File Offset: 0x00035F50
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				byte* ptr2 = ptr + this.bufPos;
				char* ptr3 = pSrcBegin;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr2 + (long)(pSrcEnd - ptr3);
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr2 < ptr4 && (num = (int)(*ptr3)) <= 127)
					{
						ptr3++;
						*ptr2 = (byte)num;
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
						ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
						ptr3 += 2;
					}
					else if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, false);
						ptr3++;
					}
					else
					{
						ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
						ptr3++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00037E50 File Offset: 0x00036050
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				char* ptr2 = pSrcBegin;
				byte* ptr3 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr3 + (long)(pSrcEnd - ptr2);
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*ptr2)] & 64) != 0 && num <= 127)
					{
						*ptr3 = (byte)num;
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
								goto IL_DE;
							case 10:
								if (this.newLineHandling == NewLineHandling.Replace)
								{
									ptr3 = this.WriteNewLine(ptr3);
									goto IL_185;
								}
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_185;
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
									goto IL_185;
								}
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_185;
							default:
								if (num == 38)
								{
									goto IL_DE;
								}
								break;
							}
						}
						else if (num == 60 || num == 93)
						{
							goto IL_DE;
						}
						if (XmlCharType.IsSurrogate(num))
						{
							ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
							ptr2 += 2;
							continue;
						}
						if (num <= 127 || num >= 65534)
						{
							ptr3 = this.InvalidXmlChar(num, ptr3, false);
							ptr2++;
							continue;
						}
						ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
						ptr2++;
						continue;
						IL_185:
						ptr2++;
						continue;
						IL_DE:
						*ptr3 = (byte)num;
						ptr3++;
						goto IL_185;
					}
					this.bufPos = (int)((long)(ptr3 - ptr));
					this.FlushBuffer();
					ptr3 = ptr + 1;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00037FFC File Offset: 0x000361FC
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
				fixed (byte* ptr2 = this.bufBytes)
				{
					char* ptr3 = ptr;
					char* ptr4 = ptr + text.Length;
					byte* ptr5 = ptr2 + this.bufPos;
					int num = 0;
					for (;;)
					{
						byte* ptr6 = ptr5 + (long)(ptr4 - ptr3);
						if (ptr6 != ptr2 + this.bufLen)
						{
							ptr6 = ptr2 + this.bufLen;
						}
						while (ptr5 < ptr6 && (this.xmlCharType.charProperties[num = (int)(*ptr3)] & 64) != 0 && num != stopChar && num <= 127)
						{
							*ptr5 = (byte)num;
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
									goto IL_225;
								case 10:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_294;
									}
									*ptr5 = (byte)num;
									ptr5++;
									goto IL_294;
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
										goto IL_294;
									}
									*ptr5 = (byte)num;
									ptr5++;
									goto IL_294;
								default:
									if (num == 38)
									{
										goto IL_225;
									}
									if (num == 45)
									{
										*ptr5 = 45;
										ptr5++;
										if (num == stopChar && (ptr3 + 1 == ptr4 || ptr3[1] == '-'))
										{
											*ptr5 = 32;
											ptr5++;
											goto IL_294;
										}
										goto IL_294;
									}
									break;
								}
							}
							else
							{
								if (num == 60)
								{
									goto IL_225;
								}
								if (num != 63)
								{
									if (num == 93)
									{
										*ptr5 = 93;
										ptr5++;
										goto IL_294;
									}
								}
								else
								{
									*ptr5 = 63;
									ptr5++;
									if (num == stopChar && ptr3 + 1 < ptr4 && ptr3[1] == '>')
									{
										*ptr5 = 32;
										ptr5++;
										goto IL_294;
									}
									goto IL_294;
								}
							}
							if (XmlCharType.IsSurrogate(num))
							{
								ptr5 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, ptr4, ptr5);
								ptr3 += 2;
								continue;
							}
							if (num <= 127 || num >= 65534)
							{
								ptr5 = this.InvalidXmlChar(num, ptr5, false);
								ptr3++;
								continue;
							}
							ptr5 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr5);
							ptr3++;
							continue;
							IL_294:
							ptr3++;
							continue;
							IL_225:
							*ptr5 = (byte)num;
							ptr5++;
							goto IL_294;
						}
						this.bufPos = (int)((long)(ptr5 - ptr2));
						this.FlushBuffer();
						ptr5 = ptr2 + 1;
					}
					this.bufPos = (int)((long)(ptr5 - ptr2));
				}
			}
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x000382BC File Offset: 0x000364BC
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
				fixed (byte* ptr2 = this.bufBytes)
				{
					char* ptr3 = ptr;
					char* ptr4 = ptr + text.Length;
					byte* ptr5 = ptr2 + this.bufPos;
					int num = 0;
					for (;;)
					{
						byte* ptr6 = ptr5 + (long)(ptr4 - ptr3);
						if (ptr6 != ptr2 + this.bufLen)
						{
							ptr6 = ptr2 + this.bufLen;
						}
						while (ptr5 < ptr6 && (this.xmlCharType.charProperties[num = (int)(*ptr3)] & 128) != 0 && num != 93 && num <= 127)
						{
							*ptr5 = (byte)num;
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
									goto IL_209;
								case 10:
									if (this.newLineHandling == NewLineHandling.Replace)
									{
										ptr5 = this.WriteNewLine(ptr5);
										goto IL_278;
									}
									*ptr5 = (byte)num;
									ptr5++;
									goto IL_278;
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
										goto IL_278;
									}
									*ptr5 = (byte)num;
									ptr5++;
									goto IL_278;
								default:
									if (num == 34 || num - 38 <= 1)
									{
										goto IL_209;
									}
									break;
								}
							}
							else
							{
								if (num == 60)
								{
									goto IL_209;
								}
								if (num == 62)
								{
									if (this.hadDoubleBracket && ptr5[-1] == 93)
									{
										ptr5 = XmlUtf8RawTextWriter.RawEndCData(ptr5);
										ptr5 = XmlUtf8RawTextWriter.RawStartCData(ptr5);
									}
									*ptr5 = 62;
									ptr5++;
									goto IL_278;
								}
								if (num == 93)
								{
									if (ptr5[-1] == 93)
									{
										this.hadDoubleBracket = true;
									}
									else
									{
										this.hadDoubleBracket = false;
									}
									*ptr5 = 93;
									ptr5++;
									goto IL_278;
								}
							}
							if (XmlCharType.IsSurrogate(num))
							{
								ptr5 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, ptr4, ptr5);
								ptr3 += 2;
								continue;
							}
							if (num <= 127 || num >= 65534)
							{
								ptr5 = this.InvalidXmlChar(num, ptr5, false);
								ptr3++;
								continue;
							}
							ptr5 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr5);
							ptr3++;
							continue;
							IL_278:
							ptr3++;
							continue;
							IL_209:
							*ptr5 = (byte)num;
							ptr5++;
							goto IL_278;
						}
						this.bufPos = (int)((long)(ptr5 - ptr2));
						this.FlushBuffer();
						ptr5 = ptr2 + 1;
					}
					this.bufPos = (int)((long)(ptr5 - ptr2));
				}
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00038560 File Offset: 0x00036760
		private static bool IsSurrogateByte(byte b)
		{
			return (b & 248) == 240;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00038570 File Offset: 0x00036770
		private unsafe static byte* EncodeSurrogate(char* pSrc, char* pSrcEnd, byte* pDst)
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
				num = XmlCharType.CombineSurrogateChar(num2, num);
				*pDst = (byte)(240 | num >> 18);
				pDst[1] = (byte)(128 | (num >> 12 & 63));
				pDst[2] = (byte)(128 | (num >> 6 & 63));
				pDst[3] = (byte)(128 | (num & 63));
				pDst += 4;
				return pDst;
			}
			throw XmlConvert.CreateInvalidSurrogatePairException((char)num2, (char)num);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003861C File Offset: 0x0003681C
		private unsafe byte* InvalidXmlChar(int ch, byte* pDst, bool entitize)
		{
			if (this.checkCharacters)
			{
				throw XmlConvert.CreateInvalidCharException((char)ch, '\0');
			}
			if (entitize)
			{
				return XmlUtf8RawTextWriter.CharEntity(pDst, (char)ch);
			}
			if (ch < 128)
			{
				*pDst = (byte)ch;
				pDst++;
			}
			else
			{
				pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(ch, pDst);
			}
			return pDst;
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00038658 File Offset: 0x00036858
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
			int num = (int)(*pSrc);
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			if (num <= 127 || num >= 65534)
			{
				pDst = this.InvalidXmlChar(num, pDst, false);
				pSrc += 2;
				return;
			}
			pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, pDst);
			pSrc += 2;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x000386B8 File Offset: 0x000368B8
		internal unsafe static byte* EncodeMultibyteUTF8(int ch, byte* pDst)
		{
			if (ch < 2048)
			{
				*pDst = (byte)(-64 | ch >> 6);
			}
			else
			{
				*pDst = (byte)(-32 | ch >> 12);
				pDst++;
				*pDst = (byte)(-128 | (ch >> 6 & 63));
			}
			pDst++;
			*pDst = (byte)(128 | (ch & 63));
			return pDst + 1;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00038708 File Offset: 0x00036908
		internal unsafe static void CharToUTF8(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
			int num = (int)(*pSrc);
			if (num <= 127)
			{
				*pDst = (byte)num;
				pDst++;
				pSrc += 2;
				return;
			}
			if (XmlCharType.IsSurrogate(num))
			{
				pDst = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, pDst);
				pSrc += (IntPtr)2 * 2;
				return;
			}
			pDst = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, pDst);
			pSrc += 2;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00038760 File Offset: 0x00036960
		protected unsafe byte* WriteNewLine(byte* pDst)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				this.bufPos = (int)((long)(pDst - ptr));
				this.RawText(this.newLineChars);
				return ptr + this.bufPos;
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x000387AC File Offset: 0x000369AC
		protected unsafe static byte* LtEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 108;
			pDst[2] = 116;
			pDst[3] = 59;
			return pDst + 4;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x000387C7 File Offset: 0x000369C7
		protected unsafe static byte* GtEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 103;
			pDst[2] = 116;
			pDst[3] = 59;
			return pDst + 4;
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000387E2 File Offset: 0x000369E2
		protected unsafe static byte* AmpEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 97;
			pDst[2] = 109;
			pDst[3] = 112;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00038803 File Offset: 0x00036A03
		protected unsafe static byte* QuoteEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 113;
			pDst[2] = 117;
			pDst[3] = 111;
			pDst[4] = 116;
			pDst[5] = 59;
			return pDst + 6;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0003882A File Offset: 0x00036A2A
		protected unsafe static byte* TabEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 57;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0003884B File Offset: 0x00036A4B
		protected unsafe static byte* LineFeedEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 65;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0003886C File Offset: 0x00036A6C
		protected unsafe static byte* CarriageReturnEntity(byte* pDst)
		{
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst[3] = 68;
			pDst[4] = 59;
			return pDst + 5;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00038890 File Offset: 0x00036A90
		private unsafe static byte* CharEntity(byte* pDst, char ch)
		{
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			*pDst = 38;
			pDst[1] = 35;
			pDst[2] = 120;
			pDst += 3;
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = ptr;
				while ((*(pDst++) = (byte)(*(ptr2++))) != 0)
				{
				}
			}
			pDst[-1] = 59;
			return pDst;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x000388F9 File Offset: 0x00036AF9
		protected unsafe static byte* RawStartCData(byte* pDst)
		{
			*pDst = 60;
			pDst[1] = 33;
			pDst[2] = 91;
			pDst[3] = 67;
			pDst[4] = 68;
			pDst[5] = 65;
			pDst[6] = 84;
			pDst[7] = 65;
			pDst[8] = 91;
			return pDst + 9;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00038933 File Offset: 0x00036B33
		protected unsafe static byte* RawEndCData(byte* pDst)
		{
			*pDst = 93;
			pDst[1] = 93;
			pDst[2] = 62;
			return pDst + 3;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00038948 File Offset: 0x00036B48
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

		// Token: 0x06000D1E RID: 3358 RVA: 0x00038A9D File Offset: 0x00036C9D
		protected void CheckAsyncCall()
		{
			if (!this.useAsync)
			{
				throw new InvalidOperationException(Res.GetString("Xml_WriterAsyncNotSetException"));
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00038AB8 File Offset: 0x00036CB8
		internal override async Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			this.CheckAsyncCall();
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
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

		// Token: 0x06000D20 RID: 3360 RVA: 0x00038B05 File Offset: 0x00036D05
		internal override Task WriteXmlDeclarationAsync(string xmldecl)
		{
			this.CheckAsyncCall();
			if (!this.omitXmlDeclaration && !this.autoXmlDeclaration)
			{
				return this.WriteProcessingInstructionAsync("xml", xmldecl);
			}
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00038B30 File Offset: 0x00036D30
		public override async Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsyncCall();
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
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 34;
			}
			else if (sysid != null)
			{
				await this.RawTextAsync(" SYSTEM \"").ConfigureAwait(false);
				await this.RawTextAsync(sysid).ConfigureAwait(false);
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			else
			{
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
			}
			if (subset != null)
			{
				byte[] array4 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 91;
				await this.RawTextAsync(subset).ConfigureAwait(false);
				byte[] array5 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 93;
			}
			byte[] array6 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 62;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00038B98 File Offset: 0x00036D98
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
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

		// Token: 0x06000D23 RID: 3363 RVA: 0x00038BFF File Offset: 0x00036DFF
		private void WriteStartElementAsync_SetAttEndPos()
		{
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00038C10 File Offset: 0x00036E10
		internal override Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			int num;
			if (this.contentPos == this.bufPos)
			{
				this.bufPos--;
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 47;
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 62;
				return AsyncHelper.DoneTask;
			}
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 60;
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix + ":" + localName + ">");
			}
			return this.RawTextAsync(localName + ">");
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00038CFC File Offset: 0x00036EFC
		internal override Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 47;
			if (prefix != null && prefix.Length != 0)
			{
				return this.RawTextAsync(prefix + ":" + localName + ">");
			}
			return this.RawTextAsync(localName + ">");
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00038D78 File Offset: 0x00036F78
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsyncCall();
			if (this.attrEndPos == this.bufPos)
			{
				byte[] array = this.bufBytes;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 32;
			}
			Task task;
			if (prefix != null && prefix.Length > 0)
			{
				task = this.RawTextAsync(prefix + ":" + localName + "=\"");
			}
			else
			{
				task = this.RawTextAsync(localName + "=\"");
			}
			return task.CallVoidFuncWhenFinish(new Action(this.WriteStartAttribute_SetInAttribute));
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00038DFD File Offset: 0x00036FFD
		private void WriteStartAttribute_SetInAttribute()
		{
			this.inAttributeValue = true;
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x00038E08 File Offset: 0x00037008
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00038E50 File Offset: 0x00037050
		internal override async Task WriteNamespaceDeclarationAsync(string prefix, string namespaceName)
		{
			this.CheckAsyncCall();
			await this.WriteStartNamespaceDeclarationAsync(prefix).ConfigureAwait(false);
			await this.WriteStringAsync(namespaceName).ConfigureAwait(false);
			await this.WriteEndNamespaceDeclarationAsync().ConfigureAwait(false);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00038EA8 File Offset: 0x000370A8
		internal override async Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			this.CheckAsyncCall();
			if (prefix.Length == 0)
			{
				await this.RawTextAsync(" xmlns=\"").ConfigureAwait(false);
			}
			else
			{
				await this.RawTextAsync(" xmlns:").ConfigureAwait(false);
				await this.RawTextAsync(prefix).ConfigureAwait(false);
				byte[] array = this.bufBytes;
				int num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 61;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 34;
			}
			this.inAttributeValue = true;
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00038EF8 File Offset: 0x000370F8
		internal override Task WriteEndNamespaceDeclarationAsync()
		{
			this.CheckAsyncCall();
			this.inAttributeValue = false;
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 34;
			this.attrEndPos = this.bufPos;
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00038F40 File Offset: 0x00037140
		public override async Task WriteCDataAsync(string text)
		{
			this.CheckAsyncCall();
			int num;
			if (this.mergeCDataSections && this.bufPos == this.cdataPos)
			{
				this.bufPos -= 3;
			}
			else
			{
				byte[] array = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array[num] = 60;
				byte[] array2 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array2[num] = 33;
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 91;
				byte[] array4 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array4[num] = 67;
				byte[] array5 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array5[num] = 68;
				byte[] array6 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array6[num] = 65;
				byte[] array7 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array7[num] = 84;
				byte[] array8 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array8[num] = 65;
				byte[] array9 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array9[num] = 91;
			}
			await this.WriteCDataSectionAsync(text).ConfigureAwait(false);
			byte[] array10 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array10[num] = 93;
			byte[] array11 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array11[num] = 93;
			byte[] array12 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array12[num] = 62;
			this.textPos = this.bufPos;
			this.cdataPos = this.bufPos;
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00038F90 File Offset: 0x00037190
		public override async Task WriteCommentAsync(string text)
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 33;
			byte[] array3 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 45;
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 45;
			await this.WriteCommentOrPiAsync(text, 45).ConfigureAwait(false);
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 45;
			byte[] array6 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array6[num] = 45;
			byte[] array7 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array7[num] = 62;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00038FE0 File Offset: 0x000371E0
		public override async Task WriteProcessingInstructionAsync(string name, string text)
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 60;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 63;
			await this.RawTextAsync(name).ConfigureAwait(false);
			if (text.Length > 0)
			{
				byte[] array3 = this.bufBytes;
				num = this.bufPos;
				this.bufPos = num + 1;
				array3[num] = 32;
				await this.WriteCommentOrPiAsync(text, 63).ConfigureAwait(false);
			}
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 63;
			byte[] array5 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array5[num] = 62;
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00039038 File Offset: 0x00037238
		public override async Task WriteEntityRefAsync(string name)
		{
			this.CheckAsyncCall();
			byte[] array = this.bufBytes;
			int num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			await this.RawTextAsync(name).ConfigureAwait(false);
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				await this.FlushBufferAsync().ConfigureAwait(false);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00039088 File Offset: 0x00037288
		public override async Task WriteCharEntityAsync(char ch)
		{
			this.CheckAsyncCall();
			int num = (int)ch;
			string text = num.ToString("X", NumberFormatInfo.InvariantInfo);
			if (this.checkCharacters && !this.xmlCharType.IsCharData(ch))
			{
				throw XmlConvert.CreateInvalidCharException(ch, '\0');
			}
			byte[] array = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array[num] = 38;
			byte[] array2 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array2[num] = 35;
			byte[] array3 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array3[num] = 120;
			await this.RawTextAsync(text).ConfigureAwait(false);
			byte[] array4 = this.bufBytes;
			num = this.bufPos;
			this.bufPos = num + 1;
			array4[num] = 59;
			if (this.bufPos > this.bufLen)
			{
				await this.FlushBufferAsync().ConfigureAwait(false);
			}
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x000390D5 File Offset: 0x000372D5
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsyncCall();
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(ws);
			}
			return this.WriteElementTextBlockAsync(ws);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x000390F4 File Offset: 0x000372F4
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsyncCall();
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(text);
			}
			return this.WriteElementTextBlockAsync(text);
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00039114 File Offset: 0x00037314
		public override async Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			this.CheckAsyncCall();
			int num = XmlCharType.CombineSurrogateChar((int)lowChar, (int)highChar);
			byte[] array = this.bufBytes;
			int num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array[num2] = 38;
			byte[] array2 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array2[num2] = 35;
			byte[] array3 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array3[num2] = 120;
			await this.RawTextAsync(num.ToString("X", NumberFormatInfo.InvariantInfo)).ConfigureAwait(false);
			byte[] array4 = this.bufBytes;
			num2 = this.bufPos;
			this.bufPos = num2 + 1;
			array4[num2] = 59;
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00039169 File Offset: 0x00037369
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			if (this.inAttributeValue)
			{
				return this.WriteAttributeTextBlockAsync(buffer, index, count);
			}
			return this.WriteElementTextBlockAsync(buffer, index, count);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0003918C File Offset: 0x0003738C
		public override async Task WriteRawAsync(char[] buffer, int index, int count)
		{
			this.CheckAsyncCall();
			await this.WriteRawWithCharCheckingAsync(buffer, index, count).ConfigureAwait(false);
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x000391EC File Offset: 0x000373EC
		public override async Task WriteRawAsync(string data)
		{
			this.CheckAsyncCall();
			await this.WriteRawWithCharCheckingAsync(data).ConfigureAwait(false);
			this.textPos = this.bufPos;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0003923C File Offset: 0x0003743C
		public override async Task FlushAsync()
		{
			this.CheckAsyncCall();
			await this.FlushBufferAsync().ConfigureAwait(false);
			await this.FlushEncoderAsync().ConfigureAwait(false);
			if (this.stream != null)
			{
				await this.stream.FlushAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00039284 File Offset: 0x00037484
		protected virtual async Task FlushBufferAsync()
		{
			try
			{
				if (!this.writeToNull)
				{
					await this.stream.WriteAsync(this.bufBytes, 1, this.bufPos - 1).ConfigureAwait(false);
				}
			}
			catch
			{
				this.writeToNull = true;
				throw;
			}
			finally
			{
				this.bufBytes[0] = this.bufBytes[this.bufPos - 1];
				if (XmlUtf8RawTextWriter.IsSurrogateByte(this.bufBytes[0]))
				{
					this.bufBytes[1] = this.bufBytes[this.bufPos];
					this.bufBytes[2] = this.bufBytes[this.bufPos + 1];
					this.bufBytes[3] = this.bufBytes[this.bufPos + 2];
				}
				this.textPos = ((this.textPos == this.bufPos) ? 1 : 0);
				this.attrEndPos = ((this.attrEndPos == this.bufPos) ? 1 : 0);
				this.contentPos = 0;
				this.cdataPos = 0;
				this.bufPos = 1;
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000392C9 File Offset: 0x000374C9
		private Task FlushEncoderAsync()
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000392D0 File Offset: 0x000374D0
		[SecuritySafeCritical]
		protected unsafe int WriteAttributeTextBlockNoFlush(char* pSrc, char* pSrcEnd)
		{
			char* ptr = pSrc;
			fixed (byte* ptr2 = this.bufBytes)
			{
				byte* ptr3 = ptr2 + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr3 + (long)(pSrcEnd - pSrc);
					if (ptr4 != ptr2 + this.bufLen)
					{
						ptr4 = ptr2 + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0 && num <= 127)
					{
						*ptr3 = (byte)num;
						ptr3++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						goto IL_1EC;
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
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_1E2;
							}
							ptr3 = XmlUtf8RawTextWriter.TabEntity(ptr3);
							goto IL_1E2;
						case 10:
							if (this.newLineHandling == NewLineHandling.None)
							{
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_1E2;
							}
							ptr3 = XmlUtf8RawTextWriter.LineFeedEntity(ptr3);
							goto IL_1E2;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.None)
							{
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_1E2;
							}
							ptr3 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr3);
							goto IL_1E2;
						default:
							if (num == 34)
							{
								ptr3 = XmlUtf8RawTextWriter.QuoteEntity(ptr3);
								goto IL_1E2;
							}
							if (num == 38)
							{
								ptr3 = XmlUtf8RawTextWriter.AmpEntity(ptr3);
								goto IL_1E2;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1E2;
						}
						if (num == 60)
						{
							ptr3 = XmlUtf8RawTextWriter.LtEntity(ptr3);
							goto IL_1E2;
						}
						if (num == 62)
						{
							ptr3 = XmlUtf8RawTextWriter.GtEntity(ptr3);
							goto IL_1E2;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, true);
						pSrc++;
						continue;
					}
					ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
					pSrc++;
					continue;
					IL_1E2:
					pSrc++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				return (int)((long)(pSrc - ptr));
				IL_1EC:
				this.bufPos = (int)((long)(ptr3 - ptr2));
			}
			return -1;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000394DC File Offset: 0x000376DC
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

		// Token: 0x06000D3C RID: 3388 RVA: 0x00039508 File Offset: 0x00037708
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

		// Token: 0x06000D3D RID: 3389 RVA: 0x00039540 File Offset: 0x00037740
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

		// Token: 0x06000D3E RID: 3390 RVA: 0x000395A0 File Offset: 0x000377A0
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

		// Token: 0x06000D3F RID: 3391 RVA: 0x000395E0 File Offset: 0x000377E0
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

		// Token: 0x06000D40 RID: 3392 RVA: 0x00039640 File Offset: 0x00037840
		[SecuritySafeCritical]
		protected unsafe int WriteElementTextBlockNoFlush(char* pSrc, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			char* ptr = pSrc;
			fixed (byte* ptr2 = this.bufBytes)
			{
				byte* ptr3 = ptr2 + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr3 + (long)(pSrcEnd - pSrc);
					if (ptr4 != ptr2 + this.bufLen)
					{
						ptr4 = ptr2 + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*pSrc)] & 128) != 0 && num <= 127)
					{
						*ptr3 = (byte)num;
						ptr3++;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						goto IL_20F;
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
							goto IL_118;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_14;
							}
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_205;
						case 11:
						case 12:
							break;
						case 13:
							switch (this.newLineHandling)
							{
							case NewLineHandling.Replace:
								goto IL_175;
							case NewLineHandling.Entitize:
								ptr3 = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr3);
								goto IL_205;
							case NewLineHandling.None:
								*ptr3 = (byte)num;
								ptr3++;
								goto IL_205;
							default:
								goto IL_205;
							}
							break;
						default:
							if (num == 34)
							{
								goto IL_118;
							}
							if (num == 38)
							{
								ptr3 = XmlUtf8RawTextWriter.AmpEntity(ptr3);
								goto IL_205;
							}
							break;
						}
					}
					else
					{
						if (num == 39)
						{
							goto IL_118;
						}
						if (num == 60)
						{
							ptr3 = XmlUtf8RawTextWriter.LtEntity(ptr3);
							goto IL_205;
						}
						if (num == 62)
						{
							ptr3 = XmlUtf8RawTextWriter.GtEntity(ptr3);
							goto IL_205;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(pSrc, pSrcEnd, ptr3);
						pSrc += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, true);
						pSrc++;
						continue;
					}
					ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
					pSrc++;
					continue;
					IL_205:
					pSrc++;
					continue;
					IL_118:
					*ptr3 = (byte)num;
					ptr3++;
					goto IL_205;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				return (int)((long)(pSrc - ptr));
				Block_14:
				this.bufPos = (int)((long)(ptr3 - ptr2));
				needWriteNewLine = true;
				return (int)((long)(pSrc - ptr));
				IL_175:
				if (pSrc[1] == '\n')
				{
					pSrc++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr2));
				needWriteNewLine = true;
				return (int)((long)(pSrc - ptr));
				IL_20F:
				this.bufPos = (int)((long)(ptr3 - ptr2));
				this.textPos = this.bufPos;
				this.contentPos = 0;
			}
			return -1;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00039884 File Offset: 0x00037A84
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

		// Token: 0x06000D42 RID: 3394 RVA: 0x000398C0 File Offset: 0x00037AC0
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

		// Token: 0x06000D43 RID: 3395 RVA: 0x00039908 File Offset: 0x00037B08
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

		// Token: 0x06000D44 RID: 3396 RVA: 0x00039968 File Offset: 0x00037B68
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

		// Token: 0x06000D45 RID: 3397 RVA: 0x000399B8 File Offset: 0x00037BB8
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

		// Token: 0x06000D46 RID: 3398 RVA: 0x00039A20 File Offset: 0x00037C20
		[SecuritySafeCritical]
		protected unsafe int RawTextNoFlush(char* pSrcBegin, char* pSrcEnd)
		{
			fixed (byte* ptr = this.bufBytes)
			{
				byte* ptr2 = ptr + this.bufPos;
				char* ptr3 = pSrcBegin;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr2 + (long)(pSrcEnd - ptr3);
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr2 < ptr4 && (num = (int)(*ptr3)) <= 127)
					{
						ptr3++;
						*ptr2 = (byte)num;
						ptr2++;
					}
					if (ptr3 >= pSrcEnd)
					{
						goto IL_ED;
					}
					if (ptr2 >= ptr4)
					{
						break;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr2 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr3, pSrcEnd, ptr2);
						ptr3 += 2;
					}
					else if (num <= 127 || num >= 65534)
					{
						ptr2 = this.InvalidXmlChar(num, ptr2, false);
						ptr3++;
					}
					else
					{
						ptr2 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr2);
						ptr3++;
					}
				}
				this.bufPos = (int)((long)(ptr2 - ptr));
				return (int)((long)(ptr3 - pSrcBegin));
				IL_ED:
				this.bufPos = (int)((long)(ptr2 - ptr));
			}
			return -1;
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00039B2C File Offset: 0x00037D2C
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

		// Token: 0x06000D48 RID: 3400 RVA: 0x00039B64 File Offset: 0x00037D64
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

		// Token: 0x06000D49 RID: 3401 RVA: 0x00039BA4 File Offset: 0x00037DA4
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

		// Token: 0x06000D4A RID: 3402 RVA: 0x00039C04 File Offset: 0x00037E04
		[SecuritySafeCritical]
		protected unsafe int WriteRawWithCharCheckingNoFlush(char* pSrcBegin, char* pSrcEnd, out bool needWriteNewLine)
		{
			needWriteNewLine = false;
			fixed (byte* ptr = this.bufBytes)
			{
				char* ptr2 = pSrcBegin;
				byte* ptr3 = ptr + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr4 = ptr3 + (long)(pSrcEnd - ptr2);
					if (ptr4 != ptr + this.bufLen)
					{
						ptr4 = ptr + this.bufLen;
					}
					while (ptr3 < ptr4 && (this.xmlCharType.charProperties[num = (int)(*ptr2)] & 64) != 0 && num <= 127)
					{
						*ptr3 = (byte)num;
						ptr3++;
						ptr2++;
					}
					if (ptr2 >= pSrcEnd)
					{
						goto IL_1CE;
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
							goto IL_EC;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_13;
							}
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1C5;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_11;
							}
							*ptr3 = (byte)num;
							ptr3++;
							goto IL_1C5;
						default:
							if (num == 38)
							{
								goto IL_EC;
							}
							break;
						}
					}
					else if (num == 60 || num == 93)
					{
						goto IL_EC;
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr3 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr2, pSrcEnd, ptr3);
						ptr2 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr3 = this.InvalidXmlChar(num, ptr3, false);
						ptr2++;
						continue;
					}
					ptr3 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr3);
					ptr2++;
					continue;
					IL_1C5:
					ptr2++;
					continue;
					IL_EC:
					*ptr3 = (byte)num;
					ptr3++;
					goto IL_1C5;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
				return (int)((long)(ptr2 - pSrcBegin));
				Block_11:
				if (ptr2[1] == '\n')
				{
					ptr2++;
				}
				this.bufPos = (int)((long)(ptr3 - ptr));
				needWriteNewLine = true;
				return (int)((long)(ptr2 - pSrcBegin));
				Block_13:
				this.bufPos = (int)((long)(ptr3 - ptr));
				needWriteNewLine = true;
				return (int)((long)(ptr2 - pSrcBegin));
				IL_1CE:
				this.bufPos = (int)((long)(ptr3 - ptr));
			}
			return -1;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00039DF4 File Offset: 0x00037FF4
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

		// Token: 0x06000D4C RID: 3404 RVA: 0x00039E28 File Offset: 0x00038028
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

		// Token: 0x06000D4D RID: 3405 RVA: 0x00039E68 File Offset: 0x00038068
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

		// Token: 0x06000D4E RID: 3406 RVA: 0x00039EC8 File Offset: 0x000380C8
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

		// Token: 0x06000D4F RID: 3407 RVA: 0x00039F18 File Offset: 0x00038118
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
			fixed (byte* ptr3 = this.bufBytes)
			{
				char* ptr4 = ptr2;
				char* ptr5 = ptr4;
				char* ptr6 = ptr2 + count;
				byte* ptr7 = ptr3 + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr8 = ptr7 + (long)(ptr6 - ptr4);
					if (ptr8 != ptr3 + this.bufLen)
					{
						ptr8 = ptr3 + this.bufLen;
					}
					while (ptr7 < ptr8 && (this.xmlCharType.charProperties[num = (int)(*ptr4)] & 64) != 0 && num != stopChar && num <= 127)
					{
						*ptr7 = (byte)num;
						ptr7++;
						ptr4++;
					}
					if (ptr4 >= ptr6)
					{
						goto IL_2AF;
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
							goto IL_235;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_24;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_2A4;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_22;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_2A4;
						default:
							if (num == 38)
							{
								goto IL_235;
							}
							if (num == 45)
							{
								*ptr7 = 45;
								ptr7++;
								if (num == stopChar && (ptr4 + 1 == ptr6 || ptr4[1] == '-'))
								{
									*ptr7 = 32;
									ptr7++;
									goto IL_2A4;
								}
								goto IL_2A4;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_235;
						}
						if (num != 63)
						{
							if (num == 93)
							{
								*ptr7 = 93;
								ptr7++;
								goto IL_2A4;
							}
						}
						else
						{
							*ptr7 = 63;
							ptr7++;
							if (num == stopChar && ptr4 + 1 < ptr6 && ptr4[1] == '>')
							{
								*ptr7 = 32;
								ptr7++;
								goto IL_2A4;
							}
							goto IL_2A4;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr4, ptr6, ptr7);
						ptr4 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr4++;
						continue;
					}
					ptr7 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr7);
					ptr4++;
					continue;
					IL_2A4:
					ptr4++;
					continue;
					IL_235:
					*ptr7 = (byte)num;
					ptr7++;
					goto IL_2A4;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				return (int)((long)(ptr4 - ptr5));
				Block_22:
				if (ptr4[1] == '\n')
				{
					ptr4++;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr5));
				Block_24:
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr5));
				IL_2AF:
				this.bufPos = (int)((long)(ptr7 - ptr3));
			}
			return -1;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0003A1E8 File Offset: 0x000383E8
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

		// Token: 0x06000D51 RID: 3409 RVA: 0x0003A240 File Offset: 0x00038440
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
			fixed (byte* ptr3 = this.bufBytes)
			{
				char* ptr4 = ptr2;
				char* ptr5 = ptr2 + count;
				char* ptr6 = ptr4;
				byte* ptr7 = ptr3 + this.bufPos;
				int num = 0;
				for (;;)
				{
					byte* ptr8 = ptr7 + (long)(ptr5 - ptr4);
					if (ptr8 != ptr3 + this.bufLen)
					{
						ptr8 = ptr3 + this.bufLen;
					}
					while (ptr7 < ptr8 && (this.xmlCharType.charProperties[num = (int)(*ptr4)] & 128) != 0 && num != 93 && num <= 127)
					{
						*ptr7 = (byte)num;
						ptr7++;
						ptr4++;
					}
					if (ptr4 >= ptr5)
					{
						goto IL_290;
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
							goto IL_216;
						case 10:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_22;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_285;
						case 11:
						case 12:
							break;
						case 13:
							if (this.newLineHandling == NewLineHandling.Replace)
							{
								goto Block_20;
							}
							*ptr7 = (byte)num;
							ptr7++;
							goto IL_285;
						default:
							if (num == 34 || num - 38 <= 1)
							{
								goto IL_216;
							}
							break;
						}
					}
					else
					{
						if (num == 60)
						{
							goto IL_216;
						}
						if (num == 62)
						{
							if (this.hadDoubleBracket && ptr7[-1] == 93)
							{
								ptr7 = XmlUtf8RawTextWriter.RawEndCData(ptr7);
								ptr7 = XmlUtf8RawTextWriter.RawStartCData(ptr7);
							}
							*ptr7 = 62;
							ptr7++;
							goto IL_285;
						}
						if (num == 93)
						{
							if (ptr7[-1] == 93)
							{
								this.hadDoubleBracket = true;
							}
							else
							{
								this.hadDoubleBracket = false;
							}
							*ptr7 = 93;
							ptr7++;
							goto IL_285;
						}
					}
					if (XmlCharType.IsSurrogate(num))
					{
						ptr7 = XmlUtf8RawTextWriter.EncodeSurrogate(ptr4, ptr5, ptr7);
						ptr4 += 2;
						continue;
					}
					if (num <= 127 || num >= 65534)
					{
						ptr7 = this.InvalidXmlChar(num, ptr7, false);
						ptr4++;
						continue;
					}
					ptr7 = XmlUtf8RawTextWriter.EncodeMultibyteUTF8(num, ptr7);
					ptr4++;
					continue;
					IL_285:
					ptr4++;
					continue;
					IL_216:
					*ptr7 = (byte)num;
					ptr7++;
					goto IL_285;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				return (int)((long)(ptr4 - ptr6));
				Block_20:
				if (ptr4[1] == '\n')
				{
					ptr4++;
				}
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr6));
				Block_22:
				this.bufPos = (int)((long)(ptr7 - ptr3));
				needWriteNewLine = true;
				return (int)((long)(ptr4 - ptr6));
				IL_290:
				this.bufPos = (int)((long)(ptr7 - ptr3));
			}
			return -1;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0003A4F0 File Offset: 0x000386F0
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

		// Token: 0x040003EC RID: 1004
		private readonly bool useAsync;

		// Token: 0x040003ED RID: 1005
		protected byte[] bufBytes;

		// Token: 0x040003EE RID: 1006
		protected Stream stream;

		// Token: 0x040003EF RID: 1007
		protected Encoding encoding;

		// Token: 0x040003F0 RID: 1008
		protected XmlCharType xmlCharType = XmlCharType.Instance;

		// Token: 0x040003F1 RID: 1009
		protected int bufPos = 1;

		// Token: 0x040003F2 RID: 1010
		protected int textPos = 1;

		// Token: 0x040003F3 RID: 1011
		protected int contentPos;

		// Token: 0x040003F4 RID: 1012
		protected int cdataPos;

		// Token: 0x040003F5 RID: 1013
		protected int attrEndPos;

		// Token: 0x040003F6 RID: 1014
		protected int bufLen = 6144;

		// Token: 0x040003F7 RID: 1015
		protected bool writeToNull;

		// Token: 0x040003F8 RID: 1016
		protected bool hadDoubleBracket;

		// Token: 0x040003F9 RID: 1017
		protected bool inAttributeValue;

		// Token: 0x040003FA RID: 1018
		protected NewLineHandling newLineHandling;

		// Token: 0x040003FB RID: 1019
		protected bool closeOutput;

		// Token: 0x040003FC RID: 1020
		protected bool omitXmlDeclaration;

		// Token: 0x040003FD RID: 1021
		protected string newLineChars;

		// Token: 0x040003FE RID: 1022
		protected bool checkCharacters;

		// Token: 0x040003FF RID: 1023
		protected XmlStandalone standalone;

		// Token: 0x04000400 RID: 1024
		protected XmlOutputMethod outputMethod;

		// Token: 0x04000401 RID: 1025
		protected bool autoXmlDeclaration;

		// Token: 0x04000402 RID: 1026
		protected bool mergeCDataSections;

		// Token: 0x04000403 RID: 1027
		private const int BUFSIZE = 6144;

		// Token: 0x04000404 RID: 1028
		private const int ASYNCBUFSIZE = 65536;

		// Token: 0x04000405 RID: 1029
		private const int OVERFLOW = 32;

		// Token: 0x04000406 RID: 1030
		private const int INIT_MARKS_COUNT = 64;
	}
}
