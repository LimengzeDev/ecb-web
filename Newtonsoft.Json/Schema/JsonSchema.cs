using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200009A RID: 154
	public class JsonSchema
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x000194B4 File Offset: 0x000176B4
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x000194BC File Offset: 0x000176BC
		public string Id { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x000194C5 File Offset: 0x000176C5
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x000194CD File Offset: 0x000176CD
		public string Title { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x000194D6 File Offset: 0x000176D6
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x000194DE File Offset: 0x000176DE
		public bool? Required { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x000194E7 File Offset: 0x000176E7
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x000194EF File Offset: 0x000176EF
		public bool? ReadOnly { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x000194F8 File Offset: 0x000176F8
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00019500 File Offset: 0x00017700
		public bool? Hidden { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00019509 File Offset: 0x00017709
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00019511 File Offset: 0x00017711
		public bool? Transient { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001951A File Offset: 0x0001771A
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00019522 File Offset: 0x00017722
		public string Description { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0001952B File Offset: 0x0001772B
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00019533 File Offset: 0x00017733
		public JsonSchemaType? Type { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0001953C File Offset: 0x0001773C
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00019544 File Offset: 0x00017744
		public string Pattern { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0001954D File Offset: 0x0001774D
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00019555 File Offset: 0x00017755
		public int? MinimumLength { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0001955E File Offset: 0x0001775E
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x00019566 File Offset: 0x00017766
		public int? MaximumLength { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0001956F File Offset: 0x0001776F
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00019577 File Offset: 0x00017777
		public double? DivisibleBy { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00019580 File Offset: 0x00017780
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x00019588 File Offset: 0x00017788
		public double? Minimum { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00019591 File Offset: 0x00017791
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00019599 File Offset: 0x00017799
		public double? Maximum { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000195A2 File Offset: 0x000177A2
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x000195AA File Offset: 0x000177AA
		public bool? ExclusiveMinimum { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x000195B3 File Offset: 0x000177B3
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x000195BB File Offset: 0x000177BB
		public bool? ExclusiveMaximum { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x000195C4 File Offset: 0x000177C4
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x000195CC File Offset: 0x000177CC
		public int? MinimumItems { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x000195D5 File Offset: 0x000177D5
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x000195DD File Offset: 0x000177DD
		public int? MaximumItems { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000195E6 File Offset: 0x000177E6
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x000195EE File Offset: 0x000177EE
		public IList<JsonSchema> Items { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x000195F7 File Offset: 0x000177F7
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x000195FF File Offset: 0x000177FF
		public IDictionary<string, JsonSchema> Properties { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00019608 File Offset: 0x00017808
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x00019610 File Offset: 0x00017810
		public JsonSchema AdditionalProperties { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00019619 File Offset: 0x00017819
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x00019621 File Offset: 0x00017821
		public IDictionary<string, JsonSchema> PatternProperties { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001962A File Offset: 0x0001782A
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x00019632 File Offset: 0x00017832
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001963B File Offset: 0x0001783B
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00019643 File Offset: 0x00017843
		public string Requires { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001964C File Offset: 0x0001784C
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00019654 File Offset: 0x00017854
		public IList<string> Identity { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001965D File Offset: 0x0001785D
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x00019665 File Offset: 0x00017865
		public IList<JToken> Enum { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001966E File Offset: 0x0001786E
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00019676 File Offset: 0x00017876
		public IDictionary<JToken, string> Options { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x0001967F File Offset: 0x0001787F
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00019687 File Offset: 0x00017887
		public JsonSchemaType? Disallow { get; set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00019690 File Offset: 0x00017890
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x00019698 File Offset: 0x00017898
		public JToken Default { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x000196A1 File Offset: 0x000178A1
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x000196A9 File Offset: 0x000178A9
		public JsonSchema Extends { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000196B2 File Offset: 0x000178B2
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x000196BA File Offset: 0x000178BA
		public string Format { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x000196C3 File Offset: 0x000178C3
		internal string InternalId
		{
			get
			{
				return this._internalId;
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000196CC File Offset: 0x000178CC
		public JsonSchema()
		{
			this.AllowAdditionalProperties = true;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000196FE File Offset: 0x000178FE
		public static JsonSchema Read(JsonReader reader)
		{
			return JsonSchema.Read(reader, new JsonSchemaResolver());
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001970C File Offset: 0x0001790C
		public static JsonSchema Read(JsonReader reader, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			JsonSchemaBuilder jsonSchemaBuilder = new JsonSchemaBuilder(resolver);
			return jsonSchemaBuilder.Parse(reader);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001973D File Offset: 0x0001793D
		public static JsonSchema Parse(string json)
		{
			return JsonSchema.Parse(json, new JsonSchemaResolver());
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001974C File Offset: 0x0001794C
		public static JsonSchema Parse(string json, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(json, "json");
			JsonReader reader = new JsonTextReader(new StringReader(json));
			return JsonSchema.Read(reader, resolver);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00019777 File Offset: 0x00017977
		public void WriteTo(JsonWriter writer)
		{
			this.WriteTo(writer, new JsonSchemaResolver());
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00019788 File Offset: 0x00017988
		public void WriteTo(JsonWriter writer, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			JsonSchemaWriter jsonSchemaWriter = new JsonSchemaWriter(writer, resolver);
			jsonSchemaWriter.WriteSchema(this);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000197BC File Offset: 0x000179BC
		public override string ToString()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.WriteTo(new JsonTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented
			});
			return stringWriter.ToString();
		}

		// Token: 0x0400024C RID: 588
		private readonly string _internalId = Guid.NewGuid().ToString("N");
	}
}
