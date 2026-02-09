using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200004F RID: 79
	public class JsonSerializerSettings
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000B314 File Offset: 0x00009514
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000B31C File Offset: 0x0000951C
		public ReferenceLoopHandling ReferenceLoopHandling { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000B325 File Offset: 0x00009525
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000B32D File Offset: 0x0000952D
		public MissingMemberHandling MissingMemberHandling { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000B336 File Offset: 0x00009536
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000B33E File Offset: 0x0000953E
		public ObjectCreationHandling ObjectCreationHandling { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000B347 File Offset: 0x00009547
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000B34F File Offset: 0x0000954F
		public NullValueHandling NullValueHandling { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000B358 File Offset: 0x00009558
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000B360 File Offset: 0x00009560
		public DefaultValueHandling DefaultValueHandling { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000B369 File Offset: 0x00009569
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000B371 File Offset: 0x00009571
		public IList<JsonConverter> Converters { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000B37A File Offset: 0x0000957A
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000B382 File Offset: 0x00009582
		public PreserveReferencesHandling PreserveReferencesHandling { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000B38B File Offset: 0x0000958B
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000B393 File Offset: 0x00009593
		public TypeNameHandling TypeNameHandling { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000B39C File Offset: 0x0000959C
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000B3A4 File Offset: 0x000095A4
		public FormatterAssemblyStyle TypeNameAssemblyFormat { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000B3AD File Offset: 0x000095AD
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0000B3B5 File Offset: 0x000095B5
		public ConstructorHandling ConstructorHandling { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000B3BE File Offset: 0x000095BE
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000B3C6 File Offset: 0x000095C6
		public IContractResolver ContractResolver { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000B3CF File Offset: 0x000095CF
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000B3D7 File Offset: 0x000095D7
		public IReferenceResolver ReferenceResolver { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000B3E0 File Offset: 0x000095E0
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0000B3E8 File Offset: 0x000095E8
		public ITraceWriter TraceWriter { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000B3F1 File Offset: 0x000095F1
		// (set) Token: 0x06000303 RID: 771 RVA: 0x0000B3F9 File Offset: 0x000095F9
		public SerializationBinder Binder { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000B402 File Offset: 0x00009602
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000B40A File Offset: 0x0000960A
		public EventHandler<ErrorEventArgs> Error { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000B413 File Offset: 0x00009613
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000B41B File Offset: 0x0000961B
		public StreamingContext Context { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000B424 File Offset: 0x00009624
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000B42C File Offset: 0x0000962C
		public int? MaxDepth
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000B470 File Offset: 0x00009670
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000B496 File Offset: 0x00009696
		public Formatting Formatting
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000B4A4 File Offset: 0x000096A4
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0000B4CA File Offset: 0x000096CA
		public DateFormatHandling DateFormatHandling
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000B4D8 File Offset: 0x000096D8
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000B4FE File Offset: 0x000096FE
		public DateTimeZoneHandling DateTimeZoneHandling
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000B50C File Offset: 0x0000970C
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0000B532 File Offset: 0x00009732
		public DateParseHandling DateParseHandling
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000B540 File Offset: 0x00009740
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000B551 File Offset: 0x00009751
		public CultureInfo Culture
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000B55C File Offset: 0x0000975C
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0000B582 File Offset: 0x00009782
		public bool CheckAdditionalContent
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

		// Token: 0x06000317 RID: 791 RVA: 0x0000B5A8 File Offset: 0x000097A8
		public JsonSerializerSettings()
		{
			this.ReferenceLoopHandling = ReferenceLoopHandling.Error;
			this.MissingMemberHandling = MissingMemberHandling.Ignore;
			this.ObjectCreationHandling = ObjectCreationHandling.Auto;
			this.NullValueHandling = NullValueHandling.Include;
			this.DefaultValueHandling = DefaultValueHandling.Include;
			this.PreserveReferencesHandling = PreserveReferencesHandling.None;
			this.TypeNameHandling = TypeNameHandling.None;
			this.TypeNameAssemblyFormat = FormatterAssemblyStyle.Simple;
			this.Context = JsonSerializerSettings.DefaultContext;
			this.Converters = new List<JsonConverter>();
		}

		// Token: 0x040000FA RID: 250
		internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

		// Token: 0x040000FB RID: 251
		internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

		// Token: 0x040000FC RID: 252
		internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

		// Token: 0x040000FD RID: 253
		internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

		// Token: 0x040000FE RID: 254
		internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

		// Token: 0x040000FF RID: 255
		internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

		// Token: 0x04000100 RID: 256
		internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

		// Token: 0x04000101 RID: 257
		internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

		// Token: 0x04000102 RID: 258
		internal const FormatterAssemblyStyle DefaultTypeNameAssemblyFormat = FormatterAssemblyStyle.Simple;

		// Token: 0x04000103 RID: 259
		internal const Formatting DefaultFormatting = Formatting.None;

		// Token: 0x04000104 RID: 260
		internal const DateFormatHandling DefaultDateFormatHandling = DateFormatHandling.IsoDateFormat;

		// Token: 0x04000105 RID: 261
		internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;

		// Token: 0x04000106 RID: 262
		internal const DateParseHandling DefaultDateParseHandling = DateParseHandling.DateTime;

		// Token: 0x04000107 RID: 263
		internal const bool DefaultCheckAdditionalContent = false;

		// Token: 0x04000108 RID: 264
		internal static readonly StreamingContext DefaultContext = default(StreamingContext);

		// Token: 0x04000109 RID: 265
		internal static readonly CultureInfo DefaultCulture = CultureInfo.InvariantCulture;

		// Token: 0x0400010A RID: 266
		internal Formatting? _formatting;

		// Token: 0x0400010B RID: 267
		internal DateFormatHandling? _dateFormatHandling;

		// Token: 0x0400010C RID: 268
		internal DateTimeZoneHandling? _dateTimeZoneHandling;

		// Token: 0x0400010D RID: 269
		internal DateParseHandling? _dateParseHandling;

		// Token: 0x0400010E RID: 270
		internal CultureInfo _culture;

		// Token: 0x0400010F RID: 271
		internal bool? _checkAdditionalContent;

		// Token: 0x04000110 RID: 272
		internal int? _maxDepth;

		// Token: 0x04000111 RID: 273
		internal bool _maxDepthSet;
	}
}
