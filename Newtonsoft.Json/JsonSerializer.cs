using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000073 RID: 115
	public class JsonSerializer
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000503 RID: 1283 RVA: 0x00012240 File Offset: 0x00010440
		// (remove) Token: 0x06000504 RID: 1284 RVA: 0x00012278 File Offset: 0x00010478
		public virtual event EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x000122AD File Offset: 0x000104AD
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x000122C8 File Offset: 0x000104C8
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x000122E4 File Offset: 0x000104E4
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x000122EC File Offset: 0x000104EC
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00012308 File Offset: 0x00010508
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00012310 File Offset: 0x00010510
		public virtual ITraceWriter TraceWriter
		{
			get
			{
				return this._traceWriter;
			}
			set
			{
				this._traceWriter = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00012319 File Offset: 0x00010519
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00012321 File Offset: 0x00010521
		public virtual TypeNameHandling TypeNameHandling
		{
			get
			{
				return this._typeNameHandling;
			}
			set
			{
				if (value < TypeNameHandling.None || value > TypeNameHandling.Auto)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameHandling = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001233D File Offset: 0x0001053D
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00012345 File Offset: 0x00010545
		public virtual FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return this._typeNameAssemblyFormat;
			}
			set
			{
				if (value < FormatterAssemblyStyle.Simple || value > FormatterAssemblyStyle.Full)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._typeNameAssemblyFormat = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00012361 File Offset: 0x00010561
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00012369 File Offset: 0x00010569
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00012385 File Offset: 0x00010585
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001238D File Offset: 0x0001058D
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x000123A9 File Offset: 0x000105A9
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x000123B1 File Offset: 0x000105B1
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x000123CD File Offset: 0x000105CD
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x000123D5 File Offset: 0x000105D5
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x000123F1 File Offset: 0x000105F1
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x000123F9 File Offset: 0x000105F9
		public virtual DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return this._defaultValueHandling;
			}
			set
			{
				if (value < DefaultValueHandling.Include || value > DefaultValueHandling.IgnoreAndPopulate)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._defaultValueHandling = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00012415 File Offset: 0x00010615
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001241D File Offset: 0x0001061D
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00012439 File Offset: 0x00010639
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00012441 File Offset: 0x00010641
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

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001245D File Offset: 0x0001065D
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00012478 File Offset: 0x00010678
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00012493 File Offset: 0x00010693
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001249C File Offset: 0x0001069C
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x000124A4 File Offset: 0x000106A4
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x000124B0 File Offset: 0x000106B0
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x000124D6 File Offset: 0x000106D6
		public virtual Formatting Formatting
		{
			get
			{
				Formatting? formatting = this._formatting;
				if (formatting == null)
				{
					return Formatting.None;
				}
				return formatting.GetValueOrDefault();
			}
			set
			{
				this._formatting = new Formatting?(value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x000124E4 File Offset: 0x000106E4
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001250A File Offset: 0x0001070A
		public virtual DateFormatHandling DateFormatHandling
		{
			get
			{
				DateFormatHandling? dateFormatHandling = this._dateFormatHandling;
				if (dateFormatHandling == null)
				{
					return DateFormatHandling.IsoDateFormat;
				}
				return dateFormatHandling.GetValueOrDefault();
			}
			set
			{
				this._dateFormatHandling = new DateFormatHandling?(value);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00012518 File Offset: 0x00010718
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0001253E File Offset: 0x0001073E
		public virtual DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				DateTimeZoneHandling? dateTimeZoneHandling = this._dateTimeZoneHandling;
				if (dateTimeZoneHandling == null)
				{
					return DateTimeZoneHandling.RoundtripKind;
				}
				return dateTimeZoneHandling.GetValueOrDefault();
			}
			set
			{
				this._dateTimeZoneHandling = new DateTimeZoneHandling?(value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001254C File Offset: 0x0001074C
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00012572 File Offset: 0x00010772
		public virtual DateParseHandling DateParseHandling
		{
			get
			{
				DateParseHandling? dateParseHandling = this._dateParseHandling;
				if (dateParseHandling == null)
				{
					return DateParseHandling.DateTime;
				}
				return dateParseHandling.GetValueOrDefault();
			}
			set
			{
				this._dateParseHandling = new DateParseHandling?(value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00012580 File Offset: 0x00010780
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00012591 File Offset: 0x00010791
		public virtual CultureInfo Culture
		{
			get
			{
				return this._culture ?? JsonSerializerSettings.DefaultCulture;
			}
			set
			{
				this._culture = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001259A File Offset: 0x0001079A
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x000125A4 File Offset: 0x000107A4
		public virtual int? MaxDepth
		{
			get
			{
				return this._maxDepth;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException("Value must be positive.", "value");
				}
				this._maxDepth = value;
				this._maxDepthSet = true;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000125E8 File Offset: 0x000107E8
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0001260E File Offset: 0x0001080E
		public virtual bool CheckAdditionalContent
		{
			get
			{
				return this._checkAdditionalContent ?? false;
			}
			set
			{
				this._checkAdditionalContent = new bool?(value);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001261C File Offset: 0x0001081C
		internal bool IsCheckAdditionalContentSet()
		{
			return this._checkAdditionalContent != null;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001262C File Offset: 0x0001082C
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

		// Token: 0x06000532 RID: 1330 RVA: 0x00012690 File Offset: 0x00010890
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
				jsonSerializer.TypeNameAssemblyFormat = settings.TypeNameAssemblyFormat;
				jsonSerializer.PreserveReferencesHandling = settings.PreserveReferencesHandling;
				jsonSerializer.ReferenceLoopHandling = settings.ReferenceLoopHandling;
				jsonSerializer.MissingMemberHandling = settings.MissingMemberHandling;
				jsonSerializer.ObjectCreationHandling = settings.ObjectCreationHandling;
				jsonSerializer.NullValueHandling = settings.NullValueHandling;
				jsonSerializer.DefaultValueHandling = settings.DefaultValueHandling;
				jsonSerializer.ConstructorHandling = settings.ConstructorHandling;
				jsonSerializer.Context = settings.Context;
				jsonSerializer._checkAdditionalContent = settings._checkAdditionalContent;
				jsonSerializer._formatting = settings._formatting;
				jsonSerializer._dateFormatHandling = settings._dateFormatHandling;
				jsonSerializer._dateTimeZoneHandling = settings._dateTimeZoneHandling;
				jsonSerializer._dateParseHandling = settings._dateParseHandling;
				jsonSerializer._culture = settings._culture;
				jsonSerializer._maxDepth = settings._maxDepth;
				jsonSerializer._maxDepthSet = settings._maxDepthSet;
				if (settings.Error != null)
				{
					jsonSerializer.Error += settings.Error;
				}
				if (settings.ContractResolver != null)
				{
					jsonSerializer.ContractResolver = settings.ContractResolver;
				}
				if (settings.ReferenceResolver != null)
				{
					jsonSerializer.ReferenceResolver = settings.ReferenceResolver;
				}
				if (settings.TraceWriter != null)
				{
					jsonSerializer.TraceWriter = settings.TraceWriter;
				}
				if (settings.Binder != null)
				{
					jsonSerializer.Binder = settings.Binder;
				}
			}
			return jsonSerializer;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00012804 File Offset: 0x00010A04
		public void Populate(TextReader reader, object target)
		{
			this.Populate(new JsonTextReader(reader), target);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00012813 File Offset: 0x00010A13
		public void Populate(JsonReader reader, object target)
		{
			this.PopulateInternal(reader, target);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00012820 File Offset: 0x00010A20
		internal virtual void PopulateInternal(JsonReader reader, object target)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(target, "target");
			JsonSerializerInternalReader jsonSerializerInternalReader = new JsonSerializerInternalReader(this);
			jsonSerializerInternalReader.Populate(reader, target);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00012852 File Offset: 0x00010A52
		public object Deserialize(JsonReader reader)
		{
			return this.Deserialize(reader, null);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001285C File Offset: 0x00010A5C
		public object Deserialize(TextReader reader, Type objectType)
		{
			return this.Deserialize(new JsonTextReader(reader), objectType);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001286B File Offset: 0x00010A6B
		public T Deserialize<T>(JsonReader reader)
		{
			return (T)((object)this.Deserialize(reader, typeof(T)));
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00012883 File Offset: 0x00010A83
		public object Deserialize(JsonReader reader, Type objectType)
		{
			return this.DeserializeInternal(reader, objectType);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00012890 File Offset: 0x00010A90
		internal virtual object DeserializeInternal(JsonReader reader, Type objectType)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			CultureInfo cultureInfo = null;
			if (this._culture != null && reader.Culture != this._culture)
			{
				cultureInfo = reader.Culture;
				reader.Culture = this._culture;
			}
			DateTimeZoneHandling? dateTimeZoneHandling = null;
			if (this._dateTimeZoneHandling != null && reader.DateTimeZoneHandling != this._dateTimeZoneHandling)
			{
				dateTimeZoneHandling = new DateTimeZoneHandling?(reader.DateTimeZoneHandling);
				reader.DateTimeZoneHandling = this._dateTimeZoneHandling.Value;
			}
			DateParseHandling? dateParseHandling = null;
			if (this._dateParseHandling != null && reader.DateParseHandling != this._dateParseHandling)
			{
				dateParseHandling = new DateParseHandling?(reader.DateParseHandling);
				reader.DateParseHandling = this._dateParseHandling.Value;
			}
			int? maxDepth = null;
			if (this._maxDepthSet && reader.MaxDepth != this._maxDepth)
			{
				maxDepth = reader.MaxDepth;
				reader.MaxDepth = this._maxDepth;
			}
			JsonSerializerInternalReader jsonSerializerInternalReader = new JsonSerializerInternalReader(this);
			object result = jsonSerializerInternalReader.Deserialize(reader, objectType, this.CheckAdditionalContent);
			if (cultureInfo != null)
			{
				reader.Culture = cultureInfo;
			}
			if (dateTimeZoneHandling != null)
			{
				reader.DateTimeZoneHandling = dateTimeZoneHandling.Value;
			}
			if (dateParseHandling != null)
			{
				reader.DateParseHandling = dateParseHandling.Value;
			}
			if (this._maxDepthSet)
			{
				reader.MaxDepth = maxDepth;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00012A48 File Offset: 0x00010C48
		public void Serialize(TextWriter textWriter, object value)
		{
			this.Serialize(new JsonTextWriter(textWriter), value);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00012A57 File Offset: 0x00010C57
		public void Serialize(JsonWriter jsonWriter, object value)
		{
			this.SerializeInternal(jsonWriter, value);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00012A64 File Offset: 0x00010C64
		internal virtual void SerializeInternal(JsonWriter jsonWriter, object value)
		{
			ValidationUtils.ArgumentNotNull(jsonWriter, "jsonWriter");
			Formatting? formatting = null;
			if (this._formatting != null && jsonWriter.Formatting != this._formatting)
			{
				formatting = new Formatting?(jsonWriter.Formatting);
				jsonWriter.Formatting = this._formatting.Value;
			}
			DateFormatHandling? dateFormatHandling = null;
			if (this._dateFormatHandling != null && jsonWriter.DateFormatHandling != this._dateFormatHandling)
			{
				dateFormatHandling = new DateFormatHandling?(jsonWriter.DateFormatHandling);
				jsonWriter.DateFormatHandling = this._dateFormatHandling.Value;
			}
			DateTimeZoneHandling? dateTimeZoneHandling = null;
			if (this._dateTimeZoneHandling != null && jsonWriter.DateTimeZoneHandling != this._dateTimeZoneHandling)
			{
				dateTimeZoneHandling = new DateTimeZoneHandling?(jsonWriter.DateTimeZoneHandling);
				jsonWriter.DateTimeZoneHandling = this._dateTimeZoneHandling.Value;
			}
			JsonSerializerInternalWriter jsonSerializerInternalWriter = new JsonSerializerInternalWriter(this);
			jsonSerializerInternalWriter.Serialize(jsonWriter, value);
			if (formatting != null)
			{
				jsonWriter.Formatting = formatting.Value;
			}
			if (dateFormatHandling != null)
			{
				jsonWriter.DateFormatHandling = dateFormatHandling.Value;
			}
			if (dateTimeZoneHandling != null)
			{
				jsonWriter.DateTimeZoneHandling = dateTimeZoneHandling.Value;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00012BE4 File Offset: 0x00010DE4
		internal JsonConverter GetMatchingConverter(Type type)
		{
			return JsonSerializer.GetMatchingConverter(this._converters, type);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00012BF4 File Offset: 0x00010DF4
		internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType)
		{
			if (converters != null)
			{
				for (int i = 0; i < converters.Count; i++)
				{
					JsonConverter jsonConverter = converters[i];
					if (jsonConverter.CanConvert(objectType))
					{
						return jsonConverter;
					}
				}
			}
			return null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00012C2C File Offset: 0x00010E2C
		internal void OnError(Newtonsoft.Json.Serialization.ErrorEventArgs e)
		{
			EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> error = this.Error;
			if (error != null)
			{
				error(this, e);
			}
		}

		// Token: 0x04000184 RID: 388
		private TypeNameHandling _typeNameHandling;

		// Token: 0x04000185 RID: 389
		private FormatterAssemblyStyle _typeNameAssemblyFormat;

		// Token: 0x04000186 RID: 390
		private PreserveReferencesHandling _preserveReferencesHandling;

		// Token: 0x04000187 RID: 391
		private ReferenceLoopHandling _referenceLoopHandling;

		// Token: 0x04000188 RID: 392
		private MissingMemberHandling _missingMemberHandling;

		// Token: 0x04000189 RID: 393
		private ObjectCreationHandling _objectCreationHandling;

		// Token: 0x0400018A RID: 394
		private NullValueHandling _nullValueHandling;

		// Token: 0x0400018B RID: 395
		private DefaultValueHandling _defaultValueHandling;

		// Token: 0x0400018C RID: 396
		private ConstructorHandling _constructorHandling;

		// Token: 0x0400018D RID: 397
		private JsonConverterCollection _converters;

		// Token: 0x0400018E RID: 398
		private IContractResolver _contractResolver;

		// Token: 0x0400018F RID: 399
		private IReferenceResolver _referenceResolver;

		// Token: 0x04000190 RID: 400
		private ITraceWriter _traceWriter;

		// Token: 0x04000191 RID: 401
		private SerializationBinder _binder;

		// Token: 0x04000192 RID: 402
		private StreamingContext _context;

		// Token: 0x04000193 RID: 403
		private Formatting? _formatting;

		// Token: 0x04000194 RID: 404
		private DateFormatHandling? _dateFormatHandling;

		// Token: 0x04000195 RID: 405
		private DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x04000196 RID: 406
		private DateParseHandling? _dateParseHandling;

		// Token: 0x04000197 RID: 407
		private CultureInfo _culture;

		// Token: 0x04000198 RID: 408
		private int? _maxDepth;

		// Token: 0x04000199 RID: 409
		private bool _maxDepthSet;

		// Token: 0x0400019A RID: 410
		private bool? _checkAdditionalContent;
	}
}
