using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020000A3 RID: 163
	internal class HtmlUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x00015400 File Offset: 0x00013600
		public HtmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00015411 File Offset: 0x00013611
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00015413 File Offset: 0x00013613
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00015418 File Offset: 0x00013618
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			base.RawText("<!DOCTYPE ");
			if (name == "HTML")
			{
				base.RawText("HTML");
			}
			else
			{
				base.RawText("html");
			}
			int bufPos;
			if (pubid != null)
			{
				base.RawText(" PUBLIC \"");
				base.RawText(pubid);
				if (sysid != null)
				{
					base.RawText("\" \"");
					base.RawText(sysid);
				}
				byte[] bufBytes = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes[bufPos] = 34;
			}
			else if (sysid != null)
			{
				base.RawText(" SYSTEM \"");
				base.RawText(sysid);
				byte[] bufBytes2 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes2[bufPos] = 34;
			}
			else
			{
				byte[] bufBytes3 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes3[bufPos] = 32;
			}
			if (subset != null)
			{
				byte[] bufBytes4 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes4[bufPos] = 91;
				base.RawText(subset);
				byte[] bufBytes5 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes5[bufPos] = 93;
			}
			byte[] bufBytes6 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes6[bufPos] = 62;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00015540 File Offset: 0x00013740
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.elementScope.Push((byte)this.currentElementProperties);
			if (ns.Length == 0)
			{
				this.currentElementProperties = (ElementProperties)HtmlUtf8RawTextWriter.elementPropertySearch.FindCaseInsensitiveString(localName);
				byte[] bufBytes = this.bufBytes;
				int bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes[bufPos] = 60;
				base.RawText(localName);
				this.attrEndPos = this.bufPos;
				return;
			}
			this.currentElementProperties = ElementProperties.HAS_NS;
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x000155BC File Offset: 0x000137BC
		internal override void StartElementContent()
		{
			byte[] bufBytes = this.bufBytes;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes[bufPos] = 62;
			this.contentPos = this.bufPos;
			if ((this.currentElementProperties & ElementProperties.HEAD) != ElementProperties.DEFAULT)
			{
				this.WriteMetaElement();
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00015600 File Offset: 0x00013800
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if ((this.currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					byte[] bufBytes = this.bufBytes;
					int bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes[bufPos] = 60;
					byte[] bufBytes2 = this.bufBytes;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes2[bufPos] = 47;
					base.RawText(localName);
					byte[] bufBytes3 = this.bufBytes;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteEndElement(prefix, localName, ns);
			}
			this.currentElementProperties = (ElementProperties)this.elementScope.Pop();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00015690 File Offset: 0x00013890
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if ((this.currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					byte[] bufBytes = this.bufBytes;
					int bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes[bufPos] = 60;
					byte[] bufBytes2 = this.bufBytes;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes2[bufPos] = 47;
					base.RawText(localName);
					byte[] bufBytes3 = this.bufBytes;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteFullEndElement(prefix, localName, ns);
			}
			this.currentElementProperties = (ElementProperties)this.elementScope.Pop();
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00015720 File Offset: 0x00013920
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				int bufPos;
				if (this.attrEndPos == this.bufPos)
				{
					byte[] bufBytes = this.bufBytes;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufBytes[bufPos] = 32;
				}
				base.RawText(localName);
				if ((this.currentElementProperties & (ElementProperties)7U) != ElementProperties.DEFAULT)
				{
					this.currentAttributeProperties = (AttributeProperties)((ElementProperties)HtmlUtf8RawTextWriter.attributePropertySearch.FindCaseInsensitiveString(localName) & this.currentElementProperties);
					if ((this.currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
					{
						this.inAttributeValue = true;
						return;
					}
				}
				else
				{
					this.currentAttributeProperties = AttributeProperties.DEFAULT;
				}
				byte[] bufBytes2 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes2[bufPos] = 61;
				byte[] bufBytes3 = this.bufBytes;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes3[bufPos] = 34;
			}
			else
			{
				base.WriteStartAttribute(prefix, localName, ns);
				this.currentAttributeProperties = AttributeProperties.DEFAULT;
			}
			this.inAttributeValue = true;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x000157F0 File Offset: 0x000139F0
		public override void WriteEndAttribute()
		{
			if ((this.currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
			{
				this.attrEndPos = this.bufPos;
			}
			else
			{
				if (this.endsWithAmpersand)
				{
					this.OutputRestAmps();
					this.endsWithAmpersand = false;
				}
				byte[] bufBytes = this.bufBytes;
				int bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufBytes[bufPos] = 34;
			}
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00015858 File Offset: 0x00013A58
		public override void WriteProcessingInstruction(string target, string text)
		{
			byte[] bufBytes = this.bufBytes;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes[bufPos] = 60;
			byte[] bufBytes2 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes2[bufPos] = 63;
			base.RawText(target);
			byte[] bufBytes3 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes3[bufPos] = 32;
			base.WriteCommentOrPi(text, 63);
			byte[] bufBytes4 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes4[bufPos] = 62;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000158F4 File Offset: 0x00013AF4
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
					this.WriteHtmlAttributeTextBlock(ptr, pSrcEnd);
				}
				else
				{
					this.WriteHtmlElementTextBlock(ptr, pSrcEnd);
				}
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00015939 File Offset: 0x00013B39
		public override void WriteEntityRef(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001594A File Offset: 0x00013B4A
		public override void WriteCharEntity(char ch)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001595B File Offset: 0x00013B5B
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001596C File Offset: 0x00013B6C
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			fixed (char* ptr = &buffer[index])
			{
				if (this.inAttributeValue)
				{
					base.WriteAttributeTextBlock(ptr, ptr + count);
				}
				else
				{
					base.WriteElementTextBlock(ptr, ptr + count);
				}
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000159AC File Offset: 0x00013BAC
		private void Init(XmlWriterSettings settings)
		{
			if (HtmlUtf8RawTextWriter.elementPropertySearch == null)
			{
				HtmlUtf8RawTextWriter.attributePropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlAttributes);
				HtmlUtf8RawTextWriter.elementPropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlElements);
			}
			this.elementScope = new ByteStack(10);
			this.uriEscapingBuffer = new byte[5];
			this.currentElementProperties = ElementProperties.DEFAULT;
			this.mediaType = settings.MediaType;
			this.doNotEscapeUriAttributes = settings.DoNotEscapeUriAttributes;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00015A18 File Offset: 0x00013C18
		protected void WriteMetaElement()
		{
			base.RawText("<META http-equiv=\"Content-Type\"");
			if (this.mediaType == null)
			{
				this.mediaType = "text/html";
			}
			base.RawText(" content=\"");
			base.RawText(this.mediaType);
			base.RawText("; charset=");
			base.RawText(this.encoding.WebName);
			base.RawText("\">");
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00015A81 File Offset: 0x00013C81
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this.currentElementProperties & ElementProperties.NO_ENTITIES) != ElementProperties.DEFAULT)
			{
				base.RawText(pSrc, pSrcEnd);
				return;
			}
			base.WriteElementTextBlock(pSrc, pSrcEnd);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00015AA0 File Offset: 0x00013CA0
		protected unsafe void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this.currentAttributeProperties & (AttributeProperties)7U) != AttributeProperties.DEFAULT)
			{
				if ((this.currentAttributeProperties & AttributeProperties.BOOLEAN) != AttributeProperties.DEFAULT)
				{
					return;
				}
				if ((this.currentAttributeProperties & (AttributeProperties)5U) != AttributeProperties.DEFAULT && !this.doNotEscapeUriAttributes)
				{
					this.WriteUriAttributeText(pSrc, pSrcEnd);
					return;
				}
				this.WriteHtmlAttributeText(pSrc, pSrcEnd);
				return;
			}
			else
			{
				if ((this.currentElementProperties & ElementProperties.HAS_NS) != ElementProperties.DEFAULT)
				{
					base.WriteAttributeTextBlock(pSrc, pSrcEnd);
					return;
				}
				this.WriteHtmlAttributeText(pSrc, pSrcEnd);
				return;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00015B08 File Offset: 0x00013D08
		private unsafe void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd)
		{
			if (this.endsWithAmpersand)
			{
				if ((long)(pSrcEnd - pSrc) > 0L && *pSrc != '{')
				{
					this.OutputRestAmps();
				}
				this.endsWithAmpersand = false;
			}
			fixed (byte* bufBytes = this.bufBytes)
			{
				byte* ptr = bufBytes + this.bufPos;
				char c = '\0';
				for (;;)
				{
					byte* ptr2 = ptr + (long)(pSrcEnd - pSrc);
					if (ptr2 != bufBytes + this.bufLen)
					{
						ptr2 = bufBytes + this.bufLen;
					}
					while (ptr < ptr2 && (this.xmlCharType.charProperties[c = *pSrc] & 128) != 0 && c <= '\u007f')
					{
						*(ptr++) = (byte)c;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						break;
					}
					if (ptr < ptr2)
					{
						if (c <= '&')
						{
							switch (c)
							{
							case '\t':
								goto IL_13B;
							case '\n':
								ptr = XmlUtf8RawTextWriter.LineFeedEntity(ptr);
								goto IL_167;
							case '\v':
							case '\f':
								break;
							case '\r':
								ptr = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr);
								goto IL_167;
							default:
								if (c == '"')
								{
									ptr = XmlUtf8RawTextWriter.QuoteEntity(ptr);
									goto IL_167;
								}
								if (c == '&')
								{
									if (pSrc + 1 == pSrcEnd)
									{
										this.endsWithAmpersand = true;
									}
									else if (pSrc[1] != '{')
									{
										ptr = XmlUtf8RawTextWriter.AmpEntity(ptr);
										goto IL_167;
									}
									*(ptr++) = (byte)c;
									goto IL_167;
								}
								break;
							}
						}
						else if (c == '\'' || c == '<' || c == '>')
						{
							goto IL_13B;
						}
						base.EncodeChar(ref pSrc, pSrcEnd, ref ptr);
						continue;
						IL_167:
						pSrc++;
						continue;
						IL_13B:
						*(ptr++) = (byte)c;
						goto IL_167;
					}
					this.bufPos = (int)((long)(ptr - bufBytes));
					this.FlushBuffer();
					ptr = bufBytes + 1;
				}
				this.bufPos = (int)((long)(ptr - bufBytes));
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00015C98 File Offset: 0x00013E98
		private unsafe void WriteUriAttributeText(char* pSrc, char* pSrcEnd)
		{
			if (this.endsWithAmpersand)
			{
				if ((long)(pSrcEnd - pSrc) > 0L && *pSrc != '{')
				{
					this.OutputRestAmps();
				}
				this.endsWithAmpersand = false;
			}
			fixed (byte* bufBytes = this.bufBytes)
			{
				byte* ptr = bufBytes + this.bufPos;
				char c = '\0';
				for (;;)
				{
					byte* ptr2 = ptr + (long)(pSrcEnd - pSrc);
					if (ptr2 != bufBytes + this.bufLen)
					{
						ptr2 = bufBytes + this.bufLen;
					}
					while (ptr < ptr2 && (this.xmlCharType.charProperties[c = *pSrc] & 128) != 0 && c < '\u0080')
					{
						*(ptr++) = (byte)c;
						pSrc++;
					}
					if (pSrc >= pSrcEnd)
					{
						break;
					}
					if (ptr < ptr2)
					{
						if (c <= '&')
						{
							switch (c)
							{
							case '\t':
								goto IL_147;
							case '\n':
								ptr = XmlUtf8RawTextWriter.LineFeedEntity(ptr);
								goto IL_1EC;
							case '\v':
							case '\f':
								break;
							case '\r':
								ptr = XmlUtf8RawTextWriter.CarriageReturnEntity(ptr);
								goto IL_1EC;
							default:
								if (c == '"')
								{
									ptr = XmlUtf8RawTextWriter.QuoteEntity(ptr);
									goto IL_1EC;
								}
								if (c == '&')
								{
									if (pSrc + 1 == pSrcEnd)
									{
										this.endsWithAmpersand = true;
									}
									else if (pSrc[1] != '{')
									{
										ptr = XmlUtf8RawTextWriter.AmpEntity(ptr);
										goto IL_1EC;
									}
									*(ptr++) = (byte)c;
									goto IL_1EC;
								}
								break;
							}
						}
						else if (c == '\'' || c == '<' || c == '>')
						{
							goto IL_147;
						}
						fixed (byte* ptr3 = this.uriEscapingBuffer)
						{
							byte* ptr4 = ptr3;
							byte* ptr5 = ptr4;
							XmlUtf8RawTextWriter.CharToUTF8(ref pSrc, pSrcEnd, ref ptr5);
							while (ptr4 < ptr5)
							{
								*(ptr++) = 37;
								*(ptr++) = (byte)"0123456789ABCDEF"[*ptr4 >> 4];
								*(ptr++) = (byte)"0123456789ABCDEF"[(int)(*ptr4 & 15)];
								ptr4++;
							}
						}
						continue;
						IL_1EC:
						pSrc++;
						continue;
						IL_147:
						*(ptr++) = (byte)c;
						goto IL_1EC;
					}
					this.bufPos = (int)((long)(ptr - bufBytes));
					this.FlushBuffer();
					ptr = bufBytes + 1;
				}
				this.bufPos = (int)((long)(ptr - bufBytes));
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00015EAC File Offset: 0x000140AC
		private void OutputRestAmps()
		{
			byte[] bufBytes = this.bufBytes;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes[bufPos] = 97;
			byte[] bufBytes2 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes2[bufPos] = 109;
			byte[] bufBytes3 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes3[bufPos] = 112;
			byte[] bufBytes4 = this.bufBytes;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufBytes4[bufPos] = 59;
		}

		// Token: 0x0400026E RID: 622
		protected ByteStack elementScope;

		// Token: 0x0400026F RID: 623
		protected ElementProperties currentElementProperties;

		// Token: 0x04000270 RID: 624
		private AttributeProperties currentAttributeProperties;

		// Token: 0x04000271 RID: 625
		private bool endsWithAmpersand;

		// Token: 0x04000272 RID: 626
		private byte[] uriEscapingBuffer;

		// Token: 0x04000273 RID: 627
		private string mediaType;

		// Token: 0x04000274 RID: 628
		private bool doNotEscapeUriAttributes;

		// Token: 0x04000275 RID: 629
		protected static TernaryTreeReadOnly elementPropertySearch;

		// Token: 0x04000276 RID: 630
		protected static TernaryTreeReadOnly attributePropertySearch;

		// Token: 0x04000277 RID: 631
		private const int StackIncrement = 10;
	}
}
