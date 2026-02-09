using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace System.Net.Http
{
	// Token: 0x0200006B RID: 107
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class UriExtensions
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public static NameValueCollection ParseQueryString(this Uri address)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			return new FormDataCollection(address).ReadAsNameValueCollection();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		public static bool TryReadQueryAsJson(this Uri address, out JObject value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			return FormUrlEncodedJson.TryParse(nameValuePairs, out value);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		public static bool TryReadQueryAs(this Uri address, Type type, out object value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			JObject token;
			if (FormUrlEncodedJson.TryParse(nameValuePairs, out token))
			{
				using (JTokenReader jtokenReader = new JTokenReader(token))
				{
					value = new JsonSerializer().Deserialize(jtokenReader, type);
				}
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000E174 File Offset: 0x0000C374
		public static bool TryReadQueryAs<T>(this Uri address, out T value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			JObject jobject;
			if (FormUrlEncodedJson.TryParse(nameValuePairs, out jobject))
			{
				value = jobject.ToObject<T>();
				return true;
			}
			value = default(T);
			return false;
		}
	}
}
