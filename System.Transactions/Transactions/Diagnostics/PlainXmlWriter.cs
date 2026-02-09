using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000087 RID: 135
	internal class PlainXmlWriter : XmlWriter
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x0001619C File Offset: 0x0001559C
		public PlainXmlWriter(bool format)
		{
			this.navigator = new TraceXPathNavigator();
			this.stack = new Stack<string>();
			this.format = format;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000161CC File Offset: 0x000155CC
		public PlainXmlWriter() : this(false)
		{
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000161E0 File Offset: 0x000155E0
		public XPathNavigator ToNavigator()
		{
			return this.navigator;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000161F4 File Offset: 0x000155F4
		public override void WriteStartDocument()
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00016204 File Offset: 0x00015604
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00016214 File Offset: 0x00015614
		public override void WriteStartDocument(bool standalone)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00016228 File Offset: 0x00015628
		public override void WriteEndDocument()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001623C File Offset: 0x0001563C
		public override string LookupPrefix(string ns)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00016250 File Offset: 0x00015650
		public override WriteState WriteState
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00016264 File Offset: 0x00015664
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00016278 File Offset: 0x00015678
		public override string XmlLang
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001628C File Offset: 0x0001568C
		public override void WriteNmToken(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000162A0 File Offset: 0x000156A0
		public override void WriteName(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000162B4 File Offset: 0x000156B4
		public override void WriteQualifiedName(string localName, string ns)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000162C8 File Offset: 0x000156C8
		public override void WriteValue(object value)
		{
			this.navigator.AddText(value.ToString());
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000162E8 File Offset: 0x000156E8
		public override void WriteValue(string value)
		{
			this.navigator.AddText(value);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00016304 File Offset: 0x00015704
		public override void WriteBase64(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00016314 File Offset: 0x00015714
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.navigator.AddElement(prefix, localName, ns);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00016330 File Offset: 0x00015730
		public override void WriteFullEndElement()
		{
			this.WriteEndElement();
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00016344 File Offset: 0x00015744
		public override void WriteEndElement()
		{
			this.navigator.CloseElement();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001635C File Offset: 0x0001575C
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.currentAttributeName = localName;
			this.currentAttributePrefix = prefix;
			this.currentAttributeNs = ns;
			this.writingAttribute = true;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00016388 File Offset: 0x00015788
		public override void WriteEndAttribute()
		{
			this.writingAttribute = false;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001639C File Offset: 0x0001579C
		public override void WriteCData(string text)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000163B0 File Offset: 0x000157B0
		public override void WriteComment(string text)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000163C4 File Offset: 0x000157C4
		public override void WriteProcessingInstruction(string name, string text)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000163D8 File Offset: 0x000157D8
		public override void WriteEntityRef(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000163EC File Offset: 0x000157EC
		public override void WriteCharEntity(char ch)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00016400 File Offset: 0x00015800
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00016414 File Offset: 0x00015814
		public override void WriteWhitespace(string ws)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00016428 File Offset: 0x00015828
		public override void WriteString(string text)
		{
			if (this.writingAttribute)
			{
				this.navigator.AddAttribute(this.currentAttributeName, text, this.currentAttributeNs, this.currentAttributePrefix);
				return;
			}
			this.WriteValue(text);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00016464 File Offset: 0x00015864
		public override void WriteChars(char[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00016478 File Offset: 0x00015878
		public override void WriteRaw(string data)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001648C File Offset: 0x0001588C
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000164A0 File Offset: 0x000158A0
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000164B4 File Offset: 0x000158B4
		public override void Close()
		{
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000164C4 File Offset: 0x000158C4
		public override void Flush()
		{
		}

		// Token: 0x040001AD RID: 429
		private TraceXPathNavigator navigator;

		// Token: 0x040001AE RID: 430
		private Stack<string> stack;

		// Token: 0x040001AF RID: 431
		private bool writingAttribute;

		// Token: 0x040001B0 RID: 432
		private string currentAttributeName;

		// Token: 0x040001B1 RID: 433
		private string currentAttributePrefix;

		// Token: 0x040001B2 RID: 434
		private string currentAttributeNs;

		// Token: 0x040001B3 RID: 435
		private bool format;
	}
}
