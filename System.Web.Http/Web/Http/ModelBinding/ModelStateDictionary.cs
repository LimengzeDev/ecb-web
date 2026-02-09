using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x000107B7 File Offset: 0x0000E9B7
		public ModelStateDictionary()
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000107D0 File Offset: 0x0000E9D0
		public ModelStateDictionary(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw Error.ArgumentNull("dictionary");
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this._innerDictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00010850 File Offset: 0x0000EA50
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001085D File Offset: 0x0000EA5D
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).IsReadOnly;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0001087A File Offset: 0x0000EA7A
		public bool IsValid
		{
			get
			{
				return this.Values.All((ModelState modelState) => modelState.Errors.Count == 0);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x000108A4 File Offset: 0x0000EAA4
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000108B1 File Offset: 0x0000EAB1
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x170000D3 RID: 211
		public ModelState this[string key]
		{
			get
			{
				ModelState result;
				this._innerDictionary.TryGetValue(key, out result);
				return result;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000108EC File Offset: 0x0000EAEC
		public void Add(KeyValuePair<string, ModelState> item)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Add(item);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000108FA File Offset: 0x0000EAFA
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00010909 File Offset: 0x0000EB09
		public void AddModelError(string key, Exception exception)
		{
			this.GetModelStateForKey(key).Errors.Add(exception);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001091D File Offset: 0x0000EB1D
		public void AddModelError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00010931 File Offset: 0x0000EB31
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001093E File Offset: 0x0000EB3E
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Contains(item);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001094C File Offset: 0x0000EB4C
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001095A File Offset: 0x0000EB5A
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00010969 File Offset: 0x0000EB69
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001097C File Offset: 0x0000EB7C
		private ModelState GetModelStateForKey(string key)
		{
			if (key == null)
			{
				throw Error.ArgumentNull("key");
			}
			ModelState modelState;
			if (!this.TryGetValue(key, out modelState))
			{
				modelState = new ModelState();
				this[key] = modelState;
			}
			return modelState;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000109C7 File Offset: 0x0000EBC7
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw Error.ArgumentNull("key");
			}
			return this.FindKeysWithPrefix(key).All((KeyValuePair<string, ModelState> entry) => entry.Value.Errors.Count == 0);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00010A00 File Offset: 0x0000EC00
		public void Merge(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00010A5C File Offset: 0x0000EC5C
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Remove(item);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00010A6A File Offset: 0x0000EC6A
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00010A78 File Offset: 0x0000EC78
		public void SetModelValue(string key, ValueProviderResult value)
		{
			this.GetModelStateForKey(key).Value = value;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00010A87 File Offset: 0x0000EC87
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00010A96 File Offset: 0x0000EC96
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x0400015D RID: 349
		private readonly Dictionary<string, ModelState> _innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}
}
