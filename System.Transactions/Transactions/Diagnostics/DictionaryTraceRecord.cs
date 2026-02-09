using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A9 RID: 169
	internal class DictionaryTraceRecord : TraceRecord
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x00017F60 File Offset: 0x00017360
		internal DictionaryTraceRecord(IDictionary dictionary)
		{
			this.dictionary = dictionary;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00017F7C File Offset: 0x0001737C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/DictionaryTraceRecord";
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00017F90 File Offset: 0x00017390
		internal override void WriteTo(XmlWriter xml)
		{
			if (this.dictionary != null)
			{
				foreach (object obj in this.dictionary.Keys)
				{
					xml.WriteElementString(obj.ToString(), this.dictionary[obj].ToString());
				}
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00018014 File Offset: 0x00017414
		public override string ToString()
		{
			string result = null;
			if (this.dictionary != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.dictionary.Keys)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[]
					{
						obj,
						this.dictionary[obj].ToString()
					}));
				}
			}
			return result;
		}

		// Token: 0x04000229 RID: 553
		private IDictionary dictionary;
	}
}
