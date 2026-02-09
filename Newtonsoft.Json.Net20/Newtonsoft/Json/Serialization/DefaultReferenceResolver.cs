using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200001C RID: 28
	internal class DefaultReferenceResolver : IReferenceResolver
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000071C0 File Offset: 0x000053C0
		private BidirectionalDictionary<string, object> Mappings
		{
			get
			{
				if (this._mappings == null)
				{
					this._mappings = new BidirectionalDictionary<string, object>();
				}
				return this._mappings;
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000071E0 File Offset: 0x000053E0
		public object ResolveReference(string reference)
		{
			object result;
			this.Mappings.TryGetByFirst(reference, out result);
			return result;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00007204 File Offset: 0x00005404
		public string GetReference(object value)
		{
			string text;
			if (!this.Mappings.TryGetBySecond(value, out text))
			{
				this._referenceCount++;
				text = this._referenceCount.ToString(CultureInfo.InvariantCulture);
				this.Mappings.Add(text, value);
			}
			return text;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007258 File Offset: 0x00005458
		public void AddReference(string reference, object value)
		{
			this.Mappings.Add(reference, value);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007268 File Offset: 0x00005468
		public bool IsReferenced(object value)
		{
			string text;
			return this.Mappings.TryGetBySecond(value, out text);
		}

		// Token: 0x0400004D RID: 77
		private int _referenceCount;

		// Token: 0x0400004E RID: 78
		private BidirectionalDictionary<string, object> _mappings;
	}
}
