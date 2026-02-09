using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000D9 RID: 217
	[EditorBrowsable(EditorBrowsableState.Never)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlTextReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x00025875 File Offset: 0x00023A75
		protected XmlTextReader()
		{
			this.impl = new XmlTextReaderImpl();
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00025894 File Offset: 0x00023A94
		protected XmlTextReader(XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000258B4 File Offset: 0x00023AB4
		public XmlTextReader(Stream input)
		{
			this.impl = new XmlTextReaderImpl(input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000258D4 File Offset: 0x00023AD4
		public XmlTextReader(string url, Stream input)
		{
			this.impl = new XmlTextReaderImpl(url, input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000258F5 File Offset: 0x00023AF5
		public XmlTextReader(Stream input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00025916 File Offset: 0x00023B16
		public XmlTextReader(string url, Stream input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00025938 File Offset: 0x00023B38
		public XmlTextReader(TextReader input)
		{
			this.impl = new XmlTextReaderImpl(input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00025958 File Offset: 0x00023B58
		public XmlTextReader(string url, TextReader input)
		{
			this.impl = new XmlTextReaderImpl(url, input);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00025979 File Offset: 0x00023B79
		public XmlTextReader(TextReader input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0002599A File Offset: 0x00023B9A
		public XmlTextReader(string url, TextReader input, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, input, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000259BC File Offset: 0x00023BBC
		public XmlTextReader(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			this.impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000259DE File Offset: 0x00023BDE
		public XmlTextReader(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
		{
			this.impl = new XmlTextReaderImpl(xmlFragment, fragType, context);
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00025A00 File Offset: 0x00023C00
		public XmlTextReader(string url)
		{
			this.impl = new XmlTextReaderImpl(url, new NameTable());
			this.impl.OuterReader = this;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00025A25 File Offset: 0x00023C25
		public XmlTextReader(string url, XmlNameTable nt)
		{
			this.impl = new XmlTextReaderImpl(url, nt);
			this.impl.OuterReader = this;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00025A46 File Offset: 0x00023C46
		public override XmlNodeType NodeType
		{
			get
			{
				return this.impl.NodeType;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00025A53 File Offset: 0x00023C53
		public override string Name
		{
			get
			{
				return this.impl.Name;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00025A60 File Offset: 0x00023C60
		public override string LocalName
		{
			get
			{
				return this.impl.LocalName;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00025A6D File Offset: 0x00023C6D
		public override string NamespaceURI
		{
			get
			{
				return this.impl.NamespaceURI;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00025A7A File Offset: 0x00023C7A
		public override string Prefix
		{
			get
			{
				return this.impl.Prefix;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00025A87 File Offset: 0x00023C87
		public override bool HasValue
		{
			get
			{
				return this.impl.HasValue;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00025A94 File Offset: 0x00023C94
		public override string Value
		{
			get
			{
				return this.impl.Value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00025AA1 File Offset: 0x00023CA1
		public override int Depth
		{
			get
			{
				return this.impl.Depth;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00025AAE File Offset: 0x00023CAE
		public override string BaseURI
		{
			get
			{
				return this.impl.BaseURI;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00025ABB File Offset: 0x00023CBB
		public override bool IsEmptyElement
		{
			get
			{
				return this.impl.IsEmptyElement;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00025AC8 File Offset: 0x00023CC8
		public override bool IsDefault
		{
			get
			{
				return this.impl.IsDefault;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00025AD5 File Offset: 0x00023CD5
		public override char QuoteChar
		{
			get
			{
				return this.impl.QuoteChar;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00025AE2 File Offset: 0x00023CE2
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.impl.XmlSpace;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00025AEF File Offset: 0x00023CEF
		public override string XmlLang
		{
			get
			{
				return this.impl.XmlLang;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00025AFC File Offset: 0x00023CFC
		public override int AttributeCount
		{
			get
			{
				return this.impl.AttributeCount;
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00025B09 File Offset: 0x00023D09
		public override string GetAttribute(string name)
		{
			return this.impl.GetAttribute(name);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00025B17 File Offset: 0x00023D17
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.impl.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00025B26 File Offset: 0x00023D26
		public override string GetAttribute(int i)
		{
			return this.impl.GetAttribute(i);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00025B34 File Offset: 0x00023D34
		public override bool MoveToAttribute(string name)
		{
			return this.impl.MoveToAttribute(name);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00025B42 File Offset: 0x00023D42
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this.impl.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00025B51 File Offset: 0x00023D51
		public override void MoveToAttribute(int i)
		{
			this.impl.MoveToAttribute(i);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00025B5F File Offset: 0x00023D5F
		public override bool MoveToFirstAttribute()
		{
			return this.impl.MoveToFirstAttribute();
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00025B6C File Offset: 0x00023D6C
		public override bool MoveToNextAttribute()
		{
			return this.impl.MoveToNextAttribute();
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00025B79 File Offset: 0x00023D79
		public override bool MoveToElement()
		{
			return this.impl.MoveToElement();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00025B86 File Offset: 0x00023D86
		public override bool ReadAttributeValue()
		{
			return this.impl.ReadAttributeValue();
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00025B93 File Offset: 0x00023D93
		public override bool Read()
		{
			return this.impl.Read();
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00025BA0 File Offset: 0x00023DA0
		public override bool EOF
		{
			get
			{
				return this.impl.EOF;
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00025BAD File Offset: 0x00023DAD
		public override void Close()
		{
			this.impl.Close();
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00025BBA File Offset: 0x00023DBA
		public override ReadState ReadState
		{
			get
			{
				return this.impl.ReadState;
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00025BC7 File Offset: 0x00023DC7
		public override void Skip()
		{
			this.impl.Skip();
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00025BD4 File Offset: 0x00023DD4
		public override XmlNameTable NameTable
		{
			get
			{
				return this.impl.NameTable;
			}
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00025BE4 File Offset: 0x00023DE4
		public override string LookupNamespace(string prefix)
		{
			string text = this.impl.LookupNamespace(prefix);
			if (text != null && text.Length == 0)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00025C0C File Offset: 0x00023E0C
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00025C0F File Offset: 0x00023E0F
		public override void ResolveEntity()
		{
			this.impl.ResolveEntity();
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00025C1C File Offset: 0x00023E1C
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00025C1F File Offset: 0x00023E1F
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00025C2F File Offset: 0x00023E2F
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00025C3F File Offset: 0x00023E3F
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00025C4F File Offset: 0x00023E4F
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this.impl.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00025C5F File Offset: 0x00023E5F
		public override bool CanReadValueChunk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00025C62 File Offset: 0x00023E62
		public override string ReadString()
		{
			this.impl.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00025C75 File Offset: 0x00023E75
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00025C78 File Offset: 0x00023E78
		public int LineNumber
		{
			get
			{
				return this.impl.LineNumber;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00025C85 File Offset: 0x00023E85
		public int LinePosition
		{
			get
			{
				return this.impl.LinePosition;
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00025C92 File Offset: 0x00023E92
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.impl.GetNamespacesInScope(scope);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00025CA0 File Offset: 0x00023EA0
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.impl.LookupNamespace(prefix);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00025CAE File Offset: 0x00023EAE
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.impl.LookupPrefix(namespaceName);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00025CBC File Offset: 0x00023EBC
		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.impl.GetNamespacesInScope(scope);
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00025CCA File Offset: 0x00023ECA
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00025CD7 File Offset: 0x00023ED7
		public bool Namespaces
		{
			get
			{
				return this.impl.Namespaces;
			}
			set
			{
				this.impl.Namespaces = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00025CE5 File Offset: 0x00023EE5
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00025CF2 File Offset: 0x00023EF2
		public bool Normalization
		{
			get
			{
				return this.impl.Normalization;
			}
			set
			{
				this.impl.Normalization = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00025D00 File Offset: 0x00023F00
		public Encoding Encoding
		{
			get
			{
				return this.impl.Encoding;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00025D0D File Offset: 0x00023F0D
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00025D1A File Offset: 0x00023F1A
		public WhitespaceHandling WhitespaceHandling
		{
			get
			{
				return this.impl.WhitespaceHandling;
			}
			set
			{
				this.impl.WhitespaceHandling = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00025D28 File Offset: 0x00023F28
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00025D38 File Offset: 0x00023F38
		[Obsolete("Use DtdProcessing property instead.")]
		public bool ProhibitDtd
		{
			get
			{
				return this.impl.DtdProcessing == DtdProcessing.Prohibit;
			}
			set
			{
				this.impl.DtdProcessing = (value ? DtdProcessing.Prohibit : DtdProcessing.Parse);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00025D4C File Offset: 0x00023F4C
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x00025D59 File Offset: 0x00023F59
		public DtdProcessing DtdProcessing
		{
			get
			{
				return this.impl.DtdProcessing;
			}
			set
			{
				this.impl.DtdProcessing = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00025D67 File Offset: 0x00023F67
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x00025D74 File Offset: 0x00023F74
		public EntityHandling EntityHandling
		{
			get
			{
				return this.impl.EntityHandling;
			}
			set
			{
				this.impl.EntityHandling = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00025D82 File Offset: 0x00023F82
		public XmlResolver XmlResolver
		{
			set
			{
				this.impl.XmlResolver = value;
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00025D90 File Offset: 0x00023F90
		public void ResetState()
		{
			this.impl.ResetState();
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00025D9D File Offset: 0x00023F9D
		public TextReader GetRemainder()
		{
			return this.impl.GetRemainder();
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00025DAA File Offset: 0x00023FAA
		public int ReadChars(char[] buffer, int index, int count)
		{
			return this.impl.ReadChars(buffer, index, count);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00025DBA File Offset: 0x00023FBA
		public int ReadBase64(byte[] array, int offset, int len)
		{
			return this.impl.ReadBase64(array, offset, len);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00025DCA File Offset: 0x00023FCA
		public int ReadBinHex(byte[] array, int offset, int len)
		{
			return this.impl.ReadBinHex(array, offset, len);
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00025DDA File Offset: 0x00023FDA
		internal XmlTextReaderImpl Impl
		{
			get
			{
				return this.impl;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00025DE2 File Offset: 0x00023FE2
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this.impl.NamespaceManager;
			}
		}

		// Token: 0x1700020D RID: 525
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00025DEF File Offset: 0x00023FEF
		internal bool XmlValidatingReaderCompatibilityMode
		{
			set
			{
				this.impl.XmlValidatingReaderCompatibilityMode = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00025DFD File Offset: 0x00023FFD
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.impl.DtdInfo;
			}
		}

		// Token: 0x0400036B RID: 875
		private XmlTextReaderImpl impl;
	}
}
