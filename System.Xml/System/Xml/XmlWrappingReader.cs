using System;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000E2 RID: 226
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x06000E9C RID: 3740 RVA: 0x0003FEC9 File Offset: 0x0003E0C9
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.reader = baseReader;
			this.readerAsIXmlLineInfo = (baseReader as IXmlLineInfo);
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x0003FEE4 File Offset: 0x0003E0E4
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.reader.Settings;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0003FEF1 File Offset: 0x0003E0F1
		public override XmlNodeType NodeType
		{
			get
			{
				return this.reader.NodeType;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x0003FEFE File Offset: 0x0003E0FE
		public override string Name
		{
			get
			{
				return this.reader.Name;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0003FF0B File Offset: 0x0003E10B
		public override string LocalName
		{
			get
			{
				return this.reader.LocalName;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0003FF18 File Offset: 0x0003E118
		public override string NamespaceURI
		{
			get
			{
				return this.reader.NamespaceURI;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0003FF25 File Offset: 0x0003E125
		public override string Prefix
		{
			get
			{
				return this.reader.Prefix;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x0003FF32 File Offset: 0x0003E132
		public override bool HasValue
		{
			get
			{
				return this.reader.HasValue;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x0003FF3F File Offset: 0x0003E13F
		public override string Value
		{
			get
			{
				return this.reader.Value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0003FF4C File Offset: 0x0003E14C
		public override int Depth
		{
			get
			{
				return this.reader.Depth;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x0003FF59 File Offset: 0x0003E159
		public override string BaseURI
		{
			get
			{
				return this.reader.BaseURI;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x0003FF66 File Offset: 0x0003E166
		public override bool IsEmptyElement
		{
			get
			{
				return this.reader.IsEmptyElement;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x0003FF73 File Offset: 0x0003E173
		public override bool IsDefault
		{
			get
			{
				return this.reader.IsDefault;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0003FF80 File Offset: 0x0003E180
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.reader.XmlSpace;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0003FF8D File Offset: 0x0003E18D
		public override string XmlLang
		{
			get
			{
				return this.reader.XmlLang;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0003FF9A File Offset: 0x0003E19A
		public override Type ValueType
		{
			get
			{
				return this.reader.ValueType;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0003FFA7 File Offset: 0x0003E1A7
		public override int AttributeCount
		{
			get
			{
				return this.reader.AttributeCount;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
		public override bool EOF
		{
			get
			{
				return this.reader.EOF;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x0003FFC1 File Offset: 0x0003E1C1
		public override ReadState ReadState
		{
			get
			{
				return this.reader.ReadState;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0003FFCE File Offset: 0x0003E1CE
		public override bool HasAttributes
		{
			get
			{
				return this.reader.HasAttributes;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0003FFDB File Offset: 0x0003E1DB
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
		public override bool CanResolveEntity
		{
			get
			{
				return this.reader.CanResolveEntity;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0003FFF5 File Offset: 0x0003E1F5
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.reader.SchemaInfo;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00040002 File Offset: 0x0003E202
		public override char QuoteChar
		{
			get
			{
				return this.reader.QuoteChar;
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0004000F File Offset: 0x0003E20F
		public override string GetAttribute(string name)
		{
			return this.reader.GetAttribute(name);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0004001D File Offset: 0x0003E21D
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this.reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0004002C File Offset: 0x0003E22C
		public override string GetAttribute(int i)
		{
			return this.reader.GetAttribute(i);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0004003A File Offset: 0x0003E23A
		public override bool MoveToAttribute(string name)
		{
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00040048 File Offset: 0x0003E248
		public override bool MoveToAttribute(string name, string ns)
		{
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00040057 File Offset: 0x0003E257
		public override void MoveToAttribute(int i)
		{
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00040065 File Offset: 0x0003E265
		public override bool MoveToFirstAttribute()
		{
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00040072 File Offset: 0x0003E272
		public override bool MoveToNextAttribute()
		{
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0004007F File Offset: 0x0003E27F
		public override bool MoveToElement()
		{
			return this.reader.MoveToElement();
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0004008C File Offset: 0x0003E28C
		public override bool Read()
		{
			return this.reader.Read();
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00040099 File Offset: 0x0003E299
		public override void Close()
		{
			this.reader.Close();
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000400A6 File Offset: 0x0003E2A6
		public override void Skip()
		{
			this.reader.Skip();
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000400B3 File Offset: 0x0003E2B3
		public override string LookupNamespace(string prefix)
		{
			return this.reader.LookupNamespace(prefix);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x000400C1 File Offset: 0x0003E2C1
		public override void ResolveEntity()
		{
			this.reader.ResolveEntity();
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x000400CE File Offset: 0x0003E2CE
		public override bool ReadAttributeValue()
		{
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x000400DB File Offset: 0x0003E2DB
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo != null && this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x000400F2 File Offset: 0x0003E2F2
		public virtual int LineNumber
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00040109 File Offset: 0x0003E309
		public virtual int LinePosition
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00040120 File Offset: 0x0003E320
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.reader.DtdInfo;
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0004012D File Offset: 0x0003E32D
		public override Task<string> GetValueAsync()
		{
			return this.reader.GetValueAsync();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0004013A File Offset: 0x0003E33A
		public override Task<bool> ReadAsync()
		{
			return this.reader.ReadAsync();
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00040147 File Offset: 0x0003E347
		public override Task SkipAsync()
		{
			return this.reader.SkipAsync();
		}

		// Token: 0x0400043E RID: 1086
		protected XmlReader reader;

		// Token: 0x0400043F RID: 1087
		protected IXmlLineInfo readerAsIXmlLineInfo;
	}
}
