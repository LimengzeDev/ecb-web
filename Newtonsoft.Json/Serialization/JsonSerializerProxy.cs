using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A6 RID: 166
	internal class JsonSerializerProxy : JsonSerializer
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000865 RID: 2149 RVA: 0x0001F5D5 File Offset: 0x0001D7D5
		// (remove) Token: 0x06000866 RID: 2150 RVA: 0x0001F5E3 File Offset: 0x0001D7E3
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0001F5F1 File Offset: 0x0001D7F1
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x0001F5FE File Offset: 0x0001D7FE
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

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001F60C File Offset: 0x0001D80C
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x0001F619 File Offset: 0x0001D819
		public override ITraceWriter TraceWriter
		{
			get
			{
				return this._serializer.TraceWriter;
			}
			set
			{
				this._serializer.TraceWriter = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001F627 File Offset: 0x0001D827
		public override JsonConverterCollection Converters
		{
			get
			{
				return this._serializer.Converters;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0001F634 File Offset: 0x0001D834
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x0001F641 File Offset: 0x0001D841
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

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0001F64F File Offset: 0x0001D84F
		// (set) Token: 0x0600086F RID: 2159 RVA: 0x0001F65C File Offset: 0x0001D85C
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0001F66A File Offset: 0x0001D86A
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x0001F677 File Offset: 0x0001D877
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001F685 File Offset: 0x0001D885
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x0001F692 File Offset: 0x0001D892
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x0001F6AD File Offset: 0x0001D8AD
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

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0001F6BB File Offset: 0x0001D8BB
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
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

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0001F6D6 File Offset: 0x0001D8D6
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x0001F6E3 File Offset: 0x0001D8E3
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

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0001F6F1 File Offset: 0x0001D8F1
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x0001F6FE File Offset: 0x0001D8FE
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

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0001F70C File Offset: 0x0001D90C
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x0001F719 File Offset: 0x0001D919
		public override FormatterAssemblyStyle TypeNameAssemblyFormat
		{
			get
			{
				return this._serializer.TypeNameAssemblyFormat;
			}
			set
			{
				this._serializer.TypeNameAssemblyFormat = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x0001F727 File Offset: 0x0001D927
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x0001F734 File Offset: 0x0001D934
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

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x0001F742 File Offset: 0x0001D942
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0001F74F File Offset: 0x0001D94F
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

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0001F75D File Offset: 0x0001D95D
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x0001F76A File Offset: 0x0001D96A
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

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0001F778 File Offset: 0x0001D978
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x0001F785 File Offset: 0x0001D985
		public override Formatting Formatting
		{
			get
			{
				return this._serializer.Formatting;
			}
			set
			{
				this._serializer.Formatting = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0001F793 File Offset: 0x0001D993
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x0001F7A0 File Offset: 0x0001D9A0
		public override DateFormatHandling DateFormatHandling
		{
			get
			{
				return this._serializer.DateFormatHandling;
			}
			set
			{
				this._serializer.DateFormatHandling = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0001F7AE File Offset: 0x0001D9AE
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x0001F7BB File Offset: 0x0001D9BB
		public override DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return this._serializer.DateTimeZoneHandling;
			}
			set
			{
				this._serializer.DateTimeZoneHandling = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0001F7C9 File Offset: 0x0001D9C9
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0001F7D6 File Offset: 0x0001D9D6
		public override DateParseHandling DateParseHandling
		{
			get
			{
				return this._serializer.DateParseHandling;
			}
			set
			{
				this._serializer.DateParseHandling = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0001F7E4 File Offset: 0x0001D9E4
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x0001F7F1 File Offset: 0x0001D9F1
		public override CultureInfo Culture
		{
			get
			{
				return this._serializer.Culture;
			}
			set
			{
				this._serializer.Culture = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0001F7FF File Offset: 0x0001D9FF
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x0001F80C File Offset: 0x0001DA0C
		public override int? MaxDepth
		{
			get
			{
				return this._serializer.MaxDepth;
			}
			set
			{
				this._serializer.MaxDepth = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0001F81A File Offset: 0x0001DA1A
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0001F827 File Offset: 0x0001DA27
		public override bool CheckAdditionalContent
		{
			get
			{
				return this._serializer.CheckAdditionalContent;
			}
			set
			{
				this._serializer.CheckAdditionalContent = value;
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001F835 File Offset: 0x0001DA35
		internal JsonSerializerInternalBase GetInternalSerializer()
		{
			if (this._serializerReader != null)
			{
				return this._serializerReader;
			}
			return this._serializerWriter;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001F84C File Offset: 0x0001DA4C
		public JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
		{
			ValidationUtils.ArgumentNotNull(serializerReader, "serializerReader");
			this._serializerReader = serializerReader;
			this._serializer = serializerReader.Serializer;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001F872 File Offset: 0x0001DA72
		public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
		{
			ValidationUtils.ArgumentNotNull(serializerWriter, "serializerWriter");
			this._serializerWriter = serializerWriter;
			this._serializer = serializerWriter.Serializer;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001F898 File Offset: 0x0001DA98
		internal override object DeserializeInternal(JsonReader reader, Type objectType)
		{
			if (this._serializerReader != null)
			{
				return this._serializerReader.Deserialize(reader, objectType, false);
			}
			return this._serializer.Deserialize(reader, objectType);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0001F8BE File Offset: 0x0001DABE
		internal override void PopulateInternal(JsonReader reader, object target)
		{
			if (this._serializerReader != null)
			{
				this._serializerReader.Populate(reader, target);
				return;
			}
			this._serializer.Populate(reader, target);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0001F8E3 File Offset: 0x0001DAE3
		internal override void SerializeInternal(JsonWriter jsonWriter, object value)
		{
			if (this._serializerWriter != null)
			{
				this._serializerWriter.Serialize(jsonWriter, value);
				return;
			}
			this._serializer.Serialize(jsonWriter, value);
		}

		// Token: 0x040002BC RID: 700
		private readonly JsonSerializerInternalReader _serializerReader;

		// Token: 0x040002BD RID: 701
		private readonly JsonSerializerInternalWriter _serializerWriter;

		// Token: 0x040002BE RID: 702
		private readonly JsonSerializer _serializer;
	}
}
