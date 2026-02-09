using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200001F RID: 31
	public sealed class HttpHeaderValueCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable where T : class
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000085E5 File Offset: 0x000067E5
		public int Count
		{
			get
			{
				return this.GetCount();
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000085ED File Offset: 0x000067ED
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000085F0 File Offset: 0x000067F0
		internal bool IsSpecialValueSet
		{
			get
			{
				return this.specialValue != null && this.store.ContainsParsedValue(this.headerName, this.specialValue);
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00008620 File Offset: 0x00006820
		internal HttpHeaderValueCollection(string headerName, HttpHeaders store) : this(headerName, store, default(T), null)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00008640 File Offset: 0x00006840
		internal HttpHeaderValueCollection(string headerName, HttpHeaders store, Action<HttpHeaderValueCollection<T>, T> validator) : this(headerName, store, default(T), validator)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000865F File Offset: 0x0000685F
		internal HttpHeaderValueCollection(string headerName, HttpHeaders store, T specialValue) : this(headerName, store, specialValue, null)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000866B File Offset: 0x0000686B
		internal HttpHeaderValueCollection(string headerName, HttpHeaders store, T specialValue, Action<HttpHeaderValueCollection<T>, T> validator)
		{
			this.store = store;
			this.headerName = headerName;
			this.specialValue = specialValue;
			this.validator = validator;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00008690 File Offset: 0x00006890
		public void Add(T item)
		{
			this.CheckValue(item);
			this.store.AddParsedValue(this.headerName, item);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000086B0 File Offset: 0x000068B0
		public void ParseAdd(string input)
		{
			this.store.Add(this.headerName, input);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000086C4 File Offset: 0x000068C4
		public bool TryParseAdd(string input)
		{
			return this.store.TryParseAndAddValue(this.headerName, input);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000086D8 File Offset: 0x000068D8
		public void Clear()
		{
			this.store.Remove(this.headerName);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000086EC File Offset: 0x000068EC
		public bool Contains(T item)
		{
			this.CheckValue(item);
			return this.store.ContainsParsedValue(this.headerName, item);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000870C File Offset: 0x0000690C
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			object parsedValues = this.store.GetParsedValues(this.headerName);
			if (parsedValues == null)
			{
				return;
			}
			List<object> list = parsedValues as List<object>;
			if (list != null)
			{
				list.CopyTo((object[])array, arrayIndex);
				return;
			}
			if (arrayIndex == array.Length)
			{
				throw new ArgumentException(SR.net_http_copyto_array_too_small);
			}
			array[arrayIndex] = (parsedValues as T);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000878D File Offset: 0x0000698D
		public bool Remove(T item)
		{
			this.CheckValue(item);
			return this.store.RemoveParsedValue(this.headerName, item);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000896C File Offset: 0x00006B6C
		public IEnumerator<T> GetEnumerator()
		{
			object storeValue = this.store.GetParsedValues(this.headerName);
			if (storeValue != null)
			{
				List<object> storeValues = storeValue as List<object>;
				if (storeValues == null)
				{
					yield return storeValue as T;
				}
				else
				{
					foreach (object item in storeValues)
					{
						yield return item as T;
					}
				}
			}
			yield break;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00008988 File Offset: 0x00006B88
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00008990 File Offset: 0x00006B90
		public override string ToString()
		{
			return this.store.GetHeaderString(this.headerName);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000089A3 File Offset: 0x00006BA3
		internal string GetHeaderStringWithoutSpecial()
		{
			if (!this.IsSpecialValueSet)
			{
				return this.ToString();
			}
			return this.store.GetHeaderString(this.headerName, this.specialValue);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000089D0 File Offset: 0x00006BD0
		internal void SetSpecialValue()
		{
			if (!this.store.ContainsParsedValue(this.headerName, this.specialValue))
			{
				this.store.AddParsedValue(this.headerName, this.specialValue);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00008A0C File Offset: 0x00006C0C
		internal void RemoveSpecialValue()
		{
			this.store.RemoveParsedValue(this.headerName, this.specialValue);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00008A2B File Offset: 0x00006C2B
		private void CheckValue(T item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (this.validator != null)
			{
				this.validator(this, item);
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00008A58 File Offset: 0x00006C58
		private int GetCount()
		{
			object parsedValues = this.store.GetParsedValues(this.headerName);
			if (parsedValues == null)
			{
				return 0;
			}
			List<object> list = parsedValues as List<object>;
			if (list == null)
			{
				return 1;
			}
			return list.Count;
		}

		// Token: 0x0400008B RID: 139
		private string headerName;

		// Token: 0x0400008C RID: 140
		private HttpHeaders store;

		// Token: 0x0400008D RID: 141
		private T specialValue;

		// Token: 0x0400008E RID: 142
		private Action<HttpHeaderValueCollection<T>, T> validator;
	}
}
