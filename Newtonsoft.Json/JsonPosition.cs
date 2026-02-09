using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200002E RID: 46
	internal struct JsonPosition
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00007089 File Offset: 0x00005289
		public JsonPosition(JsonContainerType type)
		{
			this.Type = type;
			this.HasIndex = JsonPosition.TypeHasIndex(type);
			this.Position = -1;
			this.PropertyName = null;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000070AC File Offset: 0x000052AC
		internal void WriteTo(StringBuilder sb)
		{
			switch (this.Type)
			{
			case JsonContainerType.Object:
				if (sb.Length > 0)
				{
					sb.Append(".");
				}
				sb.Append(this.PropertyName);
				return;
			case JsonContainerType.Array:
			case JsonContainerType.Constructor:
				sb.Append("[");
				sb.Append(this.Position);
				sb.Append("]");
				return;
			default:
				return;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000711D File Offset: 0x0000531D
		internal static bool TypeHasIndex(JsonContainerType type)
		{
			return type == JsonContainerType.Array || type == JsonContainerType.Constructor;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000712C File Offset: 0x0000532C
		internal static string BuildPath(IEnumerable<JsonPosition> positions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (JsonPosition jsonPosition in positions)
			{
				jsonPosition.WriteTo(stringBuilder);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007184 File Offset: 0x00005384
		internal static string FormatMessage(IJsonLineInfo lineInfo, string path, string message)
		{
			if (!message.EndsWith(Environment.NewLine))
			{
				message = message.Trim();
				if (!message.EndsWith("."))
				{
					message += ".";
				}
				message += " ";
			}
			message += "Path '{0}'".FormatWith(CultureInfo.InvariantCulture, path);
			if (lineInfo != null && lineInfo.HasLineInfo())
			{
				message += ", line {0}, position {1}".FormatWith(CultureInfo.InvariantCulture, lineInfo.LineNumber, lineInfo.LinePosition);
			}
			message += ".";
			return message;
		}

		// Token: 0x040000A5 RID: 165
		internal JsonContainerType Type;

		// Token: 0x040000A6 RID: 166
		internal int Position;

		// Token: 0x040000A7 RID: 167
		internal string PropertyName;

		// Token: 0x040000A8 RID: 168
		internal bool HasIndex;
	}
}
