using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200002E RID: 46
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000B0A8 File Offset: 0x000092A8
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000B0D8 File Offset: 0x000092D8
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000B0E8 File Offset: 0x000092E8
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000B118 File Offset: 0x00009318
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000B128 File Offset: 0x00009328
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000B158 File Offset: 0x00009358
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000B168 File Offset: 0x00009368
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000B198 File Offset: 0x00009398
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000B1A8 File Offset: 0x000093A8
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000B1D8 File Offset: 0x000093D8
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000B1E8 File Offset: 0x000093E8
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000B1F0 File Offset: 0x000093F0
		public string PropertyName { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000B1FC File Offset: 0x000093FC
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000B204 File Offset: 0x00009404
		public Required Required { get; set; }

		// Token: 0x0600022D RID: 557 RVA: 0x0000B210 File Offset: 0x00009410
		public JsonPropertyAttribute()
		{
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000B218 File Offset: 0x00009418
		public JsonPropertyAttribute(string propertyName)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x040000A1 RID: 161
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x040000A2 RID: 162
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x040000A3 RID: 163
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x040000A4 RID: 164
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x040000A5 RID: 165
		internal bool? _isReference;
	}
}
