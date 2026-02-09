using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000655 RID: 1621
	public class ModelBinderDictionary : IDictionary<Type, IModelBinder>, ICollection<KeyValuePair<Type, IModelBinder>>, IEnumerable<KeyValuePair<Type, IModelBinder>>, IEnumerable
	{
		// Token: 0x06004FA8 RID: 20392 RVA: 0x00114670 File Offset: 0x00112870
		public ModelBinderDictionary() : this(ModelBinderProviders.Providers)
		{
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x0011467D File Offset: 0x0011287D
		internal ModelBinderDictionary(ModelBinderProviderCollection modelBinderProviders)
		{
			this._modelBinderProviders = modelBinderProviders;
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06004FAA RID: 20394 RVA: 0x00114697 File Offset: 0x00112897
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06004FAB RID: 20395 RVA: 0x001146A4 File Offset: 0x001128A4
		// (set) Token: 0x06004FAC RID: 20396 RVA: 0x001146BF File Offset: 0x001128BF
		public IModelBinder DefaultBinder
		{
			get
			{
				if (this._defaultBinder == null)
				{
					this._defaultBinder = new DefaultModelBinder();
				}
				return this._defaultBinder;
			}
			set
			{
				this._defaultBinder = value;
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06004FAD RID: 20397 RVA: 0x001146C8 File Offset: 0x001128C8
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).IsReadOnly;
			}
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06004FAE RID: 20398 RVA: 0x001146D5 File Offset: 0x001128D5
		public ICollection<Type> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x170016F5 RID: 5877
		public IModelBinder this[Type key]
		{
			get
			{
				IModelBinder result;
				this._innerDictionary.TryGetValue(key, out result);
				return result;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06004FB1 RID: 20401 RVA: 0x00114710 File Offset: 0x00112910
		public ICollection<IModelBinder> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x0011471D File Offset: 0x0011291D
		public void Add(KeyValuePair<Type, IModelBinder> item)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Add(item);
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x0011472B File Offset: 0x0011292B
		public void Add(Type key, IModelBinder value)
		{
			this._innerDictionary.Add(key, value);
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x0011473A File Offset: 0x0011293A
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x00114747 File Offset: 0x00112947
		public bool Contains(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Contains(item);
		}

		// Token: 0x06004FB6 RID: 20406 RVA: 0x00114755 File Offset: 0x00112955
		public bool ContainsKey(Type key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x06004FB7 RID: 20407 RVA: 0x00114763 File Offset: 0x00112963
		public void CopyTo(KeyValuePair<Type, IModelBinder>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x06004FB8 RID: 20408 RVA: 0x00114772 File Offset: 0x00112972
		public IEnumerator<KeyValuePair<Type, IModelBinder>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06004FB9 RID: 20409 RVA: 0x00114784 File Offset: 0x00112984
		public bool Remove(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Remove(item);
		}

		// Token: 0x06004FBA RID: 20410 RVA: 0x00114792 File Offset: 0x00112992
		public bool Remove(Type key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x06004FBB RID: 20411 RVA: 0x001147A0 File Offset: 0x001129A0
		public bool TryGetValue(Type key, out IModelBinder value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x06004FBC RID: 20412 RVA: 0x001147AF File Offset: 0x001129AF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002A8A RID: 10890
		private IModelBinder _defaultBinder;

		// Token: 0x04002A8B RID: 10891
		private readonly Dictionary<Type, IModelBinder> _innerDictionary = new Dictionary<Type, IModelBinder>();

		// Token: 0x04002A8C RID: 10892
		private ModelBinderProviderCollection _modelBinderProviders;
	}
}
