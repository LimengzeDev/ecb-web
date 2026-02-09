using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000E0 RID: 224
	internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003B0A0 File Offset: 0x000392A0
		internal XmlValidatingReaderImpl(XmlReader reader)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this.outerReader = this;
			this.coreReader = reader;
			this.coreReaderNSResolver = (reader as IXmlNamespaceResolver);
			this.coreReaderImpl = (reader as XmlTextReaderImpl);
			if (this.coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this.coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this.coreReaderImpl == null)
			{
				throw new ArgumentException(Res.GetString("Arg_ExpectingXmlTextReader"), "reader");
			}
			this.coreReaderImpl.EntityHandling = EntityHandling.ExpandEntities;
			this.coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this.processIdentityConstraints = true;
			this.schemaCollection = new XmlSchemaCollection(this.coreReader.NameTable);
			this.schemaCollection.XmlResolver = this.GetResolver();
			this.eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			this.coreReaderImpl.ValidationEventHandling = this.eventHandling;
			this.coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this.validationType = ValidationType.Auto;
			this.SetupValidation(ValidationType.Auto);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0003B1B8 File Offset: 0x000393B8
		internal XmlValidatingReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context) : this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this.coreReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = this.GetResolver().ResolveUri(null, this.coreReader.BaseURI);
			}
			if (context != null)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this.parserContext = context;
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0003B21C File Offset: 0x0003941C
		internal XmlValidatingReaderImpl(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context) : this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this.coreReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = this.GetResolver().ResolveUri(null, this.coreReader.BaseURI);
			}
			if (context != null)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this.parserContext = context;
			}
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0003B280 File Offset: 0x00039480
		internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this.outerReader = this;
			this.coreReader = reader;
			this.coreReaderImpl = (reader as XmlTextReaderImpl);
			if (this.coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this.coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this.coreReaderImpl == null)
			{
				throw new ArgumentException(Res.GetString("Arg_ExpectingXmlTextReader"), "reader");
			}
			this.coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this.coreReaderNSResolver = (reader as IXmlNamespaceResolver);
			this.processIdentityConstraints = processIdentityConstraints;
			this.schemaCollection = new XmlSchemaCollection(this.coreReader.NameTable);
			this.schemaCollection.XmlResolver = this.GetResolver();
			this.eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			if (settingsEventHandler != null)
			{
				this.eventHandling.AddHandler(settingsEventHandler);
			}
			this.coreReaderImpl.ValidationEventHandling = this.eventHandling;
			this.coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this.validationType = ValidationType.DTD;
			this.SetupValidation(ValidationType.DTD);
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0003B398 File Offset: 0x00039598
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings;
				if (this.coreReaderImpl.V1Compat)
				{
					xmlReaderSettings = null;
				}
				else
				{
					xmlReaderSettings = this.coreReader.Settings;
				}
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.ValidationType = ValidationType.DTD;
				if (!this.processIdentityConstraints)
				{
					xmlReaderSettings.ValidationFlags &= ~XmlSchemaValidationFlags.ProcessIdentityConstraints;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0003B3FA File Offset: 0x000395FA
		public override XmlNodeType NodeType
		{
			get
			{
				return this.coreReader.NodeType;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0003B407 File Offset: 0x00039607
		public override string Name
		{
			get
			{
				return this.coreReader.Name;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0003B414 File Offset: 0x00039614
		public override string LocalName
		{
			get
			{
				return this.coreReader.LocalName;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0003B421 File Offset: 0x00039621
		public override string NamespaceURI
		{
			get
			{
				return this.coreReader.NamespaceURI;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0003B42E File Offset: 0x0003962E
		public override string Prefix
		{
			get
			{
				return this.coreReader.Prefix;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003B43B File Offset: 0x0003963B
		public override bool HasValue
		{
			get
			{
				return this.coreReader.HasValue;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0003B448 File Offset: 0x00039648
		public override string Value
		{
			get
			{
				return this.coreReader.Value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0003B455 File Offset: 0x00039655
		public override int Depth
		{
			get
			{
				return this.coreReader.Depth;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0003B462 File Offset: 0x00039662
		public override string BaseURI
		{
			get
			{
				return this.coreReader.BaseURI;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0003B46F File Offset: 0x0003966F
		public override bool IsEmptyElement
		{
			get
			{
				return this.coreReader.IsEmptyElement;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0003B47C File Offset: 0x0003967C
		public override bool IsDefault
		{
			get
			{
				return this.coreReader.IsDefault;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0003B489 File Offset: 0x00039689
		public override char QuoteChar
		{
			get
			{
				return this.coreReader.QuoteChar;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0003B496 File Offset: 0x00039696
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.coreReader.XmlSpace;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0003B4A3 File Offset: 0x000396A3
		public override string XmlLang
		{
			get
			{
				return this.coreReader.XmlLang;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003B4B0 File Offset: 0x000396B0
		public override ReadState ReadState
		{
			get
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.Init)
				{
					return this.coreReader.ReadState;
				}
				return ReadState.Initial;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0003B4C8 File Offset: 0x000396C8
		public override bool EOF
		{
			get
			{
				return this.coreReader.EOF;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003B4D5 File Offset: 0x000396D5
		public override XmlNameTable NameTable
		{
			get
			{
				return this.coreReader.NameTable;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0003B4E2 File Offset: 0x000396E2
		internal Encoding Encoding
		{
			get
			{
				return this.coreReaderImpl.Encoding;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x0003B4EF File Offset: 0x000396EF
		public override int AttributeCount
		{
			get
			{
				return this.coreReader.AttributeCount;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003B4FC File Offset: 0x000396FC
		public override string GetAttribute(string name)
		{
			return this.coreReader.GetAttribute(name);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0003B50A File Offset: 0x0003970A
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.coreReader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0003B519 File Offset: 0x00039719
		public override string GetAttribute(int i)
		{
			return this.coreReader.GetAttribute(i);
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0003B527 File Offset: 0x00039727
		public override bool MoveToAttribute(string name)
		{
			if (!this.coreReader.MoveToAttribute(name))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003B541 File Offset: 0x00039741
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (!this.coreReader.MoveToAttribute(localName, namespaceURI))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0003B55C File Offset: 0x0003975C
		public override void MoveToAttribute(int i)
		{
			this.coreReader.MoveToAttribute(i);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0003B571 File Offset: 0x00039771
		public override bool MoveToFirstAttribute()
		{
			if (!this.coreReader.MoveToFirstAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003B58A File Offset: 0x0003978A
		public override bool MoveToNextAttribute()
		{
			if (!this.coreReader.MoveToNextAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0003B5A3 File Offset: 0x000397A3
		public override bool MoveToElement()
		{
			if (!this.coreReader.MoveToElement())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0003B5BC File Offset: 0x000397BC
		public override bool Read()
		{
			switch (this.parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this.coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ParseDtdFromParserContext();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ResolveEntityInternally();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			if (this.coreReader.Read())
			{
				this.ProcessCoreReaderEvent();
				return true;
			}
			this.validator.CompleteValidation();
			return false;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0003B668 File Offset: 0x00039868
		public override void Close()
		{
			this.coreReader.Close();
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0003B67C File Offset: 0x0003987C
		public override string LookupNamespace(string prefix)
		{
			return this.coreReaderImpl.LookupNamespace(prefix);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0003B68A File Offset: 0x0003988A
		public override bool ReadAttributeValue()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
			}
			if (!this.coreReader.ReadAttributeValue())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0003B6BE File Offset: 0x000398BE
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003B6C4 File Offset: 0x000398C4
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this.readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0003B71C File Offset: 0x0003991C
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this.readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0003B774 File Offset: 0x00039974
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this.readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0003B7CC File Offset: 0x000399CC
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int result = this.readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return result;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0003B822 File Offset: 0x00039A22
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0003B825 File Offset: 0x00039A25
		public override void ResolveEntity()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			}
			this.coreReader.ResolveEntity();
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0003B842 File Offset: 0x00039A42
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x0003B84A File Offset: 0x00039A4A
		internal XmlReader OuterReader
		{
			get
			{
				return this.outerReader;
			}
			set
			{
				this.outerReader = value;
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003B853 File Offset: 0x00039A53
		internal void MoveOffEntityReference()
		{
			if (this.outerReader.NodeType == XmlNodeType.EntityReference && this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally && !this.outerReader.Read())
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0003B889 File Offset: 0x00039A89
		public override string ReadString()
		{
			this.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0003B897 File Offset: 0x00039A97
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0003B89A File Offset: 0x00039A9A
		public int LineNumber
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LineNumber;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0003B8AC File Offset: 0x00039AAC
		public int LinePosition
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LinePosition;
			}
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003B8BE File Offset: 0x00039ABE
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.GetNamespacesInScope(scope);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0003B8C7 File Offset: 0x00039AC7
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003B8D0 File Offset: 0x00039AD0
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.LookupPrefix(namespaceName);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0003B8D9 File Offset: 0x00039AD9
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.coreReaderNSResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0003B8E7 File Offset: 0x00039AE7
		internal string LookupPrefix(string namespaceName)
		{
			return this.coreReaderNSResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000DFB RID: 3579 RVA: 0x0003B8F5 File Offset: 0x00039AF5
		// (remove) Token: 0x06000DFC RID: 3580 RVA: 0x0003B903 File Offset: 0x00039B03
		internal event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this.eventHandling.AddHandler(value);
			}
			remove
			{
				this.eventHandling.RemoveHandler(value);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0003B914 File Offset: 0x00039B14
		internal object SchemaType
		{
			get
			{
				if (this.validationType == ValidationType.None)
				{
					return null;
				}
				XmlSchemaType xmlSchemaType = this.coreReaderImpl.InternalSchemaType as XmlSchemaType;
				if (xmlSchemaType != null && xmlSchemaType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return xmlSchemaType.Datatype;
				}
				return this.coreReaderImpl.InternalSchemaType;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0003B968 File Offset: 0x00039B68
		internal XmlReader Reader
		{
			get
			{
				return this.coreReader;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0003B970 File Offset: 0x00039B70
		internal XmlTextReaderImpl ReaderImpl
		{
			get
			{
				return this.coreReaderImpl;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0003B978 File Offset: 0x00039B78
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x0003B980 File Offset: 0x00039B80
		internal ValidationType ValidationType
		{
			get
			{
				return this.validationType;
			}
			set
			{
				if (this.ReadState != ReadState.Initial)
				{
					throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
				}
				this.validationType = value;
				this.SetupValidation(value);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0003B9A8 File Offset: 0x00039BA8
		internal XmlSchemaCollection Schemas
		{
			get
			{
				return this.schemaCollection;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0003B9B0 File Offset: 0x00039BB0
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x0003B9BD File Offset: 0x00039BBD
		internal EntityHandling EntityHandling
		{
			get
			{
				return this.coreReaderImpl.EntityHandling;
			}
			set
			{
				this.coreReaderImpl.EntityHandling = value;
			}
		}

		// Token: 0x1700029A RID: 666
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0003B9CB File Offset: 0x00039BCB
		internal XmlResolver XmlResolver
		{
			set
			{
				this.coreReaderImpl.XmlResolver = value;
				this.validator.XmlResolver = value;
				this.schemaCollection.XmlResolver = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0003B9F1 File Offset: 0x00039BF1
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x0003B9FE File Offset: 0x00039BFE
		internal bool Namespaces
		{
			get
			{
				return this.coreReaderImpl.Namespaces;
			}
			set
			{
				this.coreReaderImpl.Namespaces = value;
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0003BA0C File Offset: 0x00039C0C
		public object ReadTypedValue()
		{
			if (this.validationType == ValidationType.None)
			{
				return null;
			}
			XmlNodeType nodeType = this.outerReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType == XmlNodeType.Attribute)
				{
					return this.coreReaderImpl.InternalTypedValue;
				}
				if (nodeType == XmlNodeType.EndElement)
				{
					return null;
				}
				if (this.coreReaderImpl.V1Compat)
				{
					return null;
				}
				return this.Value;
			}
			else
			{
				if (this.SchemaType == null)
				{
					return null;
				}
				XmlSchemaDatatype xmlSchemaDatatype = (this.SchemaType is XmlSchemaDatatype) ? ((XmlSchemaDatatype)this.SchemaType) : ((XmlSchemaType)this.SchemaType).Datatype;
				if (xmlSchemaDatatype != null)
				{
					if (!this.outerReader.IsEmptyElement)
					{
						while (this.outerReader.Read())
						{
							XmlNodeType nodeType2 = this.outerReader.NodeType;
							if (nodeType2 != XmlNodeType.CDATA && nodeType2 != XmlNodeType.Text && nodeType2 != XmlNodeType.Whitespace && nodeType2 != XmlNodeType.SignificantWhitespace && nodeType2 != XmlNodeType.Comment && nodeType2 != XmlNodeType.ProcessingInstruction)
							{
								if (this.outerReader.NodeType != XmlNodeType.EndElement)
								{
									throw new XmlException("Xml_InvalidNodeType", this.outerReader.NodeType.ToString());
								}
								goto IL_F5;
							}
						}
						throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
					}
					IL_F5:
					return this.coreReaderImpl.InternalTypedValue;
				}
				return null;
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0003BB34 File Offset: 0x00039D34
		private void ParseDtdFromParserContext()
		{
			if (this.parserContext.DocTypeName == null || this.parserContext.DocTypeName.Length == 0)
			{
				return;
			}
			IDtdParser dtdParser = DtdParser.Create();
			XmlTextReaderImpl.DtdParserProxy adapter = new XmlTextReaderImpl.DtdParserProxy(this.coreReaderImpl);
			IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(this.parserContext.BaseURI, this.parserContext.DocTypeName, this.parserContext.PublicId, this.parserContext.SystemId, this.parserContext.InternalSubset, adapter);
			this.coreReaderImpl.SetDtdInfo(dtdInfo);
			this.ValidateDtd();
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003BBC4 File Offset: 0x00039DC4
		private void ValidateDtd()
		{
			IDtdInfo dtdInfo = this.coreReaderImpl.DtdInfo;
			if (dtdInfo != null)
			{
				switch (this.validationType)
				{
				case ValidationType.None:
				case ValidationType.DTD:
					break;
				case ValidationType.Auto:
					this.SetupValidation(ValidationType.DTD);
					break;
				default:
					return;
				}
				this.validator.DtdInfo = dtdInfo;
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003BC10 File Offset: 0x00039E10
		private void ResolveEntityInternally()
		{
			int depth = this.coreReader.Depth;
			this.outerReader.ResolveEntity();
			while (this.outerReader.Read() && this.coreReader.Depth > depth)
			{
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0003BC50 File Offset: 0x00039E50
		private void SetupValidation(ValidationType valType)
		{
			this.validator = BaseValidator.CreateInstance(valType, this, this.schemaCollection, this.eventHandling, this.processIdentityConstraints);
			XmlResolver resolver = this.GetResolver();
			this.validator.XmlResolver = resolver;
			if (this.outerReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = ((resolver == null) ? new Uri(this.outerReader.BaseURI, UriKind.RelativeOrAbsolute) : resolver.ResolveUri(null, this.outerReader.BaseURI));
			}
			this.coreReaderImpl.ValidationEventHandling = ((this.validationType == ValidationType.None) ? null : this.eventHandling);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003BCF4 File Offset: 0x00039EF4
		private XmlResolver GetResolver()
		{
			XmlResolver resolver = this.coreReaderImpl.GetResolver();
			if (resolver == null && !this.coreReaderImpl.IsResolverSet && !XmlReaderSettings.EnableLegacyXmlSettings())
			{
				if (XmlValidatingReaderImpl.s_tempResolver == null)
				{
					XmlValidatingReaderImpl.s_tempResolver = new XmlUrlResolver();
				}
				return XmlValidatingReaderImpl.s_tempResolver;
			}
			return resolver;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003BD3C File Offset: 0x00039F3C
		private void ProcessCoreReaderEvent()
		{
			XmlNodeType nodeType = this.coreReader.NodeType;
			if (nodeType != XmlNodeType.EntityReference)
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.ValidateDtd();
					return;
				}
				if (nodeType == XmlNodeType.Whitespace && (this.coreReader.Depth > 0 || this.coreReaderImpl.FragmentType != XmlNodeType.Document) && this.validator.PreserveWhitespace)
				{
					this.coreReaderImpl.ChangeCurrentNodeType(XmlNodeType.SignificantWhitespace);
				}
			}
			else
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally;
			}
			this.coreReaderImpl.InternalSchemaType = null;
			this.coreReaderImpl.InternalTypedValue = null;
			this.validator.Validate();
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0003BDCD File Offset: 0x00039FCD
		internal void Close(bool closeStream)
		{
			this.coreReaderImpl.Close(closeStream);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0003BDE2 File Offset: 0x00039FE2
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x0003BDEA File Offset: 0x00039FEA
		internal BaseValidator Validator
		{
			get
			{
				return this.validator;
			}
			set
			{
				this.validator = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0003BDF3 File Offset: 0x00039FF3
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this.coreReaderImpl.NamespaceManager;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0003BE00 File Offset: 0x0003A000
		internal bool StandAlone
		{
			get
			{
				return this.coreReaderImpl.StandAlone;
			}
		}

		// Token: 0x1700029F RID: 671
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0003BE0D File Offset: 0x0003A00D
		internal object SchemaTypeObject
		{
			set
			{
				this.coreReaderImpl.InternalSchemaType = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0003BE1B File Offset: 0x0003A01B
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0003BE28 File Offset: 0x0003A028
		internal object TypedValueObject
		{
			get
			{
				return this.coreReaderImpl.InternalTypedValue;
			}
			set
			{
				this.coreReaderImpl.InternalTypedValue = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0003BE36 File Offset: 0x0003A036
		internal bool Normalization
		{
			get
			{
				return this.coreReaderImpl.Normalization;
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003BE43 File Offset: 0x0003A043
		internal bool AddDefaultAttribute(SchemaAttDef attdef)
		{
			return this.coreReaderImpl.AddDefaultAttributeNonDtd(attdef);
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0003BE51 File Offset: 0x0003A051
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.coreReaderImpl.DtdInfo;
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003BE60 File Offset: 0x0003A060
		internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
		{
			SchemaAttDef schemaAttDef = defaultAttribute as SchemaAttDef;
			if (schemaAttDef == null)
			{
				return;
			}
			if (!schemaAttDef.DefaultValueChecked)
			{
				SchemaInfo schemaInfo = coreReader.DtdInfo as SchemaInfo;
				if (schemaInfo == null)
				{
					return;
				}
				DtdValidator.CheckDefaultValue(schemaAttDef, schemaInfo, this.eventHandling, coreReader.BaseURI);
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003BEA3 File Offset: 0x0003A0A3
		public override Task<string> GetValueAsync()
		{
			return this.coreReader.GetValueAsync();
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0003BEB0 File Offset: 0x0003A0B0
		public override async Task<bool> ReadAsync()
		{
			switch (this.parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this.coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.ParseDtdFromParserContextAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.ResolveEntityInternallyAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.readBinaryHelper.FinishAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			bool flag = await this.coreReader.ReadAsync().ConfigureAwait(false);
			bool result;
			if (flag)
			{
				this.ProcessCoreReaderEvent();
				result = true;
			}
			else
			{
				this.validator.CompleteValidation();
				result = false;
			}
			return result;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003BEF8 File Offset: 0x0003A0F8
		public override async Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			int result;
			if (this.ReadState != ReadState.Interactive)
			{
				result = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num = await this.readBinaryHelper.ReadContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				int num2 = num;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				result = num2;
			}
			return result;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0003BF58 File Offset: 0x0003A158
		public override async Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			int result;
			if (this.ReadState != ReadState.Interactive)
			{
				result = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num = await this.readBinaryHelper.ReadContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				int num2 = num;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				result = num2;
			}
			return result;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0003BFB8 File Offset: 0x0003A1B8
		public override async Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			int result;
			if (this.ReadState != ReadState.Interactive)
			{
				result = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num = await this.readBinaryHelper.ReadElementContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				int num2 = num;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				result = num2;
			}
			return result;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0003C018 File Offset: 0x0003A218
		public override async Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			int result;
			if (this.ReadState != ReadState.Interactive)
			{
				result = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num = await this.readBinaryHelper.ReadElementContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				int num2 = num;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				result = num2;
			}
			return result;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003C078 File Offset: 0x0003A278
		internal async Task MoveOffEntityReferenceAsync()
		{
			if (this.outerReader.NodeType == XmlNodeType.EntityReference && this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.outerReader.ReadAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
				}
				if (!configuredTaskAwaiter.GetResult())
				{
					throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
				}
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0003C0C0 File Offset: 0x0003A2C0
		public async Task<object> ReadTypedValueAsync()
		{
			object result;
			if (this.validationType == ValidationType.None)
			{
				result = null;
			}
			else
			{
				XmlNodeType nodeType = this.outerReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							if (this.coreReaderImpl.V1Compat)
							{
								result = null;
							}
							else
							{
								result = await this.GetValueAsync().ConfigureAwait(false);
							}
						}
						else
						{
							result = null;
						}
					}
					else
					{
						result = this.coreReaderImpl.InternalTypedValue;
					}
				}
				else if (this.SchemaType == null)
				{
					result = null;
				}
				else
				{
					XmlSchemaDatatype xmlSchemaDatatype = (this.SchemaType is XmlSchemaDatatype) ? ((XmlSchemaDatatype)this.SchemaType) : ((XmlSchemaType)this.SchemaType).Datatype;
					if (xmlSchemaDatatype != null)
					{
						if (!this.outerReader.IsEmptyElement)
						{
							for (;;)
							{
								ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.outerReader.ReadAsync().ConfigureAwait(false).GetAwaiter();
								if (!configuredTaskAwaiter.IsCompleted)
								{
									await configuredTaskAwaiter;
									ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
									configuredTaskAwaiter = configuredTaskAwaiter2;
									configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
								}
								if (!configuredTaskAwaiter.GetResult())
								{
									break;
								}
								XmlNodeType nodeType2 = this.outerReader.NodeType;
								if (nodeType2 != XmlNodeType.CDATA && nodeType2 != XmlNodeType.Text && nodeType2 != XmlNodeType.Whitespace && nodeType2 != XmlNodeType.SignificantWhitespace && nodeType2 != XmlNodeType.Comment && nodeType2 != XmlNodeType.ProcessingInstruction)
								{
									goto Block_15;
								}
							}
							throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
							Block_15:
							if (this.outerReader.NodeType != XmlNodeType.EndElement)
							{
								throw new XmlException("Xml_InvalidNodeType", this.outerReader.NodeType.ToString());
							}
						}
						result = this.coreReaderImpl.InternalTypedValue;
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0003C108 File Offset: 0x0003A308
		private async Task ParseDtdFromParserContextAsync()
		{
			if (this.parserContext.DocTypeName != null && this.parserContext.DocTypeName.Length != 0)
			{
				IDtdParser dtdParser = DtdParser.Create();
				XmlTextReaderImpl.DtdParserProxy adapter = new XmlTextReaderImpl.DtdParserProxy(this.coreReaderImpl);
				IDtdInfo dtdInfo = await dtdParser.ParseFreeFloatingDtdAsync(this.parserContext.BaseURI, this.parserContext.DocTypeName, this.parserContext.PublicId, this.parserContext.SystemId, this.parserContext.InternalSubset, adapter).ConfigureAwait(false);
				IDtdInfo dtdInfo2 = dtdInfo;
				this.coreReaderImpl.SetDtdInfo(dtdInfo2);
				this.ValidateDtd();
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0003C150 File Offset: 0x0003A350
		private async Task ResolveEntityInternallyAsync()
		{
			int initialDepth = this.coreReader.Depth;
			this.outerReader.ResolveEntity();
			bool flag;
			do
			{
				flag = await this.outerReader.ReadAsync().ConfigureAwait(false);
			}
			while (flag && this.coreReader.Depth > initialDepth);
		}

		// Token: 0x0400040E RID: 1038
		private XmlReader coreReader;

		// Token: 0x0400040F RID: 1039
		private XmlTextReaderImpl coreReaderImpl;

		// Token: 0x04000410 RID: 1040
		private IXmlNamespaceResolver coreReaderNSResolver;

		// Token: 0x04000411 RID: 1041
		private ValidationType validationType;

		// Token: 0x04000412 RID: 1042
		private BaseValidator validator;

		// Token: 0x04000413 RID: 1043
		private XmlSchemaCollection schemaCollection;

		// Token: 0x04000414 RID: 1044
		private bool processIdentityConstraints;

		// Token: 0x04000415 RID: 1045
		private XmlValidatingReaderImpl.ParsingFunction parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Init;

		// Token: 0x04000416 RID: 1046
		private XmlValidatingReaderImpl.ValidationEventHandling eventHandling;

		// Token: 0x04000417 RID: 1047
		private XmlParserContext parserContext;

		// Token: 0x04000418 RID: 1048
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x04000419 RID: 1049
		private XmlReader outerReader;

		// Token: 0x0400041A RID: 1050
		private static XmlResolver s_tempResolver;

		// Token: 0x020003E8 RID: 1000
		private enum ParsingFunction
		{
			// Token: 0x04001A37 RID: 6711
			Read,
			// Token: 0x04001A38 RID: 6712
			Init,
			// Token: 0x04001A39 RID: 6713
			ParseDtdFromContext,
			// Token: 0x04001A3A RID: 6714
			ResolveEntityInternally,
			// Token: 0x04001A3B RID: 6715
			InReadBinaryContent,
			// Token: 0x04001A3C RID: 6716
			ReaderClosed,
			// Token: 0x04001A3D RID: 6717
			Error,
			// Token: 0x04001A3E RID: 6718
			None
		}

		// Token: 0x020003E9 RID: 1001
		internal class ValidationEventHandling : IValidationEventHandling
		{
			// Token: 0x06002F9C RID: 12188 RVA: 0x0010A5BA File Offset: 0x001087BA
			internal ValidationEventHandling(XmlValidatingReaderImpl reader)
			{
				this.reader = reader;
			}

			// Token: 0x17000A3E RID: 2622
			// (get) Token: 0x06002F9D RID: 12189 RVA: 0x0010A5C9 File Offset: 0x001087C9
			object IValidationEventHandling.EventHandler
			{
				get
				{
					return this.eventHandler;
				}
			}

			// Token: 0x06002F9E RID: 12190 RVA: 0x0010A5D1 File Offset: 0x001087D1
			void IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity)
			{
				if (this.eventHandler != null)
				{
					this.eventHandler(this.reader, new ValidationEventArgs((XmlSchemaException)exception, severity));
					return;
				}
				if (this.reader.ValidationType != ValidationType.None && severity == XmlSeverityType.Error)
				{
					throw exception;
				}
			}

			// Token: 0x06002F9F RID: 12191 RVA: 0x0010A60B File Offset: 0x0010880B
			internal void AddHandler(ValidationEventHandler handler)
			{
				this.eventHandler = (ValidationEventHandler)Delegate.Combine(this.eventHandler, handler);
			}

			// Token: 0x06002FA0 RID: 12192 RVA: 0x0010A624 File Offset: 0x00108824
			internal void RemoveHandler(ValidationEventHandler handler)
			{
				this.eventHandler = (ValidationEventHandler)Delegate.Remove(this.eventHandler, handler);
			}

			// Token: 0x04001A3F RID: 6719
			private XmlValidatingReaderImpl reader;

			// Token: 0x04001A40 RID: 6720
			private ValidationEventHandler eventHandler;
		}
	}
}
