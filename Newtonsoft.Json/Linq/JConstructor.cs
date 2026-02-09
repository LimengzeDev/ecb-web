using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000077 RID: 119
	public class JConstructor : JContainer
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001444D File Offset: 0x0001264D
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00014455 File Offset: 0x00012655
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0001445D File Offset: 0x0001265D
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00014466 File Offset: 0x00012666
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Constructor;
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00014469 File Offset: 0x00012669
		public JConstructor()
		{
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001447C File Offset: 0x0001267C
		public JConstructor(JConstructor other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001449C File Offset: 0x0001269C
		public JConstructor(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000144A6 File Offset: 0x000126A6
		public JConstructor(string name, object content) : this(name)
		{
			this.Add(content);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000144B6 File Offset: 0x000126B6
		public JConstructor(string name)
		{
			ValidationUtils.ArgumentNotNullOrEmpty(name, "name");
			this._name = name;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000144DC File Offset: 0x000126DC
		internal override bool DeepEquals(JToken node)
		{
			JConstructor jconstructor = node as JConstructor;
			return jconstructor != null && this._name == jconstructor.Name && base.ContentsEqual(jconstructor);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001450F File Offset: 0x0001270F
		internal override JToken CloneToken()
		{
			return new JConstructor(this);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00014518 File Offset: 0x00012718
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartConstructor(this._name);
			foreach (JToken jtoken in this.Children())
			{
				jtoken.WriteTo(writer, converters);
			}
			writer.WriteEndConstructor();
		}

		// Token: 0x17000126 RID: 294
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Accessed JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				return this.GetItem((int)key);
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Set JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				this.SetItem((int)key, value);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000145F5 File Offset: 0x000127F5
		internal override int GetDeepHashCode()
		{
			return this._name.GetHashCode() ^ base.ContentsHashCode();
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001460C File Offset: 0x0001280C
		public new static JConstructor Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader.");
			}
			while (reader.TokenType == JsonToken.Comment)
			{
				reader.Read();
			}
			if (reader.TokenType != JsonToken.StartConstructor)
			{
				throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JConstructor jconstructor = new JConstructor((string)reader.Value);
			jconstructor.SetLineInfo(reader as IJsonLineInfo);
			jconstructor.ReadTokenFrom(reader);
			return jconstructor;
		}

		// Token: 0x040001A3 RID: 419
		private string _name;

		// Token: 0x040001A4 RID: 420
		private readonly List<JToken> _values = new List<JToken>();
	}
}
