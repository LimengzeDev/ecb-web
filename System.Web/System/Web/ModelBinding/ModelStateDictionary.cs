using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065D RID: 1629
	[Serializable]
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		// Token: 0x0600500A RID: 20490 RVA: 0x00114CE3 File Offset: 0x00112EE3
		public ModelStateDictionary()
		{
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x00114CFC File Offset: 0x00112EFC
		public ModelStateDictionary(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this._innerDictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x0600500C RID: 20492 RVA: 0x00114D7C File Offset: 0x00112F7C
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x0600500D RID: 20493 RVA: 0x00114D89 File Offset: 0x00112F89
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).IsReadOnly;
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x0600500E RID: 20494 RVA: 0x00114D96 File Offset: 0x00112F96
		public bool IsValid
		{
			get
			{
				return this.Values.All((ModelState modelState) => modelState.Errors.Count == 0);
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x0600500F RID: 20495 RVA: 0x00114DC2 File Offset: 0x00112FC2
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x1700171D RID: 5917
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

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06005012 RID: 20498 RVA: 0x00114DFC File Offset: 0x00112FFC
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x00114E09 File Offset: 0x00113009
		public void Add(KeyValuePair<string, ModelState> item)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Add(item);
		}

		// Token: 0x06005014 RID: 20500 RVA: 0x00114E17 File Offset: 0x00113017
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		// Token: 0x06005015 RID: 20501 RVA: 0x00114E26 File Offset: 0x00113026
		public void AddModelError(string key, Exception exception)
		{
			this.GetModelStateForKey(key).Errors.Add(exception);
		}

		// Token: 0x06005016 RID: 20502 RVA: 0x00114E3A File Offset: 0x0011303A
		public void AddModelError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		// Token: 0x06005017 RID: 20503 RVA: 0x00114E4E File Offset: 0x0011304E
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x06005018 RID: 20504 RVA: 0x00114E5B File Offset: 0x0011305B
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Contains(item);
		}

		// Token: 0x06005019 RID: 20505 RVA: 0x00114E69 File Offset: 0x00113069
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x0600501A RID: 20506 RVA: 0x00114E77 File Offset: 0x00113077
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x0600501B RID: 20507 RVA: 0x00114E86 File Offset: 0x00113086
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x0600501C RID: 20508 RVA: 0x00114E98 File Offset: 0x00113098
		private ModelState GetModelStateForKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ModelState modelState;
			if (!this.TryGetValue(key, out modelState))
			{
				modelState = new ModelState();
				this[key] = modelState;
			}
			return modelState;
		}

		// Token: 0x0600501D RID: 20509 RVA: 0x00114ECD File Offset: 0x001130CD
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return DictionaryHelpers.FindKeysWithPrefix<ModelState>(this, key).All((KeyValuePair<string, ModelState> entry) => entry.Value.Errors.Count == 0);
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x00114F08 File Offset: 0x00113108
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

		// Token: 0x0600501F RID: 20511 RVA: 0x00114F64 File Offset: 0x00113164
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Remove(item);
		}

		// Token: 0x06005020 RID: 20512 RVA: 0x00114F72 File Offset: 0x00113172
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x06005021 RID: 20513 RVA: 0x00114F80 File Offset: 0x00113180
		public void SetModelValue(string key, ValueProviderResult value)
		{
			this.GetModelStateForKey(key).Value = value;
		}

		// Token: 0x06005022 RID: 20514 RVA: 0x00114F8F File Offset: 0x0011318F
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x06005023 RID: 20515 RVA: 0x00114F9E File Offset: 0x0011319E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002AAF RID: 10927
		private readonly Dictionary<string, ModelState> _innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}
}
