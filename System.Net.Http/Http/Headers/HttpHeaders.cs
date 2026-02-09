using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x0200001A RID: 26
	public abstract class HttpHeaders : IEnumerable<KeyValuePair<string, IEnumerable<string>>>, IEnumerable
	{
		// Token: 0x0600014C RID: 332 RVA: 0x000068BC File Offset: 0x00004ABC
		public void Add(string name, string value)
		{
			this.CheckHeaderName(name);
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo;
			bool flag;
			this.PrepareHeaderInfoForAdd(name, out headerStoreItemInfo, out flag);
			this.ParseAndAddValue(name, headerStoreItemInfo, value);
			if (flag && headerStoreItemInfo.ParsedValue != null)
			{
				this.AddHeaderToStore(name, headerStoreItemInfo);
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000068F8 File Offset: 0x00004AF8
		public void Add(string name, IEnumerable<string> values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			this.CheckHeaderName(name);
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo;
			bool flag;
			this.PrepareHeaderInfoForAdd(name, out headerStoreItemInfo, out flag);
			try
			{
				foreach (string value in values)
				{
					this.ParseAndAddValue(name, headerStoreItemInfo, value);
				}
			}
			finally
			{
				if (flag && headerStoreItemInfo.ParsedValue != null)
				{
					this.AddHeaderToStore(name, headerStoreItemInfo);
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006984 File Offset: 0x00004B84
		public bool TryAddWithoutValidation(string name, string value)
		{
			if (!this.TryCheckHeaderName(name))
			{
				return false;
			}
			if (value == null)
			{
				value = string.Empty;
			}
			HttpHeaders.HeaderStoreItemInfo orCreateHeaderInfo = this.GetOrCreateHeaderInfo(name, false);
			HttpHeaders.AddValue(orCreateHeaderInfo, value, HttpHeaders.StoreLocation.Raw);
			return true;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000069B8 File Offset: 0x00004BB8
		public bool TryAddWithoutValidation(string name, IEnumerable<string> values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (!this.TryCheckHeaderName(name))
			{
				return false;
			}
			HttpHeaders.HeaderStoreItemInfo orCreateHeaderInfo = this.GetOrCreateHeaderInfo(name, false);
			foreach (string text in values)
			{
				HttpHeaders.AddValue(orCreateHeaderInfo, text ?? string.Empty, HttpHeaders.StoreLocation.Raw);
			}
			return true;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006A30 File Offset: 0x00004C30
		public void Clear()
		{
			if (this.headerStore != null)
			{
				this.headerStore.Clear();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006A45 File Offset: 0x00004C45
		public bool Remove(string name)
		{
			this.CheckHeaderName(name);
			return this.headerStore != null && this.headerStore.Remove(name);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006A64 File Offset: 0x00004C64
		public IEnumerable<string> GetValues(string name)
		{
			this.CheckHeaderName(name);
			IEnumerable<string> result;
			if (!this.TryGetValues(name, out result))
			{
				throw new InvalidOperationException(SR.net_http_headers_not_found);
			}
			return result;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006A90 File Offset: 0x00004C90
		public bool TryGetValues(string name, out IEnumerable<string> values)
		{
			if (!this.TryCheckHeaderName(name))
			{
				values = null;
				return false;
			}
			if (this.headerStore == null)
			{
				values = null;
				return false;
			}
			HttpHeaders.HeaderStoreItemInfo info = null;
			if (this.TryGetAndParseHeaderInfo(name, out info))
			{
				values = HttpHeaders.GetValuesAsStrings(info);
				return true;
			}
			values = null;
			return false;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006AD4 File Offset: 0x00004CD4
		public bool Contains(string name)
		{
			this.CheckHeaderName(name);
			if (this.headerStore == null)
			{
				return false;
			}
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = null;
			return this.TryGetAndParseHeaderInfo(name, out headerStoreItemInfo);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006B00 File Offset: 0x00004D00
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in this)
			{
				stringBuilder.Append(keyValuePair.Key);
				stringBuilder.Append(": ");
				stringBuilder.Append(this.GetHeaderString(keyValuePair.Key));
				stringBuilder.Append("\r\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006D70 File Offset: 0x00004F70
		internal IEnumerable<KeyValuePair<string, string>> GetHeaderStrings()
		{
			if (this.headerStore != null)
			{
				foreach (KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> header in this.headerStore)
				{
					KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair = header;
					HttpHeaders.HeaderStoreItemInfo info = keyValuePair.Value;
					string stringValue = this.GetHeaderString(info);
					KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair2 = header;
					yield return new KeyValuePair<string, string>(keyValuePair2.Key, stringValue);
				}
			}
			yield break;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006D8D File Offset: 0x00004F8D
		internal string GetHeaderString(string headerName)
		{
			return this.GetHeaderString(headerName, null);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006D98 File Offset: 0x00004F98
		internal string GetHeaderString(string headerName, object exclude)
		{
			HttpHeaders.HeaderStoreItemInfo info;
			if (!this.TryGetHeaderInfo(headerName, out info))
			{
				return string.Empty;
			}
			return this.GetHeaderString(info, exclude);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006DBE File Offset: 0x00004FBE
		private string GetHeaderString(HttpHeaders.HeaderStoreItemInfo info)
		{
			return this.GetHeaderString(info, null);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006DC8 File Offset: 0x00004FC8
		private string GetHeaderString(HttpHeaders.HeaderStoreItemInfo info, object exclude)
		{
			string result = string.Empty;
			string[] valuesAsStrings = HttpHeaders.GetValuesAsStrings(info, exclude);
			if (valuesAsStrings.Length == 1)
			{
				result = valuesAsStrings[0];
			}
			else
			{
				string separator = ", ";
				if (info.Parser != null && info.Parser.SupportsMultipleValues)
				{
					separator = info.Parser.Separator;
				}
				result = string.Join(separator, valuesAsStrings);
			}
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007070 File Offset: 0x00005270
		public IEnumerator<KeyValuePair<string, IEnumerable<string>>> GetEnumerator()
		{
			if (this.headerStore != null)
			{
				List<string> invalidHeaders = null;
				foreach (KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> header in this.headerStore)
				{
					KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair = header;
					HttpHeaders.HeaderStoreItemInfo info = keyValuePair.Value;
					KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair2 = header;
					if (!this.ParseRawHeaderValues(keyValuePair2.Key, info, false))
					{
						if (invalidHeaders == null)
						{
							invalidHeaders = new List<string>();
						}
						List<string> list = invalidHeaders;
						KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair3 = header;
						list.Add(keyValuePair3.Key);
					}
					else
					{
						string[] values = HttpHeaders.GetValuesAsStrings(info);
						KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair4 = header;
						yield return new KeyValuePair<string, IEnumerable<string>>(keyValuePair4.Key, values);
					}
				}
				if (invalidHeaders != null)
				{
					using (List<string>.Enumerator enumerator2 = invalidHeaders.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string key = enumerator2.Current;
							this.headerStore.Remove(key);
						}
						yield break;
					}
				}
			}
			yield break;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000708C File Offset: 0x0000528C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007094 File Offset: 0x00005294
		internal void SetConfiguration(Dictionary<string, HttpHeaderParser> parserStore, HashSet<string> invalidHeaders)
		{
			this.parserStore = parserStore;
			this.invalidHeaders = invalidHeaders;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000070A4 File Offset: 0x000052A4
		internal void AddParsedValue(string name, object value)
		{
			HttpHeaders.HeaderStoreItemInfo orCreateHeaderInfo = this.GetOrCreateHeaderInfo(name, true);
			HttpHeaders.AddValue(orCreateHeaderInfo, value, HttpHeaders.StoreLocation.Parsed);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000070C4 File Offset: 0x000052C4
		internal void SetParsedValue(string name, object value)
		{
			HttpHeaders.HeaderStoreItemInfo orCreateHeaderInfo = this.GetOrCreateHeaderInfo(name, true);
			orCreateHeaderInfo.InvalidValue = null;
			orCreateHeaderInfo.ParsedValue = null;
			orCreateHeaderInfo.RawValue = null;
			HttpHeaders.AddValue(orCreateHeaderInfo, value, HttpHeaders.StoreLocation.Parsed);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000070F7 File Offset: 0x000052F7
		internal void SetOrRemoveParsedValue(string name, object value)
		{
			if (value == null)
			{
				this.Remove(name);
				return;
			}
			this.SetParsedValue(name, value);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007110 File Offset: 0x00005310
		internal bool RemoveParsedValue(string name, object value)
		{
			if (this.headerStore == null)
			{
				return false;
			}
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = null;
			if (!this.TryGetAndParseHeaderInfo(name, out headerStoreItemInfo))
			{
				return false;
			}
			bool result = false;
			if (headerStoreItemInfo.ParsedValue == null)
			{
				return false;
			}
			IEqualityComparer comparer = headerStoreItemInfo.Parser.Comparer;
			List<object> list = headerStoreItemInfo.ParsedValue as List<object>;
			if (list == null)
			{
				if (this.AreEqual(value, headerStoreItemInfo.ParsedValue, comparer))
				{
					headerStoreItemInfo.ParsedValue = null;
					result = true;
				}
			}
			else
			{
				foreach (object obj in list)
				{
					if (this.AreEqual(value, obj, comparer))
					{
						result = list.Remove(obj);
						break;
					}
				}
				if (list.Count == 0)
				{
					headerStoreItemInfo.ParsedValue = null;
				}
			}
			if (headerStoreItemInfo.IsEmpty)
			{
				this.Remove(name);
			}
			return result;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000071F0 File Offset: 0x000053F0
		internal bool ContainsParsedValue(string name, object value)
		{
			if (this.headerStore == null)
			{
				return false;
			}
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = null;
			if (!this.TryGetAndParseHeaderInfo(name, out headerStoreItemInfo))
			{
				return false;
			}
			if (headerStoreItemInfo.ParsedValue == null)
			{
				return false;
			}
			List<object> list = headerStoreItemInfo.ParsedValue as List<object>;
			IEqualityComparer comparer = headerStoreItemInfo.Parser.Comparer;
			if (list == null)
			{
				return this.AreEqual(value, headerStoreItemInfo.ParsedValue, comparer);
			}
			foreach (object storeValue in list)
			{
				if (this.AreEqual(value, storeValue, comparer))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000729C File Offset: 0x0000549C
		internal virtual void AddHeaders(HttpHeaders sourceHeaders)
		{
			if (sourceHeaders.headerStore == null)
			{
				return;
			}
			List<string> list = null;
			foreach (KeyValuePair<string, HttpHeaders.HeaderStoreItemInfo> keyValuePair in sourceHeaders.headerStore)
			{
				if (this.headerStore == null || !this.headerStore.ContainsKey(keyValuePair.Key))
				{
					HttpHeaders.HeaderStoreItemInfo value = keyValuePair.Value;
					if (!sourceHeaders.ParseRawHeaderValues(keyValuePair.Key, value, false))
					{
						if (list == null)
						{
							list = new List<string>();
						}
						list.Add(keyValuePair.Key);
					}
					else
					{
						this.AddHeaderInfo(keyValuePair.Key, value);
					}
				}
			}
			if (list != null)
			{
				foreach (string key in list)
				{
					sourceHeaders.headerStore.Remove(key);
				}
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007398 File Offset: 0x00005598
		private void AddHeaderInfo(string headerName, HttpHeaders.HeaderStoreItemInfo sourceInfo)
		{
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = this.CreateAndAddHeaderToStore(headerName);
			if (headerStoreItemInfo.Parser == null)
			{
				headerStoreItemInfo.ParsedValue = HttpHeaders.CloneStringHeaderInfoValues(sourceInfo.ParsedValue);
				return;
			}
			headerStoreItemInfo.InvalidValue = HttpHeaders.CloneStringHeaderInfoValues(sourceInfo.InvalidValue);
			if (sourceInfo.ParsedValue != null)
			{
				List<object> list = sourceInfo.ParsedValue as List<object>;
				if (list == null)
				{
					HttpHeaders.CloneAndAddValue(headerStoreItemInfo, sourceInfo.ParsedValue);
					return;
				}
				foreach (object source in list)
				{
					HttpHeaders.CloneAndAddValue(headerStoreItemInfo, source);
				}
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00007440 File Offset: 0x00005640
		private static void CloneAndAddValue(HttpHeaders.HeaderStoreItemInfo destinationInfo, object source)
		{
			ICloneable cloneable = source as ICloneable;
			if (cloneable != null)
			{
				HttpHeaders.AddValue(destinationInfo, cloneable.Clone(), HttpHeaders.StoreLocation.Parsed);
				return;
			}
			HttpHeaders.AddValue(destinationInfo, source, HttpHeaders.StoreLocation.Parsed);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007470 File Offset: 0x00005670
		private static object CloneStringHeaderInfoValues(object source)
		{
			if (source == null)
			{
				return null;
			}
			List<object> list = source as List<object>;
			if (list == null)
			{
				return source;
			}
			return new List<object>(list);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007494 File Offset: 0x00005694
		private HttpHeaders.HeaderStoreItemInfo GetOrCreateHeaderInfo(string name, bool parseRawValues)
		{
			HttpHeaders.HeaderStoreItemInfo result = null;
			bool flag;
			if (parseRawValues)
			{
				flag = this.TryGetAndParseHeaderInfo(name, out result);
			}
			else
			{
				flag = this.TryGetHeaderInfo(name, out result);
			}
			if (!flag)
			{
				result = this.CreateAndAddHeaderToStore(name);
			}
			return result;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000074CC File Offset: 0x000056CC
		private HttpHeaders.HeaderStoreItemInfo CreateAndAddHeaderToStore(string name)
		{
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = new HttpHeaders.HeaderStoreItemInfo(this.GetParser(name));
			this.AddHeaderToStore(name, headerStoreItemInfo);
			return headerStoreItemInfo;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000074EF File Offset: 0x000056EF
		private void AddHeaderToStore(string name, HttpHeaders.HeaderStoreItemInfo info)
		{
			if (this.headerStore == null)
			{
				this.headerStore = new Dictionary<string, HttpHeaders.HeaderStoreItemInfo>(StringComparer.OrdinalIgnoreCase);
			}
			this.headerStore.Add(name, info);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00007516 File Offset: 0x00005716
		private bool TryGetHeaderInfo(string name, out HttpHeaders.HeaderStoreItemInfo info)
		{
			if (this.headerStore == null)
			{
				info = null;
				return false;
			}
			return this.headerStore.TryGetValue(name, out info);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007532 File Offset: 0x00005732
		private bool TryGetAndParseHeaderInfo(string name, out HttpHeaders.HeaderStoreItemInfo info)
		{
			return this.TryGetHeaderInfo(name, out info) && this.ParseRawHeaderValues(name, info, true);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000754C File Offset: 0x0000574C
		private bool ParseRawHeaderValues(string name, HttpHeaders.HeaderStoreItemInfo info, bool removeEmptyHeader)
		{
			lock (info)
			{
				if (info.RawValue != null)
				{
					List<string> list = info.RawValue as List<string>;
					if (list == null)
					{
						HttpHeaders.ParseSingleRawHeaderValue(name, info);
					}
					else
					{
						HttpHeaders.ParseMultipleRawHeaderValues(name, info, list);
					}
					info.RawValue = null;
					if (info.InvalidValue == null && info.ParsedValue == null)
					{
						if (removeEmptyHeader)
						{
							this.headerStore.Remove(name);
						}
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000075D8 File Offset: 0x000057D8
		private static void ParseMultipleRawHeaderValues(string name, HttpHeaders.HeaderStoreItemInfo info, List<string> rawValues)
		{
			if (info.Parser == null)
			{
				using (List<string>.Enumerator enumerator = rawValues.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string value = enumerator.Current;
						if (!HttpHeaders.ContainsInvalidNewLine(value, name))
						{
							HttpHeaders.AddValue(info, value, HttpHeaders.StoreLocation.Parsed);
						}
					}
					return;
				}
			}
			foreach (string text in rawValues)
			{
				if (!HttpHeaders.TryParseAndAddRawHeaderValue(name, info, text, true) && Logging.On)
				{
					Logging.PrintWarning(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_headers_invalid_value, new object[]
					{
						name,
						text
					}));
				}
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000076B0 File Offset: 0x000058B0
		private static void ParseSingleRawHeaderValue(string name, HttpHeaders.HeaderStoreItemInfo info)
		{
			string text = info.RawValue as string;
			if (info.Parser == null)
			{
				if (!HttpHeaders.ContainsInvalidNewLine(text, name))
				{
					info.ParsedValue = info.RawValue;
					return;
				}
			}
			else if (!HttpHeaders.TryParseAndAddRawHeaderValue(name, info, text, true) && Logging.On)
			{
				Logging.PrintWarning(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_headers_invalid_value, new object[]
				{
					name,
					text
				}));
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007724 File Offset: 0x00005924
		internal bool TryParseAndAddValue(string name, string value)
		{
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo;
			bool flag;
			this.PrepareHeaderInfoForAdd(name, out headerStoreItemInfo, out flag);
			bool flag2 = HttpHeaders.TryParseAndAddRawHeaderValue(name, headerStoreItemInfo, value, false);
			if (flag2 && flag && headerStoreItemInfo.ParsedValue != null)
			{
				this.AddHeaderToStore(name, headerStoreItemInfo);
			}
			return flag2;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007760 File Offset: 0x00005960
		private static bool TryParseAndAddRawHeaderValue(string name, HttpHeaders.HeaderStoreItemInfo info, string value, bool addWhenInvalid)
		{
			if (!info.CanAddValue)
			{
				if (addWhenInvalid)
				{
					HttpHeaders.AddValue(info, value ?? string.Empty, HttpHeaders.StoreLocation.Invalid);
				}
				return false;
			}
			int i = 0;
			object obj = null;
			if (!info.Parser.TryParseValue(value, info.ParsedValue, ref i, out obj))
			{
				if (!HttpHeaders.ContainsInvalidNewLine(value, name) && addWhenInvalid)
				{
					HttpHeaders.AddValue(info, value ?? string.Empty, HttpHeaders.StoreLocation.Invalid);
				}
				return false;
			}
			if (value == null || i == value.Length)
			{
				if (obj != null)
				{
					HttpHeaders.AddValue(info, obj, HttpHeaders.StoreLocation.Parsed);
				}
				return true;
			}
			List<object> list = new List<object>();
			if (obj != null)
			{
				list.Add(obj);
			}
			while (i < value.Length)
			{
				if (!info.Parser.TryParseValue(value, info.ParsedValue, ref i, out obj))
				{
					if (!HttpHeaders.ContainsInvalidNewLine(value, name) && addWhenInvalid)
					{
						HttpHeaders.AddValue(info, value, HttpHeaders.StoreLocation.Invalid);
					}
					return false;
				}
				if (obj != null)
				{
					list.Add(obj);
				}
			}
			foreach (object value2 in list)
			{
				HttpHeaders.AddValue(info, value2, HttpHeaders.StoreLocation.Parsed);
			}
			return true;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000787C File Offset: 0x00005A7C
		private static void AddValue(HttpHeaders.HeaderStoreItemInfo info, object value, HttpHeaders.StoreLocation location)
		{
			object obj = null;
			switch (location)
			{
			case HttpHeaders.StoreLocation.Raw:
				obj = info.RawValue;
				HttpHeaders.AddValueToStoreValue<string>(info, value, ref obj);
				info.RawValue = obj;
				return;
			case HttpHeaders.StoreLocation.Invalid:
				obj = info.InvalidValue;
				HttpHeaders.AddValueToStoreValue<string>(info, value, ref obj);
				info.InvalidValue = obj;
				return;
			case HttpHeaders.StoreLocation.Parsed:
				obj = info.ParsedValue;
				HttpHeaders.AddValueToStoreValue<object>(info, value, ref obj);
				info.ParsedValue = obj;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000078E8 File Offset: 0x00005AE8
		private static void AddValueToStoreValue<T>(HttpHeaders.HeaderStoreItemInfo info, object value, ref object currentStoreValue) where T : class
		{
			if (currentStoreValue == null)
			{
				currentStoreValue = value;
				return;
			}
			List<T> list = currentStoreValue as List<T>;
			if (list == null)
			{
				list = new List<T>(2);
				list.Add(currentStoreValue as T);
				currentStoreValue = list;
			}
			list.Add(value as T);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007938 File Offset: 0x00005B38
		internal object GetParsedValues(string name)
		{
			HttpHeaders.HeaderStoreItemInfo headerStoreItemInfo = null;
			if (!this.TryGetAndParseHeaderInfo(name, out headerStoreItemInfo))
			{
				return null;
			}
			return headerStoreItemInfo.ParsedValue;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000795A File Offset: 0x00005B5A
		private void PrepareHeaderInfoForAdd(string name, out HttpHeaders.HeaderStoreItemInfo info, out bool addToStore)
		{
			info = null;
			addToStore = false;
			if (!this.TryGetAndParseHeaderInfo(name, out info))
			{
				info = new HttpHeaders.HeaderStoreItemInfo(this.GetParser(name));
				addToStore = true;
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007980 File Offset: 0x00005B80
		private void ParseAndAddValue(string name, HttpHeaders.HeaderStoreItemInfo info, string value)
		{
			if (info.Parser == null)
			{
				HttpHeaders.CheckInvalidNewLine(value);
				HttpHeaders.AddValue(info, value ?? string.Empty, HttpHeaders.StoreLocation.Parsed);
				return;
			}
			if (!info.CanAddValue)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_single_value_header, new object[]
				{
					name
				}));
			}
			int i = 0;
			object obj = info.Parser.ParseValue(value, info.ParsedValue, ref i);
			if (value == null || i == value.Length)
			{
				if (obj != null)
				{
					HttpHeaders.AddValue(info, obj, HttpHeaders.StoreLocation.Parsed);
				}
				return;
			}
			List<object> list = new List<object>();
			if (obj != null)
			{
				list.Add(obj);
			}
			while (i < value.Length)
			{
				obj = info.Parser.ParseValue(value, info.ParsedValue, ref i);
				if (obj != null)
				{
					list.Add(obj);
				}
			}
			foreach (object value2 in list)
			{
				HttpHeaders.AddValue(info, value2, HttpHeaders.StoreLocation.Parsed);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00007A88 File Offset: 0x00005C88
		private HttpHeaderParser GetParser(string name)
		{
			if (this.parserStore == null)
			{
				return null;
			}
			HttpHeaderParser result = null;
			if (this.parserStore.TryGetValue(name, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007AB4 File Offset: 0x00005CB4
		private void CheckHeaderName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "name");
			}
			if (HttpRuleParser.GetTokenLength(name, 0) != name.Length)
			{
				throw new FormatException(SR.net_http_headers_invalid_header_name);
			}
			if (this.invalidHeaders != null && this.invalidHeaders.Contains(name))
			{
				throw new InvalidOperationException(SR.net_http_headers_not_allowed_header_name);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007B14 File Offset: 0x00005D14
		private bool TryCheckHeaderName(string name)
		{
			return !string.IsNullOrEmpty(name) && HttpRuleParser.GetTokenLength(name, 0) == name.Length && (this.invalidHeaders == null || !this.invalidHeaders.Contains(name));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00007B4A File Offset: 0x00005D4A
		private static void CheckInvalidNewLine(string value)
		{
			if (value == null)
			{
				return;
			}
			if (HttpRuleParser.ContainsInvalidNewLine(value))
			{
				throw new FormatException(SR.net_http_headers_no_newlines);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007B64 File Offset: 0x00005D64
		private static bool ContainsInvalidNewLine(string value, string name)
		{
			if (HttpRuleParser.ContainsInvalidNewLine(value))
			{
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_headers_no_newlines, new object[]
					{
						name,
						value
					}));
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007BAC File Offset: 0x00005DAC
		private static string[] GetValuesAsStrings(HttpHeaders.HeaderStoreItemInfo info)
		{
			return HttpHeaders.GetValuesAsStrings(info, null);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007BB8 File Offset: 0x00005DB8
		private static string[] GetValuesAsStrings(HttpHeaders.HeaderStoreItemInfo info, object exclude)
		{
			int valueCount = HttpHeaders.GetValueCount(info);
			string[] array = new string[valueCount];
			if (valueCount > 0)
			{
				int num = 0;
				HttpHeaders.ReadStoreValues<string>(array, info.RawValue, null, null, ref num);
				HttpHeaders.ReadStoreValues<object>(array, info.ParsedValue, info.Parser, exclude, ref num);
				HttpHeaders.ReadStoreValues<string>(array, info.InvalidValue, null, null, ref num);
				if (num < valueCount)
				{
					string[] array2 = new string[num];
					Array.Copy(array, array2, num);
					array = array2;
				}
			}
			return array;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007C24 File Offset: 0x00005E24
		private static int GetValueCount(HttpHeaders.HeaderStoreItemInfo info)
		{
			int result = 0;
			HttpHeaders.UpdateValueCount<string>(info.RawValue, ref result);
			HttpHeaders.UpdateValueCount<string>(info.InvalidValue, ref result);
			HttpHeaders.UpdateValueCount<object>(info.ParsedValue, ref result);
			return result;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007C5C File Offset: 0x00005E5C
		private static void UpdateValueCount<T>(object valueStore, ref int valueCount)
		{
			if (valueStore == null)
			{
				return;
			}
			List<T> list = valueStore as List<T>;
			if (list != null)
			{
				valueCount += list.Count;
				return;
			}
			valueCount++;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007C8C File Offset: 0x00005E8C
		private static void ReadStoreValues<T>(string[] values, object storeValue, HttpHeaderParser parser, T exclude, ref int currentIndex)
		{
			if (storeValue != null)
			{
				List<T> list = storeValue as List<T>;
				if (list == null)
				{
					if (HttpHeaders.ShouldAdd<T>(storeValue, parser, exclude))
					{
						values[currentIndex] = ((parser == null) ? storeValue.ToString() : parser.ToString(storeValue));
						currentIndex++;
						return;
					}
				}
				else
				{
					foreach (T t in list)
					{
						object obj = t;
						if (HttpHeaders.ShouldAdd<T>(obj, parser, exclude))
						{
							values[currentIndex] = ((parser == null) ? obj.ToString() : parser.ToString(obj));
							currentIndex++;
						}
					}
				}
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00007D3C File Offset: 0x00005F3C
		private static bool ShouldAdd<T>(object storeValue, HttpHeaderParser parser, T exclude)
		{
			bool result = true;
			if (parser != null && exclude != null)
			{
				if (parser.Comparer != null)
				{
					result = !parser.Comparer.Equals(exclude, storeValue);
				}
				else
				{
					result = !exclude.Equals(storeValue);
				}
			}
			return result;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007D89 File Offset: 0x00005F89
		private bool AreEqual(object value, object storeValue, IEqualityComparer comparer)
		{
			if (comparer != null)
			{
				return comparer.Equals(value, storeValue);
			}
			return value.Equals(storeValue);
		}

		// Token: 0x0400006F RID: 111
		private Dictionary<string, HttpHeaders.HeaderStoreItemInfo> headerStore;

		// Token: 0x04000070 RID: 112
		private Dictionary<string, HttpHeaderParser> parserStore;

		// Token: 0x04000071 RID: 113
		private HashSet<string> invalidHeaders;

		// Token: 0x0200001B RID: 27
		private enum StoreLocation
		{
			// Token: 0x04000073 RID: 115
			Raw,
			// Token: 0x04000074 RID: 116
			Invalid,
			// Token: 0x04000075 RID: 117
			Parsed
		}

		// Token: 0x0200001C RID: 28
		private class HeaderStoreItemInfo
		{
			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000182 RID: 386 RVA: 0x00007D9E File Offset: 0x00005F9E
			// (set) Token: 0x06000183 RID: 387 RVA: 0x00007DA6 File Offset: 0x00005FA6
			internal object RawValue
			{
				get
				{
					return this.rawValue;
				}
				set
				{
					this.rawValue = value;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000184 RID: 388 RVA: 0x00007DAF File Offset: 0x00005FAF
			// (set) Token: 0x06000185 RID: 389 RVA: 0x00007DB7 File Offset: 0x00005FB7
			internal object InvalidValue
			{
				get
				{
					return this.invalidValue;
				}
				set
				{
					this.invalidValue = value;
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000186 RID: 390 RVA: 0x00007DC0 File Offset: 0x00005FC0
			// (set) Token: 0x06000187 RID: 391 RVA: 0x00007DC8 File Offset: 0x00005FC8
			internal object ParsedValue
			{
				get
				{
					return this.parsedValue;
				}
				set
				{
					this.parsedValue = value;
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000188 RID: 392 RVA: 0x00007DD1 File Offset: 0x00005FD1
			internal HttpHeaderParser Parser
			{
				get
				{
					return this.parser;
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00007DD9 File Offset: 0x00005FD9
			internal bool CanAddValue
			{
				get
				{
					return this.parser.SupportsMultipleValues || (this.invalidValue == null && this.parsedValue == null);
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600018A RID: 394 RVA: 0x00007DFD File Offset: 0x00005FFD
			internal bool IsEmpty
			{
				get
				{
					return this.rawValue == null && this.invalidValue == null && this.parsedValue == null;
				}
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00007E1A File Offset: 0x0000601A
			internal HeaderStoreItemInfo(HttpHeaderParser parser)
			{
				this.parser = parser;
			}

			// Token: 0x04000076 RID: 118
			private object rawValue;

			// Token: 0x04000077 RID: 119
			private object invalidValue;

			// Token: 0x04000078 RID: 120
			private object parsedValue;

			// Token: 0x04000079 RID: 121
			private HttpHeaderParser parser;
		}
	}
}
