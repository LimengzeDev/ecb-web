using System;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002A2 RID: 674
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class XmlSchemaObject
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x000CFB10 File Offset: 0x000CDD10
		// (set) Token: 0x0600273C RID: 10044 RVA: 0x000CFB18 File Offset: 0x000CDD18
		[XmlIgnore]
		public int LineNumber
		{
			get
			{
				return this.lineNum;
			}
			set
			{
				this.lineNum = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x000CFB21 File Offset: 0x000CDD21
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x000CFB29 File Offset: 0x000CDD29
		[XmlIgnore]
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
			set
			{
				this.linePos = value;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x000CFB32 File Offset: 0x000CDD32
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x000CFB3A File Offset: 0x000CDD3A
		[XmlIgnore]
		public string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
			set
			{
				this.sourceUri = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x000CFB43 File Offset: 0x000CDD43
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x000CFB4B File Offset: 0x000CDD4B
		[XmlIgnore]
		public XmlSchemaObject Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x000CFB54 File Offset: 0x000CDD54
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x000CFB6F File Offset: 0x000CDD6F
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			get
			{
				if (this.namespaces == null)
				{
					this.namespaces = new XmlSerializerNamespaces();
				}
				return this.namespaces;
			}
			set
			{
				this.namespaces = value;
			}
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x000CFB78 File Offset: 0x000CDD78
		internal virtual void OnAdd(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000CFB7A File Offset: 0x000CDD7A
		internal virtual void OnRemove(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x000CFB7C File Offset: 0x000CDD7C
		internal virtual void OnClear(XmlSchemaObjectCollection container)
		{
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002748 RID: 10056 RVA: 0x000CFB7E File Offset: 0x000CDD7E
		// (set) Token: 0x06002749 RID: 10057 RVA: 0x000CFB81 File Offset: 0x000CDD81
		[XmlIgnore]
		internal virtual string IdAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x000CFB83 File Offset: 0x000CDD83
		internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x000CFB85 File Offset: 0x000CDD85
		internal virtual void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x000CFB87 File Offset: 0x000CDD87
		// (set) Token: 0x0600274D RID: 10061 RVA: 0x000CFB8A File Offset: 0x000CDD8A
		[XmlIgnore]
		internal virtual string NameAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x000CFB8C File Offset: 0x000CDD8C
		// (set) Token: 0x0600274F RID: 10063 RVA: 0x000CFB94 File Offset: 0x000CDD94
		[XmlIgnore]
		internal bool IsProcessing
		{
			get
			{
				return this.isProcessing;
			}
			set
			{
				this.isProcessing = value;
			}
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000CFB9D File Offset: 0x000CDD9D
		internal virtual XmlSchemaObject Clone()
		{
			return (XmlSchemaObject)base.MemberwiseClone();
		}

		// Token: 0x0400111E RID: 4382
		private int lineNum;

		// Token: 0x0400111F RID: 4383
		private int linePos;

		// Token: 0x04001120 RID: 4384
		private string sourceUri;

		// Token: 0x04001121 RID: 4385
		private XmlSerializerNamespaces namespaces;

		// Token: 0x04001122 RID: 4386
		private XmlSchemaObject parent;

		// Token: 0x04001123 RID: 4387
		private bool isProcessing;
	}
}
