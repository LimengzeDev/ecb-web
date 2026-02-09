using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200005D RID: 93
	public class JsonSchema
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00011814 File Offset: 0x0000FA14
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0001181C File Offset: 0x0000FA1C
		public string Id { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00011828 File Offset: 0x0000FA28
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00011830 File Offset: 0x0000FA30
		public string Title { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001183C File Offset: 0x0000FA3C
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00011844 File Offset: 0x0000FA44
		public bool? Optional { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00011850 File Offset: 0x0000FA50
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00011858 File Offset: 0x0000FA58
		public bool? ReadOnly { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00011864 File Offset: 0x0000FA64
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0001186C File Offset: 0x0000FA6C
		public bool? Hidden { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00011878 File Offset: 0x0000FA78
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00011880 File Offset: 0x0000FA80
		public bool? Transient { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001188C File Offset: 0x0000FA8C
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00011894 File Offset: 0x0000FA94
		public string Description { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x000118A0 File Offset: 0x0000FAA0
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x000118A8 File Offset: 0x0000FAA8
		public JsonSchemaType? Type { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000118B4 File Offset: 0x0000FAB4
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x000118BC File Offset: 0x0000FABC
		public string Pattern { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000118C8 File Offset: 0x0000FAC8
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x000118D0 File Offset: 0x0000FAD0
		public int? MinimumLength { get; set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x000118DC File Offset: 0x0000FADC
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x000118E4 File Offset: 0x0000FAE4
		public int? MaximumLength { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000118F0 File Offset: 0x0000FAF0
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x000118F8 File Offset: 0x0000FAF8
		public int? MaximumDecimals { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00011904 File Offset: 0x0000FB04
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0001190C File Offset: 0x0000FB0C
		public double? Minimum { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00011918 File Offset: 0x0000FB18
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00011920 File Offset: 0x0000FB20
		public double? Maximum { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001192C File Offset: 0x0000FB2C
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00011934 File Offset: 0x0000FB34
		public int? MinimumItems { get; set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00011940 File Offset: 0x0000FB40
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x00011948 File Offset: 0x0000FB48
		public int? MaximumItems { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00011954 File Offset: 0x0000FB54
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0001195C File Offset: 0x0000FB5C
		public IList<JsonSchema> Items { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00011968 File Offset: 0x0000FB68
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00011970 File Offset: 0x0000FB70
		public IDictionary<string, JsonSchema> Properties { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001197C File Offset: 0x0000FB7C
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00011984 File Offset: 0x0000FB84
		public JsonSchema AdditionalProperties { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00011990 File Offset: 0x0000FB90
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00011998 File Offset: 0x0000FB98
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x000119A4 File Offset: 0x0000FBA4
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x000119AC File Offset: 0x0000FBAC
		public string Requires { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000119B8 File Offset: 0x0000FBB8
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x000119C0 File Offset: 0x0000FBC0
		public IList<string> Identity { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x000119CC File Offset: 0x0000FBCC
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x000119D4 File Offset: 0x0000FBD4
		public IList<JToken> Enum { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x000119E0 File Offset: 0x0000FBE0
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x000119E8 File Offset: 0x0000FBE8
		public IDictionary<JToken, string> Options { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x000119F4 File Offset: 0x0000FBF4
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x000119FC File Offset: 0x0000FBFC
		public JsonSchemaType? Disallow { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00011A08 File Offset: 0x0000FC08
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x00011A10 File Offset: 0x0000FC10
		public JToken Default { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00011A1C File Offset: 0x0000FC1C
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00011A24 File Offset: 0x0000FC24
		public JsonSchema Extends { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00011A30 File Offset: 0x0000FC30
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x00011A38 File Offset: 0x0000FC38
		public string Format { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00011A44 File Offset: 0x0000FC44
		internal string InternalId
		{
			get
			{
				return this._internalId;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00011A4C File Offset: 0x0000FC4C
		public JsonSchema()
		{
			this.AllowAdditionalProperties = true;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00011A84 File Offset: 0x0000FC84
		public static JsonSchema Read(JsonReader reader)
		{
			return JsonSchema.Read(reader, new JsonSchemaResolver());
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00011A94 File Offset: 0x0000FC94
		public static JsonSchema Read(JsonReader reader, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			JsonSchemaBuilder jsonSchemaBuilder = new JsonSchemaBuilder(resolver);
			return jsonSchemaBuilder.Parse(reader);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00011ACC File Offset: 0x0000FCCC
		public static JsonSchema Parse(string json)
		{
			return JsonSchema.Parse(json, new JsonSchemaResolver());
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00011ADC File Offset: 0x0000FCDC
		public static JsonSchema Parse(string json, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(json, "json");
			JsonReader reader = new JsonTextReader(new StringReader(json));
			return JsonSchema.Read(reader, resolver);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00011B0C File Offset: 0x0000FD0C
		public void WriteTo(JsonWriter writer)
		{
			this.WriteTo(writer, new JsonSchemaResolver());
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00011B1C File Offset: 0x0000FD1C
		public void WriteTo(JsonWriter writer, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			JsonSchemaWriter jsonSchemaWriter = new JsonSchemaWriter(writer, resolver);
			jsonSchemaWriter.WriteSchema(this);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00011B54 File Offset: 0x0000FD54
		public override string ToString()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.WriteTo(new JsonTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented
			});
			return stringWriter.ToString();
		}

		// Token: 0x04000149 RID: 329
		private readonly string _internalId = Guid.NewGuid().ToString("N");
	}
}
