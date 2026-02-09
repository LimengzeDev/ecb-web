using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020000A0 RID: 160
	internal class HtmlEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x000144B8 File Offset: 0x000126B8
		public HtmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) : base(writer, settings)
		{
			this.Init(settings);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000144C9 File Offset: 0x000126C9
		public HtmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) : base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x000144DA File Offset: 0x000126DA
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000144DC File Offset: 0x000126DC
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000144E0 File Offset: 0x000126E0
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				base.ChangeTextContentMark(false);
			}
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
				char[] bufChars = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars[bufPos] = 34;
			}
			else if (sysid != null)
			{
				base.RawText(" SYSTEM \"");
				base.RawText(sysid);
				char[] bufChars2 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars2[bufPos] = 34;
			}
			else
			{
				char[] bufChars3 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars3[bufPos] = 32;
			}
			if (subset != null)
			{
				char[] bufChars4 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars4[bufPos] = 91;
				base.RawText(subset);
				char[] bufChars5 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars5[bufPos] = 93;
			}
			char[] bufChars6 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars6[bufPos] = 62;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00014620 File Offset: 0x00012820
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.elementScope.Push((byte)this.currentElementProperties);
			if (ns.Length == 0)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				this.currentElementProperties = (ElementProperties)HtmlEncodedRawTextWriter.elementPropertySearch.FindCaseInsensitiveString(localName);
				char[] bufChars = this.bufChars;
				int bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars[bufPos] = 60;
				base.RawText(localName);
				this.attrEndPos = this.bufPos;
				return;
			}
			this.currentElementProperties = ElementProperties.HAS_NS;
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x000146B4 File Offset: 0x000128B4
		internal override void StartElementContent()
		{
			char[] bufChars = this.bufChars;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars[bufPos] = 62;
			this.contentPos = this.bufPos;
			if ((this.currentElementProperties & ElementProperties.HEAD) != ElementProperties.DEFAULT)
			{
				this.WriteMetaElement();
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000146F8 File Offset: 0x000128F8
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				if ((this.currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					char[] bufChars = this.bufChars;
					int bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars[bufPos] = 60;
					char[] bufChars2 = this.bufChars;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars2[bufPos] = 47;
					base.RawText(localName);
					char[] bufChars3 = this.bufChars;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteEndElement(prefix, localName, ns);
			}
			this.currentElementProperties = (ElementProperties)this.elementScope.Pop();
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000147A0 File Offset: 0x000129A0
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				if ((this.currentElementProperties & ElementProperties.EMPTY) == ElementProperties.DEFAULT)
				{
					char[] bufChars = this.bufChars;
					int bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars[bufPos] = 60;
					char[] bufChars2 = this.bufChars;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars2[bufPos] = 47;
					base.RawText(localName);
					char[] bufChars3 = this.bufChars;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars3[bufPos] = 62;
				}
			}
			else
			{
				base.WriteFullEndElement(prefix, localName, ns);
			}
			this.currentElementProperties = (ElementProperties)this.elementScope.Pop();
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00014848 File Offset: 0x00012A48
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0)
			{
				if (this.trackTextContent && this.inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				int bufPos;
				if (this.attrEndPos == this.bufPos)
				{
					char[] bufChars = this.bufChars;
					bufPos = this.bufPos;
					this.bufPos = bufPos + 1;
					bufChars[bufPos] = 32;
				}
				base.RawText(localName);
				if ((this.currentElementProperties & (ElementProperties)7U) != ElementProperties.DEFAULT)
				{
					this.currentAttributeProperties = (AttributeProperties)((ElementProperties)HtmlEncodedRawTextWriter.attributePropertySearch.FindCaseInsensitiveString(localName) & this.currentElementProperties);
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
				char[] bufChars2 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars2[bufPos] = 61;
				char[] bufChars3 = this.bufChars;
				bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars3[bufPos] = 34;
			}
			else
			{
				base.WriteStartAttribute(prefix, localName, ns);
				this.currentAttributeProperties = AttributeProperties.DEFAULT;
			}
			this.inAttributeValue = true;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00014930 File Offset: 0x00012B30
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
				if (this.trackTextContent && this.inTextContent)
				{
					base.ChangeTextContentMark(false);
				}
				char[] bufChars = this.bufChars;
				int bufPos = this.bufPos;
				this.bufPos = bufPos + 1;
				bufChars[bufPos] = 34;
			}
			this.inAttributeValue = false;
			this.attrEndPos = this.bufPos;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000149B0 File Offset: 0x00012BB0
		public override void WriteProcessingInstruction(string target, string text)
		{
			if (this.trackTextContent && this.inTextContent)
			{
				base.ChangeTextContentMark(false);
			}
			char[] bufChars = this.bufChars;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars[bufPos] = 60;
			char[] bufChars2 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars2[bufPos] = 63;
			base.RawText(target);
			char[] bufChars3 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars3[bufPos] = 32;
			base.WriteCommentOrPi(text, 63);
			char[] bufChars4 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars4[bufPos] = 62;
			if (this.bufPos > this.bufLen)
			{
				this.FlushBuffer();
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00014A60 File Offset: 0x00012C60
		public unsafe override void WriteString(string text)
		{
			if (this.trackTextContent && !this.inTextContent)
			{
				base.ChangeTextContentMark(true);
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
					this.WriteHtmlAttributeTextBlock(ptr, pSrcEnd);
				}
				else
				{
					this.WriteHtmlElementTextBlock(ptr, pSrcEnd);
				}
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00014ABC File Offset: 0x00012CBC
		public override void WriteEntityRef(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00014ACD File Offset: 0x00012CCD
		public override void WriteCharEntity(char ch)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00014ADE File Offset: 0x00012CDE
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00014AF0 File Offset: 0x00012CF0
		public unsafe override void WriteChars(char[] buffer, int index, int count)
		{
			if (this.trackTextContent && !this.inTextContent)
			{
				base.ChangeTextContentMark(true);
			}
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

		// Token: 0x0600058C RID: 1420 RVA: 0x00014B48 File Offset: 0x00012D48
		private void Init(XmlWriterSettings settings)
		{
			if (HtmlEncodedRawTextWriter.elementPropertySearch == null)
			{
				HtmlEncodedRawTextWriter.attributePropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlAttributes);
				HtmlEncodedRawTextWriter.elementPropertySearch = new TernaryTreeReadOnly(HtmlTernaryTree.htmlElements);
			}
			this.elementScope = new ByteStack(10);
			this.uriEscapingBuffer = new byte[5];
			this.currentElementProperties = ElementProperties.DEFAULT;
			this.mediaType = settings.MediaType;
			this.doNotEscapeUriAttributes = settings.DoNotEscapeUriAttributes;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00014BB4 File Offset: 0x00012DB4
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

		// Token: 0x0600058E RID: 1422 RVA: 0x00014C1D File Offset: 0x00012E1D
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
			if ((this.currentElementProperties & ElementProperties.NO_ENTITIES) != ElementProperties.DEFAULT)
			{
				base.RawText(pSrc, pSrcEnd);
				return;
			}
			base.WriteElementTextBlock(pSrc, pSrcEnd);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00014C3C File Offset: 0x00012E3C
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

		// Token: 0x06000590 RID: 1424 RVA: 0x00014CA4 File Offset: 0x00012EA4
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
			fixed (char* bufChars = this.bufChars)
			{
				char* ptr = bufChars + this.bufPos;
				char c = '\0';
				for (;;)
				{
					char* ptr2 = ptr + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr2 != bufChars + this.bufLen)
					{
						ptr2 = bufChars + this.bufLen;
					}
					while (ptr < ptr2 && (this.xmlCharType.charProperties[c = *pSrc] & 128) != 0)
					{
						*(ptr++) = c;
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
								goto IL_140;
							case '\n':
								ptr = XmlEncodedRawTextWriter.LineFeedEntity(ptr);
								goto IL_16B;
							case '\v':
							case '\f':
								break;
							case '\r':
								ptr = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr);
								goto IL_16B;
							default:
								if (c == '"')
								{
									ptr = XmlEncodedRawTextWriter.QuoteEntity(ptr);
									goto IL_16B;
								}
								if (c == '&')
								{
									if (pSrc + 1 == pSrcEnd)
									{
										this.endsWithAmpersand = true;
									}
									else if (pSrc[1] != '{')
									{
										ptr = XmlEncodedRawTextWriter.AmpEntity(ptr);
										goto IL_16B;
									}
									*(ptr++) = c;
									goto IL_16B;
								}
								break;
							}
						}
						else if (c == '\'' || c == '<' || c == '>')
						{
							goto IL_140;
						}
						base.EncodeChar(ref pSrc, pSrcEnd, ref ptr);
						continue;
						IL_16B:
						pSrc++;
						continue;
						IL_140:
						*(ptr++) = c;
						goto IL_16B;
					}
					this.bufPos = (int)((long)(ptr - bufChars));
					this.FlushBuffer();
					ptr = bufChars + 1;
				}
				this.bufPos = (int)((long)(ptr - bufChars));
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00014E38 File Offset: 0x00013038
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
			fixed (char* bufChars = this.bufChars)
			{
				char* ptr = bufChars + this.bufPos;
				char c = '\0';
				for (;;)
				{
					char* ptr2 = ptr + (long)(pSrcEnd - pSrc) * 2L / 2L;
					if (ptr2 != bufChars + this.bufLen)
					{
						ptr2 = bufChars + this.bufLen;
					}
					while (ptr < ptr2 && (this.xmlCharType.charProperties[c = *pSrc] & 128) != 0 && c < '\u0080')
					{
						*(ptr++) = c;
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
								goto IL_154;
							case '\n':
								ptr = XmlEncodedRawTextWriter.LineFeedEntity(ptr);
								goto IL_1F3;
							case '\v':
							case '\f':
								break;
							case '\r':
								ptr = XmlEncodedRawTextWriter.CarriageReturnEntity(ptr);
								goto IL_1F3;
							default:
								if (c == '"')
								{
									ptr = XmlEncodedRawTextWriter.QuoteEntity(ptr);
									goto IL_1F3;
								}
								if (c == '&')
								{
									if (pSrc + 1 == pSrcEnd)
									{
										this.endsWithAmpersand = true;
									}
									else if (pSrc[1] != '{')
									{
										ptr = XmlEncodedRawTextWriter.AmpEntity(ptr);
										goto IL_1F3;
									}
									*(ptr++) = c;
									goto IL_1F3;
								}
								break;
							}
						}
						else if (c == '\'' || c == '<' || c == '>')
						{
							goto IL_154;
						}
						fixed (byte* ptr3 = this.uriEscapingBuffer)
						{
							byte* ptr4 = ptr3;
							byte* ptr5 = ptr4;
							XmlUtf8RawTextWriter.CharToUTF8(ref pSrc, pSrcEnd, ref ptr5);
							while (ptr4 < ptr5)
							{
								*(ptr++) = '%';
								*(ptr++) = "0123456789ABCDEF"[*ptr4 >> 4];
								*(ptr++) = "0123456789ABCDEF"[(int)(*ptr4 & 15)];
								ptr4++;
							}
						}
						continue;
						IL_1F3:
						pSrc++;
						continue;
						IL_154:
						*(ptr++) = c;
						goto IL_1F3;
					}
					this.bufPos = (int)((long)(ptr - bufChars));
					this.FlushBuffer();
					ptr = bufChars + 1;
				}
				this.bufPos = (int)((long)(ptr - bufChars));
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00015054 File Offset: 0x00013254
		private void OutputRestAmps()
		{
			char[] bufChars = this.bufChars;
			int bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars[bufPos] = 97;
			char[] bufChars2 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars2[bufPos] = 109;
			char[] bufChars3 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars3[bufPos] = 112;
			char[] bufChars4 = this.bufChars;
			bufPos = this.bufPos;
			this.bufPos = bufPos + 1;
			bufChars4[bufPos] = 59;
		}

		// Token: 0x0400025E RID: 606
		protected ByteStack elementScope;

		// Token: 0x0400025F RID: 607
		protected ElementProperties currentElementProperties;

		// Token: 0x04000260 RID: 608
		private AttributeProperties currentAttributeProperties;

		// Token: 0x04000261 RID: 609
		private bool endsWithAmpersand;

		// Token: 0x04000262 RID: 610
		private byte[] uriEscapingBuffer;

		// Token: 0x04000263 RID: 611
		private string mediaType;

		// Token: 0x04000264 RID: 612
		private bool doNotEscapeUriAttributes;

		// Token: 0x04000265 RID: 613
		protected static TernaryTreeReadOnly elementPropertySearch;

		// Token: 0x04000266 RID: 614
		protected static TernaryTreeReadOnly attributePropertySearch;

		// Token: 0x04000267 RID: 615
		private const int StackIncrement = 10;
	}
}
