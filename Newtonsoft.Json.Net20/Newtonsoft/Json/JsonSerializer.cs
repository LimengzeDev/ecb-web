using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000036 RID: 54
	public class JsonSerializer
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600029D RID: 669 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		// (remove) Token: 0x0600029E RID: 670 RVA: 0x0000C204 File Offset: 0x0000A404
		public virtual event EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000C220 File Offset: 0x0000A420
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000C240 File Offset: 0x0000A440
		public virtual IReferenceResolver ReferenceResolver
		{
			get
			{
				if (this._referenceResolver == null)
				{
					this._referenceResolver = new DefaultReferenceResolver();
				}
				return this._referenceResolver;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Reference resolver cannot be null.");
				}
				this._referenceResolver = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000C260 File Offset: 0x0000A460
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000C268 File Offset: 0x0000A468
		public virtual SerializationBinder Binder
		{
			get
			{
				return this._binder;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "Serialization binder cannot be null.");
				}
				this._binder = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000C288 File Offset: 0x0000A488
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000C290 File Offset: 0x0000A490
		public virtual TypeNameHandling TypeNameHandling
		{
			get
			{
				return this._typeNameHandling;
			}
			set
			{
				if (value < TypeNameHandling.None || value > TypeNameHandling.All)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameHandling = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		public virtual PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return this._preserveReferencesHandling;
			}
			set
			{
				if (value < PreserveReferencesHandling.None || value > PreserveReferencesHandling.All)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._preserveReferencesHandling = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		public virtual ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return this._referenceLoopHandling;
			}
			set
			{
				if (value < ReferenceLoopHandling.Error || value > ReferenceLoopHandling.Serialize)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._referenceLoopHandling = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000C30C File Offset: 0x0000A50C
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000C314 File Offset: 0x0000A514
		public virtual MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return this._missingMemberHandling;
			}
			set
			{
				if (value < MissingMemberHandling.Ignore || value > MissingMemberHandling.Error)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._missingMemberHandling = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000C338 File Offset: 0x0000A538
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000C340 File Offset: 0x0000A540
		public virtual NullValueHandling NullValueHandling
		{
			get
			{
				return this._nullValueHandling;
			}
			set
			{
				if (value < NullValueHandling.Include || value > NullValueHandling.Ignore)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._nullValueHandling = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000C364 File Offset: 0x0000A564
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000C36C File Offset: 0x0000A56C
		public virtual DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return this._defaultValueHandling;
			}
			set
			{
				if (value < DefaultValueHandling.Include || value > DefaultValueHandling.Ignore)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._defaultValueHandling = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000C390 File Offset: 0x0000A590
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000C398 File Offset: 0x0000A598
		public virtual ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return this._objectCreationHandling;
			}
			set
			{
				if (value < ObjectCreationHandling.Auto || value > ObjectCreationHandling.Replace)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._objectCreationHandling = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000C3C4 File Offset: 0x0000A5C4
		public virtual ConstructorHandling ConstructorHandling
		{
			get
			{
				return this._constructorHandling;
			}
			set
			{
				if (value < ConstructorHandling.Default || value > ConstructorHandling.AllowNonPublicDefaultConstructor)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._constructorHandling = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000C3E8 File Offset: 0x0000A5E8
		public virtual JsonConverterCollection Converters
		{
			get
			{
				if (this._converters == null)
				{
					this._converters = new JsonConverterCollection();
				}
				return this._converters;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000C408 File Offset: 0x0000A608
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000C428 File Offset: 0x0000A628
		public virtual IContractResolver ContractResolver
		{
			get
			{
				if (this._contractResolver == null)
				{
					this._contractResolver = DefaultContractResolver.Instance;
				}
				return this._contractResolver;
			}
			set
			{
				this._contractResolver = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000C434 File Offset: 0x0000A634
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000C43C File Offset: 0x0000A63C
		public virtual StreamingContext Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000C448 File Offset: 0x0000A648
		public JsonSerializer()
		{
			this._referenceLoopHandling = ReferenceLoopHandling.Error;
			this._missingMemberHandling = MissingMemberHandling.Ignore;
			this._nullValueHandling = NullValueHandling.Include;
			this._defaultValueHandling = DefaultValueHandling.Include;
			this._objectCreationHandling = ObjectCreationHandling.Auto;
			this._preserveReferencesHandling = PreserveReferencesHandling.None;
			this._constructorHandling = ConstructorHandling.Default;
			this._typeNameHandling = TypeNameHandling.None;
			this._context = JsonSerializerSettings.DefaultContext;
			this._binder = DefaultSerializationBinder.Instance;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		public static JsonSerializer Create(JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = new JsonSerializer();
			if (settings != null)
			{
				if (!CollectionUtils.IsNullOrEmpty<JsonConverter>(settings.Converters))
				{
					jsonSerializer.Converters.AddRange(settings.Converters);
				}
				jsonSerializer.TypeNameHandling = settings.TypeNameHandling;
				jsonSerializer.PreserveReferencesHandling = settings.PreserveReferencesHandling;
				jsonSerializer.ReferenceLoopHandling = settings.ReferenceLoopHandling;
				jsonSerializer.MissingMemberHandling = settings.MissingMemberHandling;
				jsonSerializer.ObjectCreationHandling = settings.ObjectCreationHandling;
				jsonSerializer.NullValueHandling = settings.NullValueHandling;
				jsonSerializer.DefaultValueHandling = settings.DefaultValueHandling;
				jsonSerializer.ConstructorHandling = settings.ConstructorHandling;
				jsonSerializer.Context = settings.Context;
				if (settings.Error != null)
				{
					JsonSerializer jsonSerializer2 = jsonSerializer;
					jsonSerializer2.Error = (EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs>)Delegate.Combine(jsonSerializer2.Error, settings.Error);
				}
				if (settings.ContractResolver != null)
				{
					jsonSerializer.ContractResolver = settings.ContractResolver;
				}
				if (settings.ReferenceResolver != null)
				{
					jsonSerializer.ReferenceResolver = settings.ReferenceResolver;
				}
				if (settings.Binder != null)
				{
					jsonSerializer.Binder = settings.Binder;
				}
			}
			return jsonSerializer;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		public void Populate(TextReader reader, object target)
		{
			this.Populate(new JsonTextReader(reader), target);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		public void Populate(JsonReader reader, object target)
		{
			this.PopulateInternal(reader, target);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		internal virtual void PopulateInternal(JsonReader reader, object target)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(target, "target");
			JsonSerializerInternalReader jsonSerializerInternalReader = new JsonSerializerInternalReader(this);
			jsonSerializerInternalReader.Populate(reader, target);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000C61C File Offset: 0x0000A81C
		public object Deserialize(JsonReader reader)
		{
			return this.Deserialize(reader, null);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000C628 File Offset: 0x0000A828
		public object Deserialize(TextReader reader, Type objectType)
		{
			return this.Deserialize(new JsonTextReader(reader), objectType);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000C638 File Offset: 0x0000A838
		public T Deserialize<T>(JsonReader reader)
		{
			return (T)((object)this.Deserialize(reader, typeof(T)));
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000C650 File Offset: 0x0000A850
		public object Deserialize(JsonReader reader, Type objectType)
		{
			return this.DeserializeInternal(reader, objectType);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000C65C File Offset: 0x0000A85C
		internal virtual object DeserializeInternal(JsonReader reader, Type objectType)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			JsonSerializerInternalReader jsonSerializerInternalReader = new JsonSerializerInternalReader(this);
			return jsonSerializerInternalReader.Deserialize(reader, objectType);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000C688 File Offset: 0x0000A888
		public void Serialize(TextWriter textWriter, object value)
		{
			this.Serialize(new JsonTextWriter(textWriter), value);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000C698 File Offset: 0x0000A898
		public void Serialize(JsonWriter jsonWriter, object value)
		{
			this.SerializeInternal(jsonWriter, value);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
		internal virtual void SerializeInternal(JsonWriter jsonWriter, object value)
		{
			ValidationUtils.ArgumentNotNull(jsonWriter, "jsonWriter");
			JsonSerializerInternalWriter jsonSerializerInternalWriter = new JsonSerializerInternalWriter(this);
			jsonSerializerInternalWriter.Serialize(jsonWriter, value);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		internal bool HasMatchingConverter(Type type, out JsonConverter matchingConverter)
		{
			return JsonSerializer.HasMatchingConverter(this._converters, type, out matchingConverter);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		internal static bool HasMatchingConverter(IList<JsonConverter> converters, Type objectType, out JsonConverter matchingConverter)
		{
			if (objectType == null)
			{
				throw new ArgumentNullException("objectType");
			}
			if (converters != null)
			{
				for (int i = 0; i < converters.Count; i++)
				{
					JsonConverter jsonConverter = converters[i];
					if (jsonConverter.CanConvert(objectType))
					{
						matchingConverter = jsonConverter;
						return true;
					}
				}
			}
			matchingConverter = null;
			return false;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000C744 File Offset: 0x0000A944
		internal void OnError(Newtonsoft.Json.Serialization.ErrorEventArgs e)
		{
			EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> error = this.Error;
			if (error != null)
			{
				error(this, e);
			}
		}

		// Token: 0x040000B8 RID: 184
		private TypeNameHandling _typeNameHandling;

		// Token: 0x040000B9 RID: 185
		private PreserveReferencesHandling _preserveReferencesHandling;

		// Token: 0x040000BA RID: 186
		private ReferenceLoopHandling _referenceLoopHandling;

		// Token: 0x040000BB RID: 187
		private MissingMemberHandling _missingMemberHandling;

		// Token: 0x040000BC RID: 188
		private ObjectCreationHandling _objectCreationHandling;

		// Token: 0x040000BD RID: 189
		private NullValueHandling _nullValueHandling;

		// Token: 0x040000BE RID: 190
		private DefaultValueHandling _defaultValueHandling;

		// Token: 0x040000BF RID: 191
		private ConstructorHandling _constructorHandling;

		// Token: 0x040000C0 RID: 192
		private JsonConverterCollection _converters;

		// Token: 0x040000C1 RID: 193
		private IContractResolver _contractResolver;

		// Token: 0x040000C2 RID: 194
		private IReferenceResolver _referenceResolver;

		// Token: 0x040000C3 RID: 195
		private SerializationBinder _binder;

		// Token: 0x040000C4 RID: 196
		private StreamingContext _context;
	}
}
