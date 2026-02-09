using System;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000066 RID: 102
	internal class JsonSerializerProxy : JsonSerializer
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000538 RID: 1336 RVA: 0x00015678 File Offset: 0x00013878
		// (remove) Token: 0x06000539 RID: 1337 RVA: 0x00015688 File Offset: 0x00013888
		public override event EventHandler<ErrorEventArgs> Error
		{
			add
			{
				this._serializer.Error += value;
			}
			remove
			{
				this._serializer.Error -= value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00015698 File Offset: 0x00013898
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x000156A8 File Offset: 0x000138A8
		public override IReferenceResolver ReferenceResolver
		{
			get
			{
				return this._serializer.ReferenceResolver;
			}
			set
			{
				this._serializer.ReferenceResolver = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000156B8 File Offset: 0x000138B8
		public override JsonConverterCollection Converters
		{
			get
			{
				return this._serializer.Converters;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000156C8 File Offset: 0x000138C8
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x000156D8 File Offset: 0x000138D8
		public override DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return this._serializer.DefaultValueHandling;
			}
			set
			{
				this._serializer.DefaultValueHandling = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x000156E8 File Offset: 0x000138E8
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x000156F8 File Offset: 0x000138F8
		public override IContractResolver ContractResolver
		{
			get
			{
				return this._serializer.ContractResolver;
			}
			set
			{
				this._serializer.ContractResolver = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00015708 File Offset: 0x00013908
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00015718 File Offset: 0x00013918
		public override MissingMemberHandling MissingMemberHandling
		{
			get
			{
				return this._serializer.MissingMemberHandling;
			}
			set
			{
				this._serializer.MissingMemberHandling = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00015728 File Offset: 0x00013928
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00015738 File Offset: 0x00013938
		public override NullValueHandling NullValueHandling
		{
			get
			{
				return this._serializer.NullValueHandling;
			}
			set
			{
				this._serializer.NullValueHandling = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00015748 File Offset: 0x00013948
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00015758 File Offset: 0x00013958
		public override ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return this._serializer.ObjectCreationHandling;
			}
			set
			{
				this._serializer.ObjectCreationHandling = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00015768 File Offset: 0x00013968
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00015778 File Offset: 0x00013978
		public override ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return this._serializer.ReferenceLoopHandling;
			}
			set
			{
				this._serializer.ReferenceLoopHandling = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00015788 File Offset: 0x00013988
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00015798 File Offset: 0x00013998
		public override PreserveReferencesHandling PreserveReferencesHandling
		{
			get
			{
				return this._serializer.PreserveReferencesHandling;
			}
			set
			{
				this._serializer.PreserveReferencesHandling = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x000157A8 File Offset: 0x000139A8
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x000157B8 File Offset: 0x000139B8
		public override TypeNameHandling TypeNameHandling
		{
			get
			{
				return this._serializer.TypeNameHandling;
			}
			set
			{
				this._serializer.TypeNameHandling = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x000157C8 File Offset: 0x000139C8
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x000157D8 File Offset: 0x000139D8
		public override ConstructorHandling ConstructorHandling
		{
			get
			{
				return this._serializer.ConstructorHandling;
			}
			set
			{
				this._serializer.ConstructorHandling = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000157E8 File Offset: 0x000139E8
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x000157F8 File Offset: 0x000139F8
		public override SerializationBinder Binder
		{
			get
			{
				return this._serializer.Binder;
			}
			set
			{
				this._serializer.Binder = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00015808 File Offset: 0x00013A08
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00015818 File Offset: 0x00013A18
		public override StreamingContext Context
		{
			get
			{
				return this._serializer.Context;
			}
			set
			{
				this._serializer.Context = value;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00015828 File Offset: 0x00013A28
		public JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
		{
			ValidationUtils.ArgumentNotNull(serializerReader, "serializerReader");
			this._serializerReader = serializerReader;
			this._serializer = serializerReader.Serializer;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00015850 File Offset: 0x00013A50
		public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
		{
			ValidationUtils.ArgumentNotNull(serializerWriter, "serializerWriter");
			this._serializerWriter = serializerWriter;
			this._serializer = serializerWriter.Serializer;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00015878 File Offset: 0x00013A78
		internal override object DeserializeInternal(JsonReader reader, Type objectType)
		{
			if (this._serializerReader != null)
			{
				return this._serializerReader.Deserialize(reader, objectType);
			}
			return this._serializer.Deserialize(reader, objectType);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000158A0 File Offset: 0x00013AA0
		internal override void PopulateInternal(JsonReader reader, object target)
		{
			if (this._serializerReader != null)
			{
				this._serializerReader.Populate(reader, target);
				return;
			}
			this._serializer.Populate(reader, target);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000158C8 File Offset: 0x00013AC8
		internal override void SerializeInternal(JsonWriter jsonWriter, object value)
		{
			if (this._serializerWriter != null)
			{
				this._serializerWriter.Serialize(jsonWriter, value);
				return;
			}
			this._serializer.Serialize(jsonWriter, value);
		}

		// Token: 0x040001A9 RID: 425
		private readonly JsonSerializerInternalReader _serializerReader;

		// Token: 0x040001AA RID: 426
		private readonly JsonSerializerInternalWriter _serializerWriter;

		// Token: 0x040001AB RID: 427
		private readonly JsonSerializer _serializer;
	}
}
