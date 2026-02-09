using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000075 RID: 117
	public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, ITypedList, IBindingList, IList, ICollection, IEnumerable, INotifyCollectionChanged
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000555 RID: 1365 RVA: 0x000133B5 File Offset: 0x000115B5
		// (remove) Token: 0x06000556 RID: 1366 RVA: 0x000133CE File Offset: 0x000115CE
		public event ListChangedEventHandler ListChanged
		{
			add
			{
				this._listChanged = (ListChangedEventHandler)Delegate.Combine(this._listChanged, value);
			}
			remove
			{
				this._listChanged = (ListChangedEventHandler)Delegate.Remove(this._listChanged, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000557 RID: 1367 RVA: 0x000133E7 File Offset: 0x000115E7
		// (remove) Token: 0x06000558 RID: 1368 RVA: 0x00013400 File Offset: 0x00011600
		public event AddingNewEventHandler AddingNew
		{
			add
			{
				this._addingNew = (AddingNewEventHandler)Delegate.Combine(this._addingNew, value);
			}
			remove
			{
				this._addingNew = (AddingNewEventHandler)Delegate.Remove(this._addingNew, value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000559 RID: 1369 RVA: 0x00013419 File Offset: 0x00011619
		// (remove) Token: 0x0600055A RID: 1370 RVA: 0x00013432 File Offset: 0x00011632
		public event NotifyCollectionChangedEventHandler CollectionChanged
		{
			add
			{
				this._collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Combine(this._collectionChanged, value);
			}
			remove
			{
				this._collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Remove(this._collectionChanged, value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600055B RID: 1371
		protected abstract IList<JToken> ChildrenTokens { get; }

		// Token: 0x0600055C RID: 1372 RVA: 0x0001344B File Offset: 0x0001164B
		internal JContainer()
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00013454 File Offset: 0x00011654
		internal JContainer(JContainer other) : this()
		{
			ValidationUtils.ArgumentNotNull(other, "c");
			foreach (JToken content in ((IEnumerable<JToken>)other))
			{
				this.Add(content);
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000134B0 File Offset: 0x000116B0
		internal void CheckReentrancy()
		{
			if (this._busy)
			{
				throw new InvalidOperationException("Cannot change {0} during a collection change event.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000134D5 File Offset: 0x000116D5
		internal virtual IList<JToken> CreateChildrenCollection()
		{
			return new List<JToken>();
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000134DC File Offset: 0x000116DC
		protected virtual void OnAddingNew(AddingNewEventArgs e)
		{
			AddingNewEventHandler addingNew = this._addingNew;
			if (addingNew != null)
			{
				addingNew(this, e);
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000134FC File Offset: 0x000116FC
		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
			ListChangedEventHandler listChanged = this._listChanged;
			if (listChanged != null)
			{
				this._busy = true;
				try
				{
					listChanged(this, e);
				}
				finally
				{
					this._busy = false;
				}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001353C File Offset: 0x0001173C
		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			NotifyCollectionChangedEventHandler collectionChanged = this._collectionChanged;
			if (collectionChanged != null)
			{
				this._busy = true;
				try
				{
					collectionChanged(this, e);
				}
				finally
				{
					this._busy = false;
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001357C File Offset: 0x0001177C
		public override bool HasValues
		{
			get
			{
				return this.ChildrenTokens.Count > 0;
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001358C File Offset: 0x0001178C
		internal bool ContentsEqual(JContainer container)
		{
			if (container == this)
			{
				return true;
			}
			IList<JToken> childrenTokens = this.ChildrenTokens;
			IList<JToken> childrenTokens2 = container.ChildrenTokens;
			if (childrenTokens.Count != childrenTokens2.Count)
			{
				return false;
			}
			for (int i = 0; i < childrenTokens.Count; i++)
			{
				if (!childrenTokens[i].DeepEquals(childrenTokens2[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x000135E6 File Offset: 0x000117E6
		public override JToken First
		{
			get
			{
				return this.ChildrenTokens.FirstOrDefault<JToken>();
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x000135F3 File Offset: 0x000117F3
		public override JToken Last
		{
			get
			{
				return this.ChildrenTokens.LastOrDefault<JToken>();
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00013600 File Offset: 0x00011800
		public override JEnumerable<JToken> Children()
		{
			return new JEnumerable<JToken>(this.ChildrenTokens);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001360D File Offset: 0x0001180D
		public override IEnumerable<T> Values<T>()
		{
			return this.ChildrenTokens.Convert<JToken, T>();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00013898 File Offset: 0x00011A98
		public IEnumerable<JToken> Descendants()
		{
			foreach (JToken o in this.ChildrenTokens)
			{
				yield return o;
				JContainer c = o as JContainer;
				if (c != null)
				{
					foreach (JToken d in c.Descendants())
					{
						yield return d;
					}
				}
			}
			yield break;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000138B5 File Offset: 0x00011AB5
		internal bool IsMultiContent(object content)
		{
			return content is IEnumerable && !(content is string) && !(content is JToken) && !(content is byte[]);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000138DD File Offset: 0x00011ADD
		internal JToken EnsureParentToken(JToken item, bool skipParentCheck)
		{
			if (item == null)
			{
				return new JValue(null);
			}
			if (skipParentCheck)
			{
				return item;
			}
			if (item.Parent != null || item == this || (item.HasValues && base.Root == item))
			{
				item = item.CloneToken();
			}
			return item;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00013914 File Offset: 0x00011B14
		internal int IndexOfItem(JToken item)
		{
			return this.ChildrenTokens.IndexOf(item, JContainer.JTokenReferenceEqualityComparer.Instance);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00013928 File Offset: 0x00011B28
		internal virtual void InsertItem(int index, JToken item, bool skipParentCheck)
		{
			if (index > this.ChildrenTokens.Count)
			{
				throw new ArgumentOutOfRangeException("index", "Index must be within the bounds of the List.");
			}
			this.CheckReentrancy();
			item = this.EnsureParentToken(item, skipParentCheck);
			JToken jtoken = (index == 0) ? null : this.ChildrenTokens[index - 1];
			JToken jtoken2 = (index == this.ChildrenTokens.Count) ? null : this.ChildrenTokens[index];
			this.ValidateToken(item, null);
			item.Parent = this;
			item.Previous = jtoken;
			if (jtoken != null)
			{
				jtoken.Next = item;
			}
			item.Next = jtoken2;
			if (jtoken2 != null)
			{
				jtoken2.Previous = item;
			}
			this.ChildrenTokens.Insert(index, item);
			if (this._listChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemAdded, index));
			}
			if (this._collectionChanged != null)
			{
				this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013A00 File Offset: 0x00011C00
		internal virtual void RemoveItemAt(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "Index is less than 0.");
			}
			if (index >= this.ChildrenTokens.Count)
			{
				throw new ArgumentOutOfRangeException("index", "Index is equal to or greater than Count.");
			}
			this.CheckReentrancy();
			JToken jtoken = this.ChildrenTokens[index];
			JToken jtoken2 = (index == 0) ? null : this.ChildrenTokens[index - 1];
			JToken jtoken3 = (index == this.ChildrenTokens.Count - 1) ? null : this.ChildrenTokens[index + 1];
			if (jtoken2 != null)
			{
				jtoken2.Next = jtoken3;
			}
			if (jtoken3 != null)
			{
				jtoken3.Previous = jtoken2;
			}
			jtoken.Parent = null;
			jtoken.Previous = null;
			jtoken.Next = null;
			this.ChildrenTokens.RemoveAt(index);
			if (this._listChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemDeleted, index));
			}
			if (this._collectionChanged != null)
			{
				this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, jtoken, index));
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00013AEC File Offset: 0x00011CEC
		internal virtual bool RemoveItem(JToken item)
		{
			int num = this.IndexOfItem(item);
			if (num >= 0)
			{
				this.RemoveItemAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013B0F File Offset: 0x00011D0F
		internal virtual JToken GetItem(int index)
		{
			return this.ChildrenTokens[index];
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00013B20 File Offset: 0x00011D20
		internal virtual void SetItem(int index, JToken item)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "Index is less than 0.");
			}
			if (index >= this.ChildrenTokens.Count)
			{
				throw new ArgumentOutOfRangeException("index", "Index is equal to or greater than Count.");
			}
			JToken jtoken = this.ChildrenTokens[index];
			if (JContainer.IsTokenUnchanged(jtoken, item))
			{
				return;
			}
			this.CheckReentrancy();
			item = this.EnsureParentToken(item, false);
			this.ValidateToken(item, jtoken);
			JToken jtoken2 = (index == 0) ? null : this.ChildrenTokens[index - 1];
			JToken jtoken3 = (index == this.ChildrenTokens.Count - 1) ? null : this.ChildrenTokens[index + 1];
			item.Parent = this;
			item.Previous = jtoken2;
			if (jtoken2 != null)
			{
				jtoken2.Next = item;
			}
			item.Next = jtoken3;
			if (jtoken3 != null)
			{
				jtoken3.Previous = item;
			}
			this.ChildrenTokens[index] = item;
			jtoken.Parent = null;
			jtoken.Previous = null;
			jtoken.Next = null;
			if (this._listChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, index));
			}
			if (this._collectionChanged != null)
			{
				this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, item, jtoken, index));
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00013C3C File Offset: 0x00011E3C
		internal virtual void ClearItems()
		{
			this.CheckReentrancy();
			foreach (JToken jtoken in this.ChildrenTokens)
			{
				jtoken.Parent = null;
				jtoken.Previous = null;
				jtoken.Next = null;
			}
			this.ChildrenTokens.Clear();
			if (this._listChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
			}
			if (this._collectionChanged != null)
			{
				this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00013CD4 File Offset: 0x00011ED4
		internal virtual void ReplaceItem(JToken existing, JToken replacement)
		{
			if (existing == null || existing.Parent != this)
			{
				return;
			}
			int index = this.IndexOfItem(existing);
			this.SetItem(index, replacement);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00013CFE File Offset: 0x00011EFE
		internal virtual bool ContainsItem(JToken item)
		{
			return this.IndexOfItem(item) != -1;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00013D10 File Offset: 0x00011F10
		internal virtual void CopyItemsTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", "arrayIndex is less than 0.");
			}
			if (arrayIndex >= array.Length && arrayIndex != 0)
			{
				throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
			}
			if (this.Count > array.Length - arrayIndex)
			{
				throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
			}
			int num = 0;
			foreach (JToken value in this.ChildrenTokens)
			{
				array.SetValue(value, arrayIndex + num);
				num++;
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00013DBC File Offset: 0x00011FBC
		internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue)
		{
			JValue jvalue = currentValue as JValue;
			return jvalue != null && ((jvalue.Type == JTokenType.Null && newValue == null) || jvalue.Equals(newValue));
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00013DEB File Offset: 0x00011FEB
		internal virtual void ValidateToken(JToken o, JToken existing)
		{
			ValidationUtils.ArgumentNotNull(o, "o");
			if (o.Type == JTokenType.Property)
			{
				throw new ArgumentException("Can not add {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, o.GetType(), base.GetType()));
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00013E22 File Offset: 0x00012022
		public virtual void Add(object content)
		{
			this.AddInternal(this.ChildrenTokens.Count, content, false);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00013E37 File Offset: 0x00012037
		internal void AddAndSkipParentCheck(JToken token)
		{
			this.AddInternal(this.ChildrenTokens.Count, token, true);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00013E4C File Offset: 0x0001204C
		public void AddFirst(object content)
		{
			this.AddInternal(0, content, false);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00013E58 File Offset: 0x00012058
		internal void AddInternal(int index, object content, bool skipParentCheck)
		{
			if (this.IsMultiContent(content))
			{
				IEnumerable enumerable = (IEnumerable)content;
				int num = index;
				using (IEnumerator enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object content2 = enumerator.Current;
						this.AddInternal(num, content2, skipParentCheck);
						num++;
					}
					return;
				}
			}
			JToken item = this.CreateFromContent(content);
			this.InsertItem(index, item, skipParentCheck);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00013ED8 File Offset: 0x000120D8
		internal JToken CreateFromContent(object content)
		{
			if (content is JToken)
			{
				return (JToken)content;
			}
			return new JValue(content);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00013EEF File Offset: 0x000120EF
		public JsonWriter CreateWriter()
		{
			return new JTokenWriter(this);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00013EF7 File Offset: 0x000120F7
		public void ReplaceAll(object content)
		{
			this.ClearItems();
			this.Add(content);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00013F06 File Offset: 0x00012106
		public void RemoveAll()
		{
			this.ClearItems();
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00013F10 File Offset: 0x00012110
		internal void ReadTokenFrom(JsonReader reader)
		{
			int depth = reader.Depth;
			if (!reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading {0} from JsonReader.".FormatWith(CultureInfo.InvariantCulture, base.GetType().Name));
			}
			this.ReadContentFrom(reader);
			int depth2 = reader.Depth;
			if (depth2 > depth)
			{
				throw JsonReaderException.Create(reader, "Unexpected end of content while loading {0}.".FormatWith(CultureInfo.InvariantCulture, base.GetType().Name));
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00013F80 File Offset: 0x00012180
		internal void ReadContentFrom(JsonReader r)
		{
			ValidationUtils.ArgumentNotNull(r, "r");
			IJsonLineInfo lineInfo = r as IJsonLineInfo;
			JContainer jcontainer = this;
			for (;;)
			{
				if (jcontainer is JProperty && ((JProperty)jcontainer).Value != null)
				{
					if (jcontainer == this)
					{
						break;
					}
					jcontainer = jcontainer.Parent;
				}
				switch (r.TokenType)
				{
				case JsonToken.None:
					goto IL_216;
				case JsonToken.StartObject:
				{
					JObject jobject = new JObject();
					jobject.SetLineInfo(lineInfo);
					jcontainer.Add(jobject);
					jcontainer = jobject;
					goto IL_216;
				}
				case JsonToken.StartArray:
				{
					JArray jarray = new JArray();
					jarray.SetLineInfo(lineInfo);
					jcontainer.Add(jarray);
					jcontainer = jarray;
					goto IL_216;
				}
				case JsonToken.StartConstructor:
				{
					JConstructor jconstructor = new JConstructor(r.Value.ToString());
					jconstructor.SetLineInfo(jconstructor);
					jcontainer.Add(jconstructor);
					jcontainer = jconstructor;
					goto IL_216;
				}
				case JsonToken.PropertyName:
				{
					string name = r.Value.ToString();
					JProperty jproperty = new JProperty(name);
					jproperty.SetLineInfo(lineInfo);
					JObject jobject2 = (JObject)jcontainer;
					JProperty jproperty2 = jobject2.Property(name);
					if (jproperty2 == null)
					{
						jcontainer.Add(jproperty);
					}
					else
					{
						jproperty2.Replace(jproperty);
					}
					jcontainer = jproperty;
					goto IL_216;
				}
				case JsonToken.Comment:
				{
					JValue jvalue = JValue.CreateComment(r.Value.ToString());
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_216;
				}
				case JsonToken.Integer:
				case JsonToken.Float:
				case JsonToken.String:
				case JsonToken.Boolean:
				case JsonToken.Date:
				case JsonToken.Bytes:
				{
					JValue jvalue = new JValue(r.Value);
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_216;
				}
				case JsonToken.Null:
				{
					JValue jvalue = new JValue(null, JTokenType.Null);
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_216;
				}
				case JsonToken.Undefined:
				{
					JValue jvalue = new JValue(null, JTokenType.Undefined);
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_216;
				}
				case JsonToken.EndObject:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_216;
				case JsonToken.EndArray:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_216;
				case JsonToken.EndConstructor:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_216;
				}
				goto Block_4;
				IL_216:
				if (!r.Read())
				{
					return;
				}
			}
			return;
			Block_4:
			throw new InvalidOperationException("The JsonReader should not be on a token of type {0}.".FormatWith(CultureInfo.InvariantCulture, r.TokenType));
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000141B0 File Offset: 0x000123B0
		internal int ContentsHashCode()
		{
			int num = 0;
			foreach (JToken jtoken in this.ChildrenTokens)
			{
				num ^= jtoken.GetDeepHashCode();
			}
			return num;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00014204 File Offset: 0x00012404
		string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
		{
			return string.Empty;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001420C File Offset: 0x0001240C
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			ICustomTypeDescriptor customTypeDescriptor = this.First as ICustomTypeDescriptor;
			if (customTypeDescriptor != null)
			{
				return customTypeDescriptor.GetProperties();
			}
			return null;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00014230 File Offset: 0x00012430
		int IList<JToken>.IndexOf(JToken item)
		{
			return this.IndexOfItem(item);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00014239 File Offset: 0x00012439
		void IList<JToken>.Insert(int index, JToken item)
		{
			this.InsertItem(index, item, false);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00014244 File Offset: 0x00012444
		void IList<JToken>.RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x17000112 RID: 274
		JToken IList<JToken>.this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, value);
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00014260 File Offset: 0x00012460
		void ICollection<JToken>.Add(JToken item)
		{
			this.Add(item);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00014269 File Offset: 0x00012469
		void ICollection<JToken>.Clear()
		{
			this.ClearItems();
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00014271 File Offset: 0x00012471
		bool ICollection<JToken>.Contains(JToken item)
		{
			return this.ContainsItem(item);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001427A File Offset: 0x0001247A
		void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
		{
			this.CopyItemsTo(array, arrayIndex);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00014284 File Offset: 0x00012484
		bool ICollection<JToken>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00014287 File Offset: 0x00012487
		bool ICollection<JToken>.Remove(JToken item)
		{
			return this.RemoveItem(item);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00014290 File Offset: 0x00012490
		private JToken EnsureValue(object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is JToken)
			{
				return (JToken)value;
			}
			throw new ArgumentException("Argument is not a JToken.");
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000142B0 File Offset: 0x000124B0
		int IList.Add(object value)
		{
			this.Add(this.EnsureValue(value));
			return this.Count - 1;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000142C7 File Offset: 0x000124C7
		void IList.Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x000142CF File Offset: 0x000124CF
		bool IList.Contains(object value)
		{
			return this.ContainsItem(this.EnsureValue(value));
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x000142DE File Offset: 0x000124DE
		int IList.IndexOf(object value)
		{
			return this.IndexOfItem(this.EnsureValue(value));
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000142ED File Offset: 0x000124ED
		void IList.Insert(int index, object value)
		{
			this.InsertItem(index, this.EnsureValue(value), false);
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000142FE File Offset: 0x000124FE
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00014301 File Offset: 0x00012501
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00014304 File Offset: 0x00012504
		void IList.Remove(object value)
		{
			this.RemoveItem(this.EnsureValue(value));
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00014314 File Offset: 0x00012514
		void IList.RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x17000116 RID: 278
		object IList.this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, this.EnsureValue(value));
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00014336 File Offset: 0x00012536
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyItemsTo(array, index);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00014340 File Offset: 0x00012540
		public int Count
		{
			get
			{
				return this.ChildrenTokens.Count;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001434D File Offset: 0x0001254D
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00014350 File Offset: 0x00012550
		object ICollection.SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00014372 File Offset: 0x00012572
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00014374 File Offset: 0x00012574
		object IBindingList.AddNew()
		{
			AddingNewEventArgs addingNewEventArgs = new AddingNewEventArgs();
			this.OnAddingNew(addingNewEventArgs);
			if (addingNewEventArgs.NewObject == null)
			{
				throw new JsonException("Could not determine new value to add to '{0}'.".FormatWith(CultureInfo.InvariantCulture, base.GetType()));
			}
			if (!(addingNewEventArgs.NewObject is JToken))
			{
				throw new JsonException("New item to be added to collection must be compatible with {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JToken)));
			}
			JToken jtoken = (JToken)addingNewEventArgs.NewObject;
			this.Add(jtoken);
			return jtoken;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x000143F1 File Offset: 0x000125F1
		bool IBindingList.AllowEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x000143F4 File Offset: 0x000125F4
		bool IBindingList.AllowNew
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x000143F7 File Offset: 0x000125F7
		bool IBindingList.AllowRemove
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x000143FA File Offset: 0x000125FA
		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00014401 File Offset: 0x00012601
		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00014408 File Offset: 0x00012608
		bool IBindingList.IsSorted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001440B File Offset: 0x0001260B
		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001440D File Offset: 0x0001260D
		void IBindingList.RemoveSort()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00014414 File Offset: 0x00012614
		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				return ListSortDirection.Ascending;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00014417 File Offset: 0x00012617
		PropertyDescriptor IBindingList.SortProperty
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001441A File Offset: 0x0001261A
		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001441D File Offset: 0x0001261D
		bool IBindingList.SupportsSearching
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00014420 File Offset: 0x00012620
		bool IBindingList.SupportsSorting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400019D RID: 413
		internal ListChangedEventHandler _listChanged;

		// Token: 0x0400019E RID: 414
		internal AddingNewEventHandler _addingNew;

		// Token: 0x0400019F RID: 415
		internal NotifyCollectionChangedEventHandler _collectionChanged;

		// Token: 0x040001A0 RID: 416
		private object _syncRoot;

		// Token: 0x040001A1 RID: 417
		private bool _busy;

		// Token: 0x02000076 RID: 118
		private class JTokenReferenceEqualityComparer : IEqualityComparer<JToken>
		{
			// Token: 0x060005AF RID: 1455 RVA: 0x00014423 File Offset: 0x00012623
			public bool Equals(JToken x, JToken y)
			{
				return object.ReferenceEquals(x, y);
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x0001442C File Offset: 0x0001262C
			public int GetHashCode(JToken obj)
			{
				if (obj == null)
				{
					return 0;
				}
				return obj.GetHashCode();
			}

			// Token: 0x040001A2 RID: 418
			public static readonly JContainer.JTokenReferenceEqualityComparer Instance = new JContainer.JTokenReferenceEqualityComparer();
		}
	}
}
