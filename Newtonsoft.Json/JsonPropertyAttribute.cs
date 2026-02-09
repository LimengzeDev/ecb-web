using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200006B RID: 107
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00010A0B File Offset: 0x0000EC0B
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00010A13 File Offset: 0x0000EC13
		public Type ItemConverterType { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00010A1C File Offset: 0x0000EC1C
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00010A42 File Offset: 0x0000EC42
		public NullValueHandling NullValueHandling
		{
			get
			{
				NullValueHandling? nullValueHandling = this._nullValueHandling;
				if (nullValueHandling == null)
				{
					return NullValueHandling.Include;
				}
				return nullValueHandling.GetValueOrDefault();
			}
			set
			{
				this._nullValueHandling = new NullValueHandling?(value);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00010A50 File Offset: 0x0000EC50
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00010A76 File Offset: 0x0000EC76
		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				DefaultValueHandling? defaultValueHandling = this._defaultValueHandling;
				if (defaultValueHandling == null)
				{
					return DefaultValueHandling.Include;
				}
				return defaultValueHandling.GetValueOrDefault();
			}
			set
			{
				this._defaultValueHandling = new DefaultValueHandling?(value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00010A84 File Offset: 0x0000EC84
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00010AAA File Offset: 0x0000ECAA
		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? referenceLoopHandling = this._referenceLoopHandling;
				if (referenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return referenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._referenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00010ADE File Offset: 0x0000ECDE
		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				ObjectCreationHandling? objectCreationHandling = this._objectCreationHandling;
				if (objectCreationHandling == null)
				{
					return ObjectCreationHandling.Auto;
				}
				return objectCreationHandling.GetValueOrDefault();
			}
			set
			{
				this._objectCreationHandling = new ObjectCreationHandling?(value);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00010AEC File Offset: 0x0000ECEC
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00010B12 File Offset: 0x0000ED12
		public TypeNameHandling TypeNameHandling
		{
			get
			{
				TypeNameHandling? typeNameHandling = this._typeNameHandling;
				if (typeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return typeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._typeNameHandling = new TypeNameHandling?(value);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00010B20 File Offset: 0x0000ED20
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00010B46 File Offset: 0x0000ED46
		public bool IsReference
		{
			get
			{
				return this._isReference ?? false;
			}
			set
			{
				this._isReference = new bool?(value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00010B54 File Offset: 0x0000ED54
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00010B7A File Offset: 0x0000ED7A
		public int Order
		{
			get
			{
				int? order = this._order;
				if (order == null)
				{
					return 0;
				}
				return order.GetValueOrDefault();
			}
			set
			{
				this._order = new int?(value);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00010B88 File Offset: 0x0000ED88
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00010BAE File Offset: 0x0000EDAE
		public Required Required
		{
			get
			{
				Required? required = this._required;
				if (required == null)
				{
					return Required.Default;
				}
				return required.GetValueOrDefault();
			}
			set
			{
				this._required = new Required?(value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00010BBC File Offset: 0x0000EDBC
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		public string PropertyName { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00010BD0 File Offset: 0x0000EDD0
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00010BF6 File Offset: 0x0000EDF6
		public ReferenceLoopHandling ItemReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? itemReferenceLoopHandling = this._itemReferenceLoopHandling;
				if (itemReferenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return itemReferenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._itemReferenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00010C04 File Offset: 0x0000EE04
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00010C2A File Offset: 0x0000EE2A
		public TypeNameHandling ItemTypeNameHandling
		{
			get
			{
				TypeNameHandling? itemTypeNameHandling = this._itemTypeNameHandling;
				if (itemTypeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return itemTypeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._itemTypeNameHandling = new TypeNameHandling?(value);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00010C38 File Offset: 0x0000EE38
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00010C5E File Offset: 0x0000EE5E
		public bool ItemIsReference
		{
			get
			{
				return this._itemIsReference ?? false;
			}
			set
			{
				this._itemIsReference = new bool?(value);
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00010C6C File Offset: 0x0000EE6C
		public JsonPropertyAttribute()
		{
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00010C74 File Offset: 0x0000EE74
		public JsonPropertyAttribute(string propertyName)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x04000165 RID: 357
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x04000166 RID: 358
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x04000167 RID: 359
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x04000168 RID: 360
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x04000169 RID: 361
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x0400016A RID: 362
		internal bool? _isReference;

		// Token: 0x0400016B RID: 363
		internal int? _order;

		// Token: 0x0400016C RID: 364
		internal Required? _required;

		// Token: 0x0400016D RID: 365
		internal bool? _itemIsReference;

		// Token: 0x0400016E RID: 366
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x0400016F RID: 367
		internal TypeNameHandling? _itemTypeNameHandling;
	}
}
