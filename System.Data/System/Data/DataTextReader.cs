using System;
using System.Xml;

namespace System.Data
{
	// Token: 0x02000140 RID: 320
	internal sealed class DataTextReader : XmlReader
	{
		// Token: 0x060012CE RID: 4814 RVA: 0x00095704 File Offset: 0x00094B04
		internal static XmlReader CreateReader(XmlReader xr)
		{
			return new DataTextReader(xr);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00095718 File Offset: 0x00094B18
		private DataTextReader(XmlReader input)
		{
			this._xmlreader = input;
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00095734 File Offset: 0x00094B34
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._xmlreader.Settings;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0009574C File Offset: 0x00094B4C
		public override XmlNodeType NodeType
		{
			get
			{
				return this._xmlreader.NodeType;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x00095764 File Offset: 0x00094B64
		public override string Name
		{
			get
			{
				return this._xmlreader.Name;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0009577C File Offset: 0x00094B7C
		public override string LocalName
		{
			get
			{
				return this._xmlreader.LocalName;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00095794 File Offset: 0x00094B94
		public override string NamespaceURI
		{
			get
			{
				return this._xmlreader.NamespaceURI;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x000957AC File Offset: 0x00094BAC
		public override string Prefix
		{
			get
			{
				return this._xmlreader.Prefix;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x000957C4 File Offset: 0x00094BC4
		public override bool HasValue
		{
			get
			{
				return this._xmlreader.HasValue;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000957DC File Offset: 0x00094BDC
		public override string Value
		{
			get
			{
				return this._xmlreader.Value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000957F4 File Offset: 0x00094BF4
		public override int Depth
		{
			get
			{
				return this._xmlreader.Depth;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0009580C File Offset: 0x00094C0C
		public override string BaseURI
		{
			get
			{
				return this._xmlreader.BaseURI;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x00095824 File Offset: 0x00094C24
		public override bool IsEmptyElement
		{
			get
			{
				return this._xmlreader.IsEmptyElement;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0009583C File Offset: 0x00094C3C
		public override bool IsDefault
		{
			get
			{
				return this._xmlreader.IsDefault;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00095854 File Offset: 0x00094C54
		public override char QuoteChar
		{
			get
			{
				return this._xmlreader.QuoteChar;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x0009586C File Offset: 0x00094C6C
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._xmlreader.XmlSpace;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00095884 File Offset: 0x00094C84
		public override string XmlLang
		{
			get
			{
				return this._xmlreader.XmlLang;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0009589C File Offset: 0x00094C9C
		public override int AttributeCount
		{
			get
			{
				return this._xmlreader.AttributeCount;
			}
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000958B4 File Offset: 0x00094CB4
		public override string GetAttribute(string name)
		{
			return this._xmlreader.GetAttribute(name);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000958D0 File Offset: 0x00094CD0
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x000958EC File Offset: 0x00094CEC
		public override string GetAttribute(int i)
		{
			return this._xmlreader.GetAttribute(i);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00095908 File Offset: 0x00094D08
		public override bool MoveToAttribute(string name)
		{
			return this._xmlreader.MoveToAttribute(name);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00095924 File Offset: 0x00094D24
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00095940 File Offset: 0x00094D40
		public override void MoveToAttribute(int i)
		{
			this._xmlreader.MoveToAttribute(i);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0009595C File Offset: 0x00094D5C
		public override bool MoveToFirstAttribute()
		{
			return this._xmlreader.MoveToFirstAttribute();
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00095974 File Offset: 0x00094D74
		public override bool MoveToNextAttribute()
		{
			return this._xmlreader.MoveToNextAttribute();
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0009598C File Offset: 0x00094D8C
		public override bool MoveToElement()
		{
			return this._xmlreader.MoveToElement();
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x000959A4 File Offset: 0x00094DA4
		public override bool ReadAttributeValue()
		{
			return this._xmlreader.ReadAttributeValue();
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x000959BC File Offset: 0x00094DBC
		public override bool Read()
		{
			return this._xmlreader.Read();
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x000959D4 File Offset: 0x00094DD4
		public override bool EOF
		{
			get
			{
				return this._xmlreader.EOF;
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x000959EC File Offset: 0x00094DEC
		public override void Close()
		{
			this._xmlreader.Close();
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x00095A04 File Offset: 0x00094E04
		public override ReadState ReadState
		{
			get
			{
				return this._xmlreader.ReadState;
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00095A1C File Offset: 0x00094E1C
		public override void Skip()
		{
			this._xmlreader.Skip();
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x00095A34 File Offset: 0x00094E34
		public override XmlNameTable NameTable
		{
			get
			{
				return this._xmlreader.NameTable;
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00095A4C File Offset: 0x00094E4C
		public override string LookupNamespace(string prefix)
		{
			return this._xmlreader.LookupNamespace(prefix);
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x00095A68 File Offset: 0x00094E68
		public override bool CanResolveEntity
		{
			get
			{
				return this._xmlreader.CanResolveEntity;
			}
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00095A80 File Offset: 0x00094E80
		public override void ResolveEntity()
		{
			this._xmlreader.ResolveEntity();
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00095A98 File Offset: 0x00094E98
		public override bool CanReadBinaryContent
		{
			get
			{
				return this._xmlreader.CanReadBinaryContent;
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00095AB0 File Offset: 0x00094EB0
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00095ACC File Offset: 0x00094ECC
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00095AE8 File Offset: 0x00094EE8
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00095B04 File Offset: 0x00094F04
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x00095B20 File Offset: 0x00094F20
		public override bool CanReadValueChunk
		{
			get
			{
				return this._xmlreader.CanReadValueChunk;
			}
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00095B38 File Offset: 0x00094F38
		public override string ReadString()
		{
			return this._xmlreader.ReadString();
		}

		// Token: 0x0400076B RID: 1899
		private XmlReader _xmlreader;
	}
}
