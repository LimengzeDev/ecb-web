using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000039 RID: 57
	public class JConstructor : JContainer
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000D984 File Offset: 0x0000BB84
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000D98C File Offset: 0x0000BB8C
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000D998 File Offset: 0x0000BB98
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Constructor;
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000D99C File Offset: 0x0000BB9C
		public JConstructor()
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
		public JConstructor(JConstructor other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000D9BC File Offset: 0x0000BBBC
		public JConstructor(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		public JConstructor(string name, object content) : this(name)
		{
			base.Add(content);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
		public JConstructor(string name)
		{
			ValidationUtils.ArgumentNotNullOrEmpty(name, "name");
			this._name = name;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000D9F4 File Offset: 0x0000BBF4
		internal override bool DeepEquals(JToken node)
		{
			JConstructor jconstructor = node as JConstructor;
			return jconstructor != null && this._name == jconstructor.Name && base.ContentsEqual(jconstructor);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000DA34 File Offset: 0x0000BC34
		internal override JToken CloneToken()
		{
			return new JConstructor(this);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000DA3C File Offset: 0x0000BC3C
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartConstructor(this._name);
			foreach (JToken jtoken in this.Children())
			{
				jtoken.WriteTo(writer, converters);
			}
			writer.WriteEndConstructor();
		}

		// Token: 0x1700007F RID: 127
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Accessed JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				return this.GetItem((int)key);
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Set JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				this.SetItem((int)key, value);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000DB68 File Offset: 0x0000BD68
		internal override int GetDeepHashCode()
		{
			return this._name.GetHashCode() ^ base.ContentsHashCode();
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000DB7C File Offset: 0x0000BD7C
		public static JConstructor Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw new Exception("Error reading JConstructor from JsonReader.");
			}
			if (reader.TokenType != JsonToken.StartConstructor)
			{
				throw new Exception("Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					reader.TokenType
				}));
			}
			JConstructor jconstructor = new JConstructor((string)reader.Value);
			jconstructor.SetLineInfo(reader as IJsonLineInfo);
			if (!reader.Read())
			{
				throw new Exception("Error reading JConstructor from JsonReader.");
			}
			jconstructor.ReadContentFrom(reader);
			return jconstructor;
		}

		// Token: 0x040000CC RID: 204
		private string _name;
	}
}
