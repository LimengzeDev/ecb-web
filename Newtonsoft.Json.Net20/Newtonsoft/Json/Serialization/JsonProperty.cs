using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000058 RID: 88
	public class JsonProperty
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00011594 File Offset: 0x0000F794
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0001159C File Offset: 0x0000F79C
		public string PropertyName { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000115A8 File Offset: 0x0000F7A8
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000115B0 File Offset: 0x0000F7B0
		public IValueProvider ValueProvider { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000115BC File Offset: 0x0000F7BC
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000115C4 File Offset: 0x0000F7C4
		public Type PropertyType { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000115D0 File Offset: 0x0000F7D0
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000115D8 File Offset: 0x0000F7D8
		public JsonConverter Converter { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000115E4 File Offset: 0x0000F7E4
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000115EC File Offset: 0x0000F7EC
		public bool Ignored { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000115F8 File Offset: 0x0000F7F8
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00011600 File Offset: 0x0000F800
		public bool Readable { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001160C File Offset: 0x0000F80C
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00011614 File Offset: 0x0000F814
		public bool Writable { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00011620 File Offset: 0x0000F820
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00011628 File Offset: 0x0000F828
		public JsonConverter MemberConverter { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00011634 File Offset: 0x0000F834
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0001163C File Offset: 0x0000F83C
		public object DefaultValue { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00011648 File Offset: 0x0000F848
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00011650 File Offset: 0x0000F850
		public Required Required { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001165C File Offset: 0x0000F85C
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00011664 File Offset: 0x0000F864
		public bool? IsReference { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00011670 File Offset: 0x0000F870
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00011678 File Offset: 0x0000F878
		public NullValueHandling? NullValueHandling { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00011684 File Offset: 0x0000F884
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0001168C File Offset: 0x0000F88C
		public DefaultValueHandling? DefaultValueHandling { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00011698 File Offset: 0x0000F898
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x000116A0 File Offset: 0x0000F8A0
		public ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000116AC File Offset: 0x0000F8AC
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x000116B4 File Offset: 0x0000F8B4
		public ObjectCreationHandling? ObjectCreationHandling { get; set; }
	}
}
