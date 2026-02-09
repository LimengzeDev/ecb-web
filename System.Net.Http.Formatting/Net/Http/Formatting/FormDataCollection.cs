using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http.Formatting.Internal;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Properties;
using System.Text;
using System.Threading;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000023 RID: 35
	public class FormDataCollection : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00005403 File Offset: 0x00003603
		public FormDataCollection(IEnumerable<KeyValuePair<string, string>> pairs)
		{
			if (pairs == null)
			{
				throw Error.ArgumentNull("pairs");
			}
			this._pairs = pairs;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005420 File Offset: 0x00003620
		public FormDataCollection(Uri uri)
		{
			if (uri == null)
			{
				throw Error.ArgumentNull("uri");
			}
			string text = uri.Query;
			if (text != null && text.Length > 0 && text[0] == '?')
			{
				text = text.Substring(1);
			}
			this._pairs = FormDataCollection.ParseQueryString(text);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005479 File Offset: 0x00003679
		public FormDataCollection(string query)
		{
			this._pairs = FormDataCollection.ParseQueryString(query);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005490 File Offset: 0x00003690
		private static IEnumerable<KeyValuePair<string, string>> ParseQueryString(string query)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			if (string.IsNullOrWhiteSpace(query))
			{
				return list;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(query);
			FormUrlEncodedParser formUrlEncodedParser = new FormUrlEncodedParser(list, long.MaxValue);
			int num = 0;
			FormUrlEncodedParser formUrlEncodedParser2 = formUrlEncodedParser;
			bool isFinal = true;
			ParserState parserState = formUrlEncodedParser2.ParseBuffer(bytes, bytes.Length, ref num, isFinal);
			if (parserState != ParserState.Done)
			{
				throw Error.InvalidOperation(Resources.FormUrlEncodedParseError, new object[]
				{
					num
				});
			}
			return list;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005504 File Offset: 0x00003704
		public NameValueCollection ReadAsNameValueCollection()
		{
			if (this._nameValueCollection == null)
			{
				NameValueCollection value = HttpValueCollection.Create(this);
				Interlocked.Exchange<NameValueCollection>(ref this._nameValueCollection, value);
			}
			return this._nameValueCollection;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005533 File Offset: 0x00003733
		public string Get(string key)
		{
			return this.ReadAsNameValueCollection().Get(key);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005541 File Offset: 0x00003741
		public string[] GetValues(string key)
		{
			return this.ReadAsNameValueCollection().GetValues(key);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000554F File Offset: 0x0000374F
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return this._pairs.GetEnumerator();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000555C File Offset: 0x0000375C
		IEnumerator IEnumerable.GetEnumerator()
		{
			IEnumerable pairs = this._pairs;
			return pairs.GetEnumerator();
		}

		// Token: 0x0400003C RID: 60
		private readonly IEnumerable<KeyValuePair<string, string>> _pairs;

		// Token: 0x0400003D RID: 61
		private NameValueCollection _nameValueCollection;
	}
}
