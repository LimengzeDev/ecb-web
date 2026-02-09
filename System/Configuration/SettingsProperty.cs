using System;

namespace System.Configuration
{
	// Token: 0x020000A9 RID: 169
	public class SettingsProperty
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00022FBA File Offset: 0x000211BA
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00022FC2 File Offset: 0x000211C2
		public virtual string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00022FCB File Offset: 0x000211CB
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00022FD3 File Offset: 0x000211D3
		public virtual bool IsReadOnly
		{
			get
			{
				return this._IsReadOnly;
			}
			set
			{
				this._IsReadOnly = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00022FDC File Offset: 0x000211DC
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x00022FE4 File Offset: 0x000211E4
		public virtual object DefaultValue
		{
			get
			{
				return this._DefaultValue;
			}
			set
			{
				this._DefaultValue = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00022FED File Offset: 0x000211ED
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00022FF5 File Offset: 0x000211F5
		public virtual Type PropertyType
		{
			get
			{
				return this._PropertyType;
			}
			set
			{
				this._PropertyType = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00022FFE File Offset: 0x000211FE
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00023006 File Offset: 0x00021206
		public virtual SettingsSerializeAs SerializeAs
		{
			get
			{
				return this._SerializeAs;
			}
			set
			{
				this._SerializeAs = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0002300F File Offset: 0x0002120F
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00023017 File Offset: 0x00021217
		public virtual SettingsProvider Provider
		{
			get
			{
				return this._Provider;
			}
			set
			{
				this._Provider = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00023020 File Offset: 0x00021220
		public virtual SettingsAttributeDictionary Attributes
		{
			get
			{
				return this._Attributes;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00023028 File Offset: 0x00021228
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00023030 File Offset: 0x00021230
		public bool ThrowOnErrorDeserializing
		{
			get
			{
				return this._ThrowOnErrorDeserializing;
			}
			set
			{
				this._ThrowOnErrorDeserializing = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00023039 File Offset: 0x00021239
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00023041 File Offset: 0x00021241
		public bool ThrowOnErrorSerializing
		{
			get
			{
				return this._ThrowOnErrorSerializing;
			}
			set
			{
				this._ThrowOnErrorSerializing = value;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0002304A File Offset: 0x0002124A
		public SettingsProperty(string name)
		{
			this._Name = name;
			this._Attributes = new SettingsAttributeDictionary();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00023064 File Offset: 0x00021264
		public SettingsProperty(string name, Type propertyType, SettingsProvider provider, bool isReadOnly, object defaultValue, SettingsSerializeAs serializeAs, SettingsAttributeDictionary attributes, bool throwOnErrorDeserializing, bool throwOnErrorSerializing)
		{
			this._Name = name;
			this._PropertyType = propertyType;
			this._Provider = provider;
			this._IsReadOnly = isReadOnly;
			this._DefaultValue = defaultValue;
			this._SerializeAs = serializeAs;
			this._Attributes = attributes;
			this._ThrowOnErrorDeserializing = throwOnErrorDeserializing;
			this._ThrowOnErrorSerializing = throwOnErrorSerializing;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x000230BC File Offset: 0x000212BC
		public SettingsProperty(SettingsProperty propertyToCopy)
		{
			this._Name = propertyToCopy.Name;
			this._IsReadOnly = propertyToCopy.IsReadOnly;
			this._DefaultValue = propertyToCopy.DefaultValue;
			this._SerializeAs = propertyToCopy.SerializeAs;
			this._Provider = propertyToCopy.Provider;
			this._PropertyType = propertyToCopy.PropertyType;
			this._ThrowOnErrorDeserializing = propertyToCopy.ThrowOnErrorDeserializing;
			this._ThrowOnErrorSerializing = propertyToCopy.ThrowOnErrorSerializing;
			this._Attributes = new SettingsAttributeDictionary(propertyToCopy.Attributes);
		}

		// Token: 0x04000C43 RID: 3139
		private string _Name;

		// Token: 0x04000C44 RID: 3140
		private bool _IsReadOnly;

		// Token: 0x04000C45 RID: 3141
		private object _DefaultValue;

		// Token: 0x04000C46 RID: 3142
		private SettingsSerializeAs _SerializeAs;

		// Token: 0x04000C47 RID: 3143
		private SettingsProvider _Provider;

		// Token: 0x04000C48 RID: 3144
		private SettingsAttributeDictionary _Attributes;

		// Token: 0x04000C49 RID: 3145
		private Type _PropertyType;

		// Token: 0x04000C4A RID: 3146
		private bool _ThrowOnErrorDeserializing;

		// Token: 0x04000C4B RID: 3147
		private bool _ThrowOnErrorSerializing;
	}
}
