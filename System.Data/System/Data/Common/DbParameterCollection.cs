using System;
using System.Collections;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x020002F5 RID: 757
	public abstract class DbParameterCollection : MarshalByRefObject, IDataParameterCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06003055 RID: 12373
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public abstract int Count { get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x0012F6FC File Offset: 0x0012EAFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x0012F70C File Offset: 0x0012EB0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x0012F71C File Offset: 0x0012EB1C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06003059 RID: 12377
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public abstract object SyncRoot { get; }

		// Token: 0x170007E0 RID: 2016
		object IList.this[int index]
		{
			get
			{
				return this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, (DbParameter)value);
			}
		}

		// Token: 0x170007E1 RID: 2017
		object IDataParameterCollection.this[string parameterName]
		{
			get
			{
				return this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, (DbParameter)value);
			}
		}

		// Token: 0x170007E2 RID: 2018
		public DbParameter this[int index]
		{
			get
			{
				return this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x170007E3 RID: 2019
		public DbParameter this[string parameterName]
		{
			get
			{
				return this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x06003062 RID: 12386
		public abstract int Add(object value);

		// Token: 0x06003063 RID: 12387
		public abstract void AddRange(Array values);

		// Token: 0x06003064 RID: 12388
		public abstract bool Contains(object value);

		// Token: 0x06003065 RID: 12389
		public abstract bool Contains(string value);

		// Token: 0x06003066 RID: 12390
		public abstract void CopyTo(Array array, int index);

		// Token: 0x06003067 RID: 12391
		public abstract void Clear();

		// Token: 0x06003068 RID: 12392
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract IEnumerator GetEnumerator();

		// Token: 0x06003069 RID: 12393
		protected abstract DbParameter GetParameter(int index);

		// Token: 0x0600306A RID: 12394
		protected abstract DbParameter GetParameter(string parameterName);

		// Token: 0x0600306B RID: 12395
		public abstract int IndexOf(object value);

		// Token: 0x0600306C RID: 12396
		public abstract int IndexOf(string parameterName);

		// Token: 0x0600306D RID: 12397
		public abstract void Insert(int index, object value);

		// Token: 0x0600306E RID: 12398
		public abstract void Remove(object value);

		// Token: 0x0600306F RID: 12399
		public abstract void RemoveAt(int index);

		// Token: 0x06003070 RID: 12400
		public abstract void RemoveAt(string parameterName);

		// Token: 0x06003071 RID: 12401
		protected abstract void SetParameter(int index, DbParameter value);

		// Token: 0x06003072 RID: 12402
		protected abstract void SetParameter(string parameterName, DbParameter value);
	}
}
