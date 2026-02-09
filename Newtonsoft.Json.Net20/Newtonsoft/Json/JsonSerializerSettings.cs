using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000023 RID: 35
	public class JsonSerializerSettings
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007414 File Offset: 0x00005614
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000741C File Offset: 0x0000561C
		public ReferenceLoopHandling ReferenceLoopHandling { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007428 File Offset: 0x00005628
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007430 File Offset: 0x00005630
		public MissingMemberHandling MissingMemberHandling { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000743C File Offset: 0x0000563C
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007444 File Offset: 0x00005644
		public ObjectCreationHandling ObjectCreationHandling { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007450 File Offset: 0x00005650
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00007458 File Offset: 0x00005658
		public NullValueHandling NullValueHandling { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00007464 File Offset: 0x00005664
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000746C File Offset: 0x0000566C
		public DefaultValueHandling DefaultValueHandling { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00007478 File Offset: 0x00005678
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00007480 File Offset: 0x00005680
		public IList<JsonConverter> Converters { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000748C File Offset: 0x0000568C
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00007494 File Offset: 0x00005694
		public PreserveReferencesHandling PreserveReferencesHandling { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000074A0 File Offset: 0x000056A0
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000074A8 File Offset: 0x000056A8
		public TypeNameHandling TypeNameHandling { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000074B4 File Offset: 0x000056B4
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000074BC File Offset: 0x000056BC
		public ConstructorHandling ConstructorHandling { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000074C8 File Offset: 0x000056C8
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x000074D0 File Offset: 0x000056D0
		public IContractResolver ContractResolver { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x000074DC File Offset: 0x000056DC
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x000074E4 File Offset: 0x000056E4
		public IReferenceResolver ReferenceResolver { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000074F0 File Offset: 0x000056F0
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x000074F8 File Offset: 0x000056F8
		public SerializationBinder Binder { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00007504 File Offset: 0x00005704
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000750C File Offset: 0x0000570C
		public EventHandler<ErrorEventArgs> Error { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00007518 File Offset: 0x00005718
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00007520 File Offset: 0x00005720
		public StreamingContext Context { get; set; }

		// Token: 0x060001AD RID: 429 RVA: 0x0000752C File Offset: 0x0000572C
		public JsonSerializerSettings()
		{
			this.ReferenceLoopHandling = ReferenceLoopHandling.Error;
			this.MissingMemberHandling = MissingMemberHandling.Ignore;
			this.ObjectCreationHandling = ObjectCreationHandling.Auto;
			this.NullValueHandling = NullValueHandling.Include;
			this.DefaultValueHandling = DefaultValueHandling.Include;
			this.PreserveReferencesHandling = PreserveReferencesHandling.None;
			this.TypeNameHandling = TypeNameHandling.None;
			this.Context = JsonSerializerSettings.DefaultContext;
			this.Converters = new List<JsonConverter>();
		}

		// Token: 0x0400005E RID: 94
		internal const ReferenceLoopHandling DefaultReferenceLoopHandling = ReferenceLoopHandling.Error;

		// Token: 0x0400005F RID: 95
		internal const MissingMemberHandling DefaultMissingMemberHandling = MissingMemberHandling.Ignore;

		// Token: 0x04000060 RID: 96
		internal const NullValueHandling DefaultNullValueHandling = NullValueHandling.Include;

		// Token: 0x04000061 RID: 97
		internal const DefaultValueHandling DefaultDefaultValueHandling = DefaultValueHandling.Include;

		// Token: 0x04000062 RID: 98
		internal const ObjectCreationHandling DefaultObjectCreationHandling = ObjectCreationHandling.Auto;

		// Token: 0x04000063 RID: 99
		internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = PreserveReferencesHandling.None;

		// Token: 0x04000064 RID: 100
		internal const ConstructorHandling DefaultConstructorHandling = ConstructorHandling.Default;

		// Token: 0x04000065 RID: 101
		internal const TypeNameHandling DefaultTypeNameHandling = TypeNameHandling.None;

		// Token: 0x04000066 RID: 102
		internal static readonly StreamingContext DefaultContext = default(StreamingContext);
	}
}
