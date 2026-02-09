using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200007E RID: 126
	public class JProperty : JContainer
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00015C78 File Offset: 0x00013E78
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._content;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00015C80 File Offset: 0x00013E80
		public string Name
		{
			[DebuggerStepThrough]
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00015C88 File Offset: 0x00013E88
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00015CA8 File Offset: 0x00013EA8
		public new JToken Value
		{
			[DebuggerStepThrough]
			get
			{
				if (this._content.Count <= 0)
				{
					return null;
				}
				return this._content[0];
			}
			set
			{
				base.CheckReentrancy();
				JToken item = value ?? new JValue(null);
				if (this._content.Count == 0)
				{
					this.InsertItem(0, item, false);
					return;
				}
				this.SetItem(0, item);
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00015CE6 File Offset: 0x00013EE6
		public JProperty(JProperty other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00015D06 File Offset: 0x00013F06
		internal override JToken GetItem(int index)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.Value;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00015D18 File Offset: 0x00013F18
		internal override void SetItem(int index, JToken item)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (JContainer.IsTokenUnchanged(this.Value, item))
			{
				return;
			}
			if (base.Parent != null)
			{
				((JObject)base.Parent).InternalPropertyChanging(this);
			}
			base.SetItem(0, item);
			if (base.Parent != null)
			{
				((JObject)base.Parent).InternalPropertyChanged(this);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00015D77 File Offset: 0x00013F77
		internal override bool RemoveItem(JToken item)
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00015D97 File Offset: 0x00013F97
		internal override void RemoveItemAt(int index)
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00015DB7 File Offset: 0x00013FB7
		internal override void InsertItem(int index, JToken item, bool skipParentCheck)
		{
			if (this.Value != null)
			{
				throw new JsonException("{0} cannot have multiple values.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
			}
			base.InsertItem(0, item, false);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00015DE9 File Offset: 0x00013FE9
		internal override bool ContainsItem(JToken item)
		{
			return this.Value == item;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00015DF4 File Offset: 0x00013FF4
		internal override void ClearItems()
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00015E14 File Offset: 0x00014014
		internal override bool DeepEquals(JToken node)
		{
			JProperty jproperty = node as JProperty;
			return jproperty != null && this._name == jproperty.Name && base.ContentsEqual(jproperty);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00015E47 File Offset: 0x00014047
		internal override JToken CloneToken()
		{
			return new JProperty(this);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00015E4F File Offset: 0x0001404F
		public override JTokenType Type
		{
			[DebuggerStepThrough]
			get
			{
				return JTokenType.Property;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00015E52 File Offset: 0x00014052
		internal JProperty(string name)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00015E77 File Offset: 0x00014077
		public JProperty(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00015E84 File Offset: 0x00014084
		public JProperty(string name, object content)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
			this.Value = (base.IsMultiContent(content) ? new JArray(content) : base.CreateFromContent(content));
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00015ED4 File Offset: 0x000140D4
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WritePropertyName(this._name);
			JToken value = this.Value;
			if (value != null)
			{
				value.WriteTo(writer, converters);
				return;
			}
			writer.WriteNull();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00015F06 File Offset: 0x00014106
		internal override int GetDeepHashCode()
		{
			return this._name.GetHashCode() ^ ((this.Value != null) ? this.Value.GetDeepHashCode() : 0);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00015F2C File Offset: 0x0001412C
		public new static JProperty Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader.");
			}
			while (reader.TokenType == JsonToken.Comment)
			{
				reader.Read();
			}
			if (reader.TokenType != JsonToken.PropertyName)
			{
				throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JProperty jproperty = new JProperty((string)reader.Value);
			jproperty.SetLineInfo(reader as IJsonLineInfo);
			jproperty.ReadTokenFrom(reader);
			return jproperty;
		}

		// Token: 0x040001B3 RID: 435
		private readonly List<JToken> _content = new List<JToken>();

		// Token: 0x040001B4 RID: 436
		private readonly string _name;
	}
}
