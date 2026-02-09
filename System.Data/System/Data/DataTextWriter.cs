using System;
using System.IO;
using System.Xml;

namespace System.Data
{
	// Token: 0x0200013F RID: 319
	internal sealed class DataTextWriter : XmlWriter
	{
		// Token: 0x060012AC RID: 4780 RVA: 0x00095370 File Offset: 0x00094770
		internal static XmlWriter CreateWriter(XmlWriter xw)
		{
			return new DataTextWriter(xw);
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00095384 File Offset: 0x00094784
		private DataTextWriter(XmlWriter w)
		{
			this._xmltextWriter = w;
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x000953A0 File Offset: 0x000947A0
		internal Stream BaseStream
		{
			get
			{
				XmlTextWriter xmlTextWriter = this._xmltextWriter as XmlTextWriter;
				if (xmlTextWriter != null)
				{
					return xmlTextWriter.BaseStream;
				}
				return null;
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000953C4 File Offset: 0x000947C4
		public override void WriteStartDocument()
		{
			this._xmltextWriter.WriteStartDocument();
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000953DC File Offset: 0x000947DC
		public override void WriteStartDocument(bool standalone)
		{
			this._xmltextWriter.WriteStartDocument(standalone);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000953F8 File Offset: 0x000947F8
		public override void WriteEndDocument()
		{
			this._xmltextWriter.WriteEndDocument();
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00095410 File Offset: 0x00094810
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this._xmltextWriter.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00095430 File Offset: 0x00094830
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._xmltextWriter.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0009544C File Offset: 0x0009484C
		public override void WriteEndElement()
		{
			this._xmltextWriter.WriteEndElement();
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00095464 File Offset: 0x00094864
		public override void WriteFullEndElement()
		{
			this._xmltextWriter.WriteFullEndElement();
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0009547C File Offset: 0x0009487C
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._xmltextWriter.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00095498 File Offset: 0x00094898
		public override void WriteEndAttribute()
		{
			this._xmltextWriter.WriteEndAttribute();
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000954B0 File Offset: 0x000948B0
		public override void WriteCData(string text)
		{
			this._xmltextWriter.WriteCData(text);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000954CC File Offset: 0x000948CC
		public override void WriteComment(string text)
		{
			this._xmltextWriter.WriteComment(text);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000954E8 File Offset: 0x000948E8
		public override void WriteProcessingInstruction(string name, string text)
		{
			this._xmltextWriter.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00095504 File Offset: 0x00094904
		public override void WriteEntityRef(string name)
		{
			this._xmltextWriter.WriteEntityRef(name);
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00095520 File Offset: 0x00094920
		public override void WriteCharEntity(char ch)
		{
			this._xmltextWriter.WriteCharEntity(ch);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0009553C File Offset: 0x0009493C
		public override void WriteWhitespace(string ws)
		{
			this._xmltextWriter.WriteWhitespace(ws);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00095558 File Offset: 0x00094958
		public override void WriteString(string text)
		{
			this._xmltextWriter.WriteString(text);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00095574 File Offset: 0x00094974
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this._xmltextWriter.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00095590 File Offset: 0x00094990
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this._xmltextWriter.WriteChars(buffer, index, count);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000955AC File Offset: 0x000949AC
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this._xmltextWriter.WriteRaw(buffer, index, count);
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000955C8 File Offset: 0x000949C8
		public override void WriteRaw(string data)
		{
			this._xmltextWriter.WriteRaw(data);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x000955E4 File Offset: 0x000949E4
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this._xmltextWriter.WriteBase64(buffer, index, count);
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00095600 File Offset: 0x00094A00
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this._xmltextWriter.WriteBinHex(buffer, index, count);
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0009561C File Offset: 0x00094A1C
		public override WriteState WriteState
		{
			get
			{
				return this._xmltextWriter.WriteState;
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00095634 File Offset: 0x00094A34
		public override void Close()
		{
			this._xmltextWriter.Close();
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0009564C File Offset: 0x00094A4C
		public override void Flush()
		{
			this._xmltextWriter.Flush();
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00095664 File Offset: 0x00094A64
		public override void WriteName(string name)
		{
			this._xmltextWriter.WriteName(name);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00095680 File Offset: 0x00094A80
		public override void WriteQualifiedName(string localName, string ns)
		{
			this._xmltextWriter.WriteQualifiedName(localName, ns);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0009569C File Offset: 0x00094A9C
		public override string LookupPrefix(string ns)
		{
			return this._xmltextWriter.LookupPrefix(ns);
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x000956B8 File Offset: 0x00094AB8
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._xmltextWriter.XmlSpace;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x000956D0 File Offset: 0x00094AD0
		public override string XmlLang
		{
			get
			{
				return this._xmltextWriter.XmlLang;
			}
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000956E8 File Offset: 0x00094AE8
		public override void WriteNmToken(string name)
		{
			this._xmltextWriter.WriteNmToken(name);
		}

		// Token: 0x0400076A RID: 1898
		private XmlWriter _xmltextWriter;
	}
}
