using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000E3 RID: 227
	internal class XmlWrappingWriter : XmlWriter
	{
		// Token: 0x06000ECA RID: 3786 RVA: 0x00040154 File Offset: 0x0003E354
		internal XmlWrappingWriter(XmlWriter baseWriter)
		{
			this.writer = baseWriter;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00040163 File Offset: 0x0003E363
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.writer.Settings;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00040170 File Offset: 0x0003E370
		public override WriteState WriteState
		{
			get
			{
				return this.writer.WriteState;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0004017D File Offset: 0x0003E37D
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.writer.XmlSpace;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0004018A File Offset: 0x0003E38A
		public override string XmlLang
		{
			get
			{
				return this.writer.XmlLang;
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00040197 File Offset: 0x0003E397
		public override void WriteStartDocument()
		{
			this.writer.WriteStartDocument();
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000401A4 File Offset: 0x0003E3A4
		public override void WriteStartDocument(bool standalone)
		{
			this.writer.WriteStartDocument(standalone);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000401B2 File Offset: 0x0003E3B2
		public override void WriteEndDocument()
		{
			this.writer.WriteEndDocument();
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000401BF File Offset: 0x0003E3BF
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.writer.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000401D1 File Offset: 0x0003E3D1
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000401E1 File Offset: 0x0003E3E1
		public override void WriteEndElement()
		{
			this.writer.WriteEndElement();
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000401EE File Offset: 0x0003E3EE
		public override void WriteFullEndElement()
		{
			this.writer.WriteFullEndElement();
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x000401FB File Offset: 0x0003E3FB
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.writer.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0004020B File Offset: 0x0003E40B
		public override void WriteEndAttribute()
		{
			this.writer.WriteEndAttribute();
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00040218 File Offset: 0x0003E418
		public override void WriteCData(string text)
		{
			this.writer.WriteCData(text);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00040226 File Offset: 0x0003E426
		public override void WriteComment(string text)
		{
			this.writer.WriteComment(text);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00040234 File Offset: 0x0003E434
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.writer.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00040243 File Offset: 0x0003E443
		public override void WriteEntityRef(string name)
		{
			this.writer.WriteEntityRef(name);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00040251 File Offset: 0x0003E451
		public override void WriteCharEntity(char ch)
		{
			this.writer.WriteCharEntity(ch);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0004025F File Offset: 0x0003E45F
		public override void WriteWhitespace(string ws)
		{
			this.writer.WriteWhitespace(ws);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0004026D File Offset: 0x0003E46D
		public override void WriteString(string text)
		{
			this.writer.WriteString(text);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0004027B File Offset: 0x0003E47B
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.writer.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0004028A File Offset: 0x0003E48A
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.writer.WriteChars(buffer, index, count);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0004029A File Offset: 0x0003E49A
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.writer.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000402AA File Offset: 0x0003E4AA
		public override void WriteRaw(string data)
		{
			this.writer.WriteRaw(data);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000402B8 File Offset: 0x0003E4B8
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.writer.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000402C8 File Offset: 0x0003E4C8
		public override void Close()
		{
			this.writer.Close();
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000402D5 File Offset: 0x0003E4D5
		public override void Flush()
		{
			this.writer.Flush();
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000402E2 File Offset: 0x0003E4E2
		public override string LookupPrefix(string ns)
		{
			return this.writer.LookupPrefix(ns);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000402F0 File Offset: 0x0003E4F0
		public override void WriteValue(object value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000402FE File Offset: 0x0003E4FE
		public override void WriteValue(string value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0004030C File Offset: 0x0003E50C
		public override void WriteValue(bool value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0004031A File Offset: 0x0003E51A
		public override void WriteValue(DateTime value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00040328 File Offset: 0x0003E528
		public override void WriteValue(DateTimeOffset value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00040336 File Offset: 0x0003E536
		public override void WriteValue(double value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00040344 File Offset: 0x0003E544
		public override void WriteValue(float value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00040352 File Offset: 0x0003E552
		public override void WriteValue(decimal value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00040360 File Offset: 0x0003E560
		public override void WriteValue(int value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0004036E File Offset: 0x0003E56E
		public override void WriteValue(long value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0004037C File Offset: 0x0003E57C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.writer).Dispose();
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0004038C File Offset: 0x0003E58C
		public override Task WriteStartDocumentAsync()
		{
			return this.writer.WriteStartDocumentAsync();
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00040399 File Offset: 0x0003E599
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			return this.writer.WriteStartDocumentAsync(standalone);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000403A7 File Offset: 0x0003E5A7
		public override Task WriteEndDocumentAsync()
		{
			return this.writer.WriteEndDocumentAsync();
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000403B4 File Offset: 0x0003E5B4
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return this.writer.WriteDocTypeAsync(name, pubid, sysid, subset);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000403C6 File Offset: 0x0003E5C6
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000403D6 File Offset: 0x0003E5D6
		public override Task WriteEndElementAsync()
		{
			return this.writer.WriteEndElementAsync();
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000403E3 File Offset: 0x0003E5E3
		public override Task WriteFullEndElementAsync()
		{
			return this.writer.WriteFullEndElementAsync();
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000403F0 File Offset: 0x0003E5F0
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartAttributeAsync(prefix, localName, ns);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00040400 File Offset: 0x0003E600
		protected internal override Task WriteEndAttributeAsync()
		{
			return this.writer.WriteEndAttributeAsync();
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0004040D File Offset: 0x0003E60D
		public override Task WriteCDataAsync(string text)
		{
			return this.writer.WriteCDataAsync(text);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0004041B File Offset: 0x0003E61B
		public override Task WriteCommentAsync(string text)
		{
			return this.writer.WriteCommentAsync(text);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00040429 File Offset: 0x0003E629
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			return this.writer.WriteProcessingInstructionAsync(name, text);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00040438 File Offset: 0x0003E638
		public override Task WriteEntityRefAsync(string name)
		{
			return this.writer.WriteEntityRefAsync(name);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00040446 File Offset: 0x0003E646
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.writer.WriteCharEntityAsync(ch);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00040454 File Offset: 0x0003E654
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.writer.WriteWhitespaceAsync(ws);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00040462 File Offset: 0x0003E662
		public override Task WriteStringAsync(string text)
		{
			return this.writer.WriteStringAsync(text);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00040470 File Offset: 0x0003E670
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.writer.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0004047F File Offset: 0x0003E67F
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0004048F File Offset: 0x0003E68F
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteRawAsync(buffer, index, count);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0004049F File Offset: 0x0003E69F
		public override Task WriteRawAsync(string data)
		{
			return this.writer.WriteRawAsync(data);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x000404AD File Offset: 0x0003E6AD
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			return this.writer.WriteBase64Async(buffer, index, count);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x000404BD File Offset: 0x0003E6BD
		public override Task FlushAsync()
		{
			return this.writer.FlushAsync();
		}

		// Token: 0x04000440 RID: 1088
		protected XmlWriter writer;
	}
}
