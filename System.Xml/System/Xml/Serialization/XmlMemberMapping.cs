using System;
using System.CodeDom.Compiler;

namespace System.Xml.Serialization
{
	// Token: 0x02000199 RID: 409
	public class XmlMemberMapping
	{
		// Token: 0x06001AF3 RID: 6899 RVA: 0x0007742D File Offset: 0x0007562D
		internal XmlMemberMapping(MemberMapping mapping)
		{
			this.mapping = mapping;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0007743C File Offset: 0x0007563C
		internal MemberMapping Mapping
		{
			get
			{
				return this.mapping;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x00077444 File Offset: 0x00075644
		internal Accessor Accessor
		{
			get
			{
				return this.mapping.Accessor;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x00077451 File Offset: 0x00075651
		public bool Any
		{
			get
			{
				return this.Accessor.Any;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x0007745E File Offset: 0x0007565E
		public string ElementName
		{
			get
			{
				return Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x00077470 File Offset: 0x00075670
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x0007747D File Offset: 0x0007567D
		public string Namespace
		{
			get
			{
				return this.Accessor.Namespace;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x0007748A File Offset: 0x0007568A
		public string MemberName
		{
			get
			{
				return this.mapping.Name;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00077497 File Offset: 0x00075697
		public string TypeName
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return string.Empty;
				}
				return this.Accessor.Mapping.TypeName;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x000774BC File Offset: 0x000756BC
		public string TypeNamespace
		{
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return null;
				}
				return this.Accessor.Mapping.Namespace;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000774DD File Offset: 0x000756DD
		public string TypeFullName
		{
			get
			{
				return this.mapping.TypeDesc.FullName;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000774EF File Offset: 0x000756EF
		public bool CheckSpecified
		{
			get
			{
				return this.mapping.CheckSpecified > SpecifiedAccessor.None;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x000774FF File Offset: 0x000756FF
		internal bool IsNullable
		{
			get
			{
				return this.mapping.IsNeedNullable;
			}
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x0007750C File Offset: 0x0007570C
		public string GenerateTypeName(CodeDomProvider codeProvider)
		{
			return this.mapping.GetTypeName(codeProvider);
		}

		// Token: 0x04000C01 RID: 3073
		private MemberMapping mapping;
	}
}
