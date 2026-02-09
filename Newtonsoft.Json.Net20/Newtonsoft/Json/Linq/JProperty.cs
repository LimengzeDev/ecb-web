using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003E RID: 62
	public class JProperty : JContainer
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
		public string Name
		{
			[DebuggerStepThrough]
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000EBFC File Offset: 0x0000CDFC
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0000EC04 File Offset: 0x0000CE04
		public new JToken Value
		{
			[DebuggerStepThrough]
			get
			{
				return base.Content;
			}
			set
			{
				base.CheckReentrancy();
				JToken jtoken = value ?? new JValue(null);
				if (base.Content == null)
				{
					jtoken = base.EnsureParentToken(jtoken);
					base.Content = jtoken;
					base.Content.Parent = this;
					base.Content.Next = base.Content;
					return;
				}
				base.Content.Replace(jtoken);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000EC70 File Offset: 0x0000CE70
		internal override void ReplaceItem(JToken existing, JToken replacement)
		{
			if (JContainer.IsTokenUnchanged(existing, replacement))
			{
				return;
			}
			if (base.Parent != null)
			{
				((JObject)base.Parent).InternalPropertyChanging(this);
			}
			base.ReplaceItem(existing, replacement);
			if (base.Parent != null)
			{
				((JObject)base.Parent).InternalPropertyChanged(this);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		public JProperty(JProperty other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		internal override void AddItem(bool isLast, JToken previous, JToken item)
		{
			if (this.Value != null)
			{
				throw new Exception("{0} cannot have multiple values.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					typeof(JProperty)
				}));
			}
			this.Value = item;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		internal override JToken GetItem(int index)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.Value;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000ED50 File Offset: 0x0000CF50
		internal override void SetItem(int index, JToken item)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.Value = item;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000ED68 File Offset: 0x0000CF68
		internal override bool RemoveItem(JToken item)
		{
			throw new Exception("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				typeof(JProperty)
			}));
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000EDA8 File Offset: 0x0000CFA8
		internal override void RemoveItemAt(int index)
		{
			throw new Exception("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				typeof(JProperty)
			}));
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000EDE8 File Offset: 0x0000CFE8
		internal override void InsertItem(int index, JToken item)
		{
			throw new Exception("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				typeof(JProperty)
			}));
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000EE28 File Offset: 0x0000D028
		internal override bool ContainsItem(JToken item)
		{
			return this.Value == item;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000EE34 File Offset: 0x0000D034
		internal override void ClearItems()
		{
			throw new Exception("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				typeof(JProperty)
			}));
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000EE74 File Offset: 0x0000D074
		public override JEnumerable<JToken> Children()
		{
			return new JEnumerable<JToken>(this.ChildrenInternal());
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000EE84 File Offset: 0x0000D084
		private IEnumerable<JToken> ChildrenInternal()
		{
			yield return this.Value;
			yield break;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000EEA8 File Offset: 0x0000D0A8
		internal override bool DeepEquals(JToken node)
		{
			JProperty jproperty = node as JProperty;
			return jproperty != null && this._name == jproperty.Name && base.ContentsEqual(jproperty);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
		internal override JToken CloneToken()
		{
			return new JProperty(this);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000EEF0 File Offset: 0x0000D0F0
		public override JTokenType Type
		{
			[DebuggerStepThrough]
			get
			{
				return JTokenType.Property;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
		internal JProperty(string name)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000EF10 File Offset: 0x0000D110
		public JProperty(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000EF1C File Offset: 0x0000D11C
		public JProperty(string name, object content)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
			this.Value = (base.IsMultiContent(content) ? new JArray(content) : base.CreateFromContent(content));
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000EF6C File Offset: 0x0000D16C
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WritePropertyName(this._name);
			this.Value.WriteTo(writer, converters);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000EF88 File Offset: 0x0000D188
		internal override int GetDeepHashCode()
		{
			return this._name.GetHashCode() ^ ((this.Value != null) ? this.Value.GetDeepHashCode() : 0);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
		public static JProperty Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw new Exception("Error reading JProperty from JsonReader.");
			}
			if (reader.TokenType != JsonToken.PropertyName)
			{
				throw new Exception("Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					reader.TokenType
				}));
			}
			JProperty jproperty = new JProperty((string)reader.Value);
			jproperty.SetLineInfo(reader as IJsonLineInfo);
			if (!reader.Read())
			{
				throw new Exception("Error reading JProperty from JsonReader.");
			}
			jproperty.ReadContentFrom(reader);
			return jproperty;
		}

		// Token: 0x040000D4 RID: 212
		private readonly string _name;
	}
}
