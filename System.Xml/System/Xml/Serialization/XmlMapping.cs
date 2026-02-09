using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000198 RID: 408
	[__DynamicallyInvokable]
	public abstract class XmlMapping
	{
		// Token: 0x06001AE0 RID: 6880 RVA: 0x000772B3 File Offset: 0x000754B3
		internal XmlMapping(TypeScope scope, ElementAccessor accessor) : this(scope, accessor, XmlMappingAccess.Read | XmlMappingAccess.Write)
		{
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000772BE File Offset: 0x000754BE
		internal XmlMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access)
		{
			this.scope = scope;
			this.accessor = accessor;
			this.access = access;
			this.shallow = (scope == null);
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x000772E5 File Offset: 0x000754E5
		internal ElementAccessor Accessor
		{
			get
			{
				return this.accessor;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x000772ED File Offset: 0x000754ED
		internal TypeScope Scope
		{
			get
			{
				return this.scope;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000772F5 File Offset: 0x000754F5
		[__DynamicallyInvokable]
		public string ElementName
		{
			[__DynamicallyInvokable]
			get
			{
				return System.Xml.Serialization.Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00077307 File Offset: 0x00075507
		[__DynamicallyInvokable]
		public string XsdElementName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Accessor.Name;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00077314 File Offset: 0x00075514
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.accessor.Namespace;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00077321 File Offset: 0x00075521
		// (set) Token: 0x06001AE8 RID: 6888 RVA: 0x00077329 File Offset: 0x00075529
		internal bool GenerateSerializer
		{
			get
			{
				return this.generateSerializer;
			}
			set
			{
				this.generateSerializer = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00077332 File Offset: 0x00075532
		internal bool IsReadable
		{
			get
			{
				return (this.access & XmlMappingAccess.Read) > XmlMappingAccess.None;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x0007733F File Offset: 0x0007553F
		internal bool IsWriteable
		{
			get
			{
				return (this.access & XmlMappingAccess.Write) > XmlMappingAccess.None;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0007734C File Offset: 0x0007554C
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x00077354 File Offset: 0x00075554
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0007735D File Offset: 0x0007555D
		[__DynamicallyInvokable]
		public void SetKey(string key)
		{
			this.SetKeyInternal(key);
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x00077366 File Offset: 0x00075566
		internal void SetKeyInternal(string key)
		{
			this.key = key;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00077370 File Offset: 0x00075570
		internal static string GenerateKey(Type type, XmlRootAttribute root, string ns)
		{
			if (root == null)
			{
				root = (XmlRootAttribute)XmlAttributes.GetAttr(type, typeof(XmlRootAttribute));
			}
			return string.Concat(new string[]
			{
				type.FullName,
				":",
				(root == null) ? string.Empty : root.Key,
				":",
				(ns == null) ? string.Empty : ns
			});
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000773DC File Offset: 0x000755DC
		internal string Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x000773E4 File Offset: 0x000755E4
		internal void CheckShallow()
		{
			if (this.shallow)
			{
				throw new InvalidOperationException(Res.GetString("XmlMelformMapping"));
			}
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x00077400 File Offset: 0x00075600
		internal static bool IsShallow(XmlMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i] == null || mappings[i].shallow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000BFA RID: 3066
		private TypeScope scope;

		// Token: 0x04000BFB RID: 3067
		private bool generateSerializer;

		// Token: 0x04000BFC RID: 3068
		private bool isSoap;

		// Token: 0x04000BFD RID: 3069
		private ElementAccessor accessor;

		// Token: 0x04000BFE RID: 3070
		private string key;

		// Token: 0x04000BFF RID: 3071
		private bool shallow;

		// Token: 0x04000C00 RID: 3072
		private XmlMappingAccess access;
	}
}
