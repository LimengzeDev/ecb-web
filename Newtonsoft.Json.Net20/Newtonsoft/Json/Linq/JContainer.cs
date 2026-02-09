using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using Newtonsoft.Json.Linq.ComponentModel;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000038 RID: 56
	public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, ITypedList, IBindingList, IList, ICollection, IEnumerable
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060002DD RID: 733 RVA: 0x0000CA5C File Offset: 0x0000AC5C
		// (remove) Token: 0x060002DE RID: 734 RVA: 0x0000CA78 File Offset: 0x0000AC78
		public event ListChangedEventHandler ListChanged;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002DF RID: 735 RVA: 0x0000CA94 File Offset: 0x0000AC94
		// (remove) Token: 0x060002E0 RID: 736 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
		public event AddingNewEventHandler AddingNew;

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000CACC File Offset: 0x0000ACCC
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		internal JToken Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		internal JContainer()
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000CAE8 File Offset: 0x0000ACE8
		internal JContainer(JContainer other)
		{
			ValidationUtils.ArgumentNotNull(other, "c");
			JToken jtoken = other.Last;
			if (jtoken != null)
			{
				do
				{
					jtoken = jtoken._next;
					this.Add(jtoken.CloneToken());
				}
				while (jtoken != other.Last);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000CB34 File Offset: 0x0000AD34
		internal void CheckReentrancy()
		{
			if (this._busy)
			{
				throw new InvalidOperationException("Cannot change {0} during a collection change event.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		protected virtual void OnAddingNew(AddingNewEventArgs e)
		{
			AddingNewEventHandler addingNew = this.AddingNew;
			if (addingNew != null)
			{
				addingNew(this, e);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
			ListChangedEventHandler listChanged = this.ListChanged;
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		public override bool HasValues
		{
			get
			{
				return this._content != null;
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		internal bool ContentsEqual(JContainer container)
		{
			JToken jtoken = this.First;
			JToken jtoken2 = container.First;
			if (jtoken == jtoken2)
			{
				return true;
			}
			while (jtoken != null || jtoken2 != null)
			{
				if (jtoken == null || jtoken2 == null || !jtoken.DeepEquals(jtoken2))
				{
					return false;
				}
				jtoken = ((jtoken != this.Last) ? jtoken.Next : null);
				jtoken2 = ((jtoken2 != container.Last) ? jtoken2.Next : null);
			}
			return true;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000CC80 File Offset: 0x0000AE80
		public override JToken First
		{
			get
			{
				if (this.Last == null)
				{
					return null;
				}
				return this.Last._next;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		public override JToken Last
		{
			[DebuggerStepThrough]
			get
			{
				return this._content;
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		public override JEnumerable<JToken> Children()
		{
			return new JEnumerable<JToken>(this.ChildrenInternal());
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000CCB4 File Offset: 0x0000AEB4
		private IEnumerable<JToken> ChildrenInternal()
		{
			JToken first = this.First;
			JToken current = first;
			if (current != null)
			{
				do
				{
					yield return current;
				}
				while ((current = current.Next) != null);
			}
			yield break;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		public override IEnumerable<T> Values<T>()
		{
			return this.Children().Convert<JToken, T>();
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000CCEC File Offset: 0x0000AEEC
		public IEnumerable<JToken> Descendants()
		{
			foreach (JToken o in this.Children())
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

		// Token: 0x060002F0 RID: 752 RVA: 0x0000CD10 File Offset: 0x0000AF10
		internal bool IsMultiContent(object content)
		{
			return content is IEnumerable && !(content is string) && !(content is JToken) && !(content is byte[]);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000CD44 File Offset: 0x0000AF44
		internal virtual void AddItem(bool isLast, JToken previous, JToken item)
		{
			this.CheckReentrancy();
			this.ValidateToken(item, null);
			item = this.EnsureParentToken(item);
			JToken next = (previous != null) ? previous._next : item;
			item.Parent = this;
			item.Next = next;
			if (previous != null)
			{
				previous.Next = item;
			}
			if (isLast || previous == null)
			{
				this._content = item;
			}
			if (this.ListChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemAdded, this.IndexOfItem(item)));
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		internal JToken EnsureParentToken(JToken item)
		{
			if (item.Parent != null)
			{
				item = item.CloneToken();
			}
			else
			{
				JContainer jcontainer = this;
				while (jcontainer.Parent != null)
				{
					jcontainer = jcontainer.Parent;
				}
				if (item == jcontainer)
				{
					item = item.CloneToken();
				}
			}
			return item;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000CE1C File Offset: 0x0000B01C
		internal void AddInternal(bool isLast, JToken previous, object content)
		{
			if (this.IsMultiContent(content))
			{
				IEnumerable enumerable = (IEnumerable)content;
				JToken jtoken = previous;
				using (IEnumerator enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object content2 = enumerator.Current;
						this.AddInternal(isLast, jtoken, content2);
						jtoken = ((jtoken != null) ? jtoken._next : this.Last);
					}
					return;
				}
			}
			JToken item = this.CreateFromContent(content);
			this.AddItem(isLast, previous, item);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		internal int IndexOfItem(JToken item)
		{
			int num = 0;
			foreach (JToken jtoken in this.Children())
			{
				if (jtoken == item)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000CF28 File Offset: 0x0000B128
		internal virtual void InsertItem(int index, JToken item)
		{
			if (index == 0)
			{
				this.AddFirst(item);
				return;
			}
			JToken item2 = this.GetItem(index);
			this.AddInternal(false, item2.Previous, item);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000CF60 File Offset: 0x0000B160
		internal virtual void RemoveItemAt(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "index is less than 0.");
			}
			this.CheckReentrancy();
			int num = 0;
			foreach (JToken jtoken in this.Children())
			{
				if (index == num)
				{
					jtoken.Remove();
					this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemDeleted, index));
					return;
				}
				num++;
			}
			throw new ArgumentOutOfRangeException("index", "index is equal to or greater than Count.");
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000D004 File Offset: 0x0000B204
		internal virtual bool RemoveItem(JToken item)
		{
			if (item == null || item.Parent != this)
			{
				return false;
			}
			this.CheckReentrancy();
			JToken jtoken = this._content;
			int num = 0;
			while (jtoken._next != item)
			{
				num++;
				jtoken = jtoken._next;
			}
			if (jtoken == item)
			{
				this._content = null;
			}
			else
			{
				if (this._content == item)
				{
					this._content = jtoken;
				}
				jtoken._next = item._next;
			}
			item.Parent = null;
			item.Next = null;
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemDeleted, num));
			return true;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		internal virtual JToken GetItem(int index)
		{
			return this.Children().ElementAt(index);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000D0B4 File Offset: 0x0000B2B4
		internal virtual void SetItem(int index, JToken item)
		{
			this.CheckReentrancy();
			JToken item2 = this.GetItem(index);
			item2.Replace(item);
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, index));
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000D0E8 File Offset: 0x0000B2E8
		internal virtual void ClearItems()
		{
			this.CheckReentrancy();
			while (this._content != null)
			{
				JToken content = this._content;
				JToken next = content._next;
				if (content != this._content || next != content._next)
				{
					throw new InvalidOperationException("This operation was corrupted by external code.");
				}
				if (next != content)
				{
					content._next = next._next;
				}
				else
				{
					this._content = null;
				}
				next.Parent = null;
				next._next = null;
			}
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000D178 File Offset: 0x0000B378
		internal virtual void ReplaceItem(JToken existing, JToken replacement)
		{
			if (existing == null || existing.Parent != this)
			{
				return;
			}
			if (JContainer.IsTokenUnchanged(existing, replacement))
			{
				return;
			}
			this.CheckReentrancy();
			replacement = this.EnsureParentToken(replacement);
			this.ValidateToken(replacement, existing);
			JToken jtoken = this._content;
			int num = 0;
			while (jtoken._next != existing)
			{
				num++;
				jtoken = jtoken._next;
			}
			if (jtoken == existing)
			{
				this._content = replacement;
				replacement._next = replacement;
			}
			else
			{
				if (this._content == existing)
				{
					this._content = replacement;
				}
				jtoken._next = replacement;
				replacement._next = existing._next;
			}
			replacement.Parent = this;
			existing.Parent = null;
			existing.Next = null;
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, num));
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000D244 File Offset: 0x0000B444
		internal virtual bool ContainsItem(JToken item)
		{
			return this.IndexOfItem(item) != -1;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000D254 File Offset: 0x0000B454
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
			if (arrayIndex >= array.Length)
			{
				throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
			}
			if (this.CountItems() > array.Length - arrayIndex)
			{
				throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
			}
			int num = 0;
			foreach (JToken value in this.Children())
			{
				array.SetValue(value, arrayIndex + num);
				num++;
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000D314 File Offset: 0x0000B514
		internal virtual int CountItems()
		{
			return this.Children().Count<JToken>();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000D328 File Offset: 0x0000B528
		internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue)
		{
			JValue jvalue = currentValue as JValue;
			return jvalue != null && ((jvalue.Type == JTokenType.Null && newValue == null) || jvalue.Equals(newValue));
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000D364 File Offset: 0x0000B564
		internal virtual void ValidateToken(JToken o, JToken existing)
		{
			ValidationUtils.ArgumentNotNull(o, "o");
			if (o.Type == JTokenType.Property)
			{
				throw new ArgumentException("Can not add {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					o.GetType(),
					base.GetType()
				}));
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000D3C4 File Offset: 0x0000B5C4
		public void Add(object content)
		{
			this.AddInternal(true, this.Last, content);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
		public void AddFirst(object content)
		{
			this.AddInternal(false, this.Last, content);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000D3E4 File Offset: 0x0000B5E4
		internal JToken CreateFromContent(object content)
		{
			if (content is JToken)
			{
				return (JToken)content;
			}
			return new JValue(content);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000D400 File Offset: 0x0000B600
		public JsonWriter CreateWriter()
		{
			return new JTokenWriter(this);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000D408 File Offset: 0x0000B608
		public void ReplaceAll(object content)
		{
			this.ClearItems();
			this.Add(content);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000D418 File Offset: 0x0000B618
		public void RemoveAll()
		{
			this.ClearItems();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000D420 File Offset: 0x0000B620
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
					goto IL_248;
				case JsonToken.StartObject:
				{
					JObject jobject = new JObject();
					jobject.SetLineInfo(lineInfo);
					jcontainer.Add(jobject);
					jcontainer = jobject;
					goto IL_248;
				}
				case JsonToken.StartArray:
				{
					JArray jarray = new JArray();
					jarray.SetLineInfo(lineInfo);
					jcontainer.Add(jarray);
					jcontainer = jarray;
					goto IL_248;
				}
				case JsonToken.StartConstructor:
				{
					JConstructor jconstructor = new JConstructor(r.Value.ToString());
					jconstructor.SetLineInfo(jconstructor);
					jcontainer.Add(jconstructor);
					jcontainer = jconstructor;
					goto IL_248;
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
					goto IL_248;
				}
				case JsonToken.Comment:
				{
					JValue jvalue = JValue.CreateComment(r.Value.ToString());
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_248;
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
					goto IL_248;
				}
				case JsonToken.Null:
				{
					JValue jvalue = new JValue(null, JTokenType.Null);
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_248;
				}
				case JsonToken.Undefined:
				{
					JValue jvalue = new JValue(null, JTokenType.Undefined);
					jvalue.SetLineInfo(lineInfo);
					jcontainer.Add(jvalue);
					goto IL_248;
				}
				case JsonToken.EndObject:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_248;
				case JsonToken.EndArray:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_248;
				case JsonToken.EndConstructor:
					if (jcontainer == this)
					{
						return;
					}
					jcontainer = jcontainer.Parent;
					goto IL_248;
				}
				goto Block_4;
				IL_248:
				if (!r.Read())
				{
					return;
				}
			}
			return;
			Block_4:
			throw new InvalidOperationException("The JsonReader should not be on a token of type {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				r.TokenType
			}));
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000D684 File Offset: 0x0000B884
		internal int ContentsHashCode()
		{
			int num = 0;
			foreach (JToken jtoken in this.Children())
			{
				num ^= jtoken.GetDeepHashCode();
			}
			return num;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
		{
			return string.Empty;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			JObject jobject = this.First as JObject;
			if (jobject != null)
			{
				JTypeDescriptor jtypeDescriptor = new JTypeDescriptor(jobject);
				return jtypeDescriptor.GetProperties();
			}
			return null;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000D720 File Offset: 0x0000B920
		int IList<JToken>.IndexOf(JToken item)
		{
			return this.IndexOfItem(item);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000D72C File Offset: 0x0000B92C
		void IList<JToken>.Insert(int index, JToken item)
		{
			this.InsertItem(index, item);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000D738 File Offset: 0x0000B938
		void IList<JToken>.RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x1700006B RID: 107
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

		// Token: 0x06000310 RID: 784 RVA: 0x0000D75C File Offset: 0x0000B95C
		void ICollection<JToken>.Add(JToken item)
		{
			this.Add(item);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000D768 File Offset: 0x0000B968
		void ICollection<JToken>.Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000D770 File Offset: 0x0000B970
		bool ICollection<JToken>.Contains(JToken item)
		{
			return this.ContainsItem(item);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000D77C File Offset: 0x0000B97C
		void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
		{
			this.CopyItemsTo(array, arrayIndex);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000D788 File Offset: 0x0000B988
		int ICollection<JToken>.Count
		{
			get
			{
				return this.CountItems();
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000D790 File Offset: 0x0000B990
		bool ICollection<JToken>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000D794 File Offset: 0x0000B994
		bool ICollection<JToken>.Remove(JToken item)
		{
			return this.RemoveItem(item);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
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

		// Token: 0x06000318 RID: 792 RVA: 0x0000D7C8 File Offset: 0x0000B9C8
		int IList.Add(object value)
		{
			this.Add(this.EnsureValue(value));
			return this.CountItems() - 1;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
		void IList.Clear()
		{
			this.ClearItems();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
		bool IList.Contains(object value)
		{
			return this.ContainsItem(this.EnsureValue(value));
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		int IList.IndexOf(object value)
		{
			return this.IndexOfItem(this.EnsureValue(value));
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000D808 File Offset: 0x0000BA08
		void IList.Insert(int index, object value)
		{
			this.InsertItem(index, this.EnsureValue(value));
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000D818 File Offset: 0x0000BA18
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000D81C File Offset: 0x0000BA1C
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000D820 File Offset: 0x0000BA20
		void IList.Remove(object value)
		{
			this.RemoveItem(this.EnsureValue(value));
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000D830 File Offset: 0x0000BA30
		void IList.RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x17000070 RID: 112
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

		// Token: 0x06000323 RID: 803 RVA: 0x0000D858 File Offset: 0x0000BA58
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyItemsTo(array, index);
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000D864 File Offset: 0x0000BA64
		int ICollection.Count
		{
			get
			{
				return this.CountItems();
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000D86C File Offset: 0x0000BA6C
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000D870 File Offset: 0x0000BA70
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

		// Token: 0x06000327 RID: 807 RVA: 0x0000D898 File Offset: 0x0000BA98
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000D89C File Offset: 0x0000BA9C
		object IBindingList.AddNew()
		{
			AddingNewEventArgs addingNewEventArgs = new AddingNewEventArgs();
			this.OnAddingNew(addingNewEventArgs);
			if (addingNewEventArgs.NewObject == null)
			{
				throw new Exception("Could not determine new value to add to '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					base.GetType()
				}));
			}
			if (!(addingNewEventArgs.NewObject is JToken))
			{
				throw new Exception("New item to be added to collection must be compatible with {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					typeof(JToken)
				}));
			}
			JToken jtoken = (JToken)addingNewEventArgs.NewObject;
			this.Add(jtoken);
			return jtoken;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000D944 File Offset: 0x0000BB44
		bool IBindingList.AllowEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000D948 File Offset: 0x0000BB48
		bool IBindingList.AllowNew
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000D94C File Offset: 0x0000BB4C
		bool IBindingList.AllowRemove
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000D950 File Offset: 0x0000BB50
		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000D958 File Offset: 0x0000BB58
		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000D960 File Offset: 0x0000BB60
		bool IBindingList.IsSorted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000D964 File Offset: 0x0000BB64
		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000D968 File Offset: 0x0000BB68
		void IBindingList.RemoveSort()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000D970 File Offset: 0x0000BB70
		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				return ListSortDirection.Ascending;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000D974 File Offset: 0x0000BB74
		PropertyDescriptor IBindingList.SortProperty
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000D978 File Offset: 0x0000BB78
		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000D97C File Offset: 0x0000BB7C
		bool IBindingList.SupportsSearching
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000D980 File Offset: 0x0000BB80
		bool IBindingList.SupportsSorting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000C9 RID: 201
		private JToken _content;

		// Token: 0x040000CA RID: 202
		private object _syncRoot;

		// Token: 0x040000CB RID: 203
		private bool _busy;
	}
}
